using GreetingSystem.Core.Entities;
using GreetingSystem.Data;
using GreetingSystem.Services.Interfaces;
using GreetingSystem.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;

namespace GreetingSystem.Jobs;

public class DailyGreetingWorker
{
    private readonly AppDbContext _dbContext;
    private readonly IWhatsAppService _whatsAppService;
    private readonly ITemplateEngineService _templateEngine;

    public DailyGreetingWorker(
        AppDbContext dbContext,
        IWhatsAppService whatsAppService,
        ITemplateEngineService templateEngine)
    {
        _dbContext = dbContext;
        _whatsAppService = whatsAppService;
        _templateEngine = templateEngine;
    }

    [AutomaticRetry(Attempts = 3)]
    public async Task ProcessGreetingsAsync(int occasionId)
    {
        var occasion = await _dbContext.Occasions
            .Include(o => o.Employee)
            .FirstOrDefaultAsync(o => o.Id == occasionId);

        if (occasion == null || occasion.Employee == null) return;

        var config = await _dbContext.WhatsAppConfigs.FirstOrDefaultAsync(c => c.IsActive);
        if (config == null) throw new Exception("Active WhatsApp Configuration not found.");

        // Resolve Message Template
        string rawTemplate = occasion.CustomMessageTemplate;
        if (string.IsNullOrWhiteSpace(rawTemplate))
        {
            var defaultTemp = await _dbContext.MessageTemplates
                .FirstOrDefaultAsync(t => t.OccasionType == occasion.OccasionType);
            rawTemplate = defaultTemp?.TemplateText ?? "Happy " + occasion.OccasionType;
        }

        string finalMessage = _templateEngine.CompileTemplate(rawTemplate, occasion.Employee);
        
        bool isSuccess = false;
        if (!string.IsNullOrWhiteSpace(occasion.ImageUrl))
        {
            // Note: In real setup, the ImageUrl should be a fully qualified public URL or Meta Media ID
            // Assuming it's a public URL for this invocation
            isSuccess = await _whatsAppService.SendMediaMessageAsync(
                config.GroupId, finalMessage, occasion.ImageUrl, config.ApiToken, config.SenderNumber, config.ApiBaseUrl);
        }
        else
        {
            isSuccess = await _whatsAppService.SendTextMessageAsync(
                config.GroupId, finalMessage, config.ApiToken, config.SenderNumber, config.ApiBaseUrl);
        }

        // Log
        var log = new MessageLog
        {
            OccasionId = occasion.Id,
            DeliveredTo = config.GroupId,
            MessagePayload = finalMessage,
            Status = isSuccess ? "Success" : "Failed",
            SentAt = DateTime.UtcNow
        };

        _dbContext.MessageLogs.Add(log);
        
        // Update job status
        var scheduledJob = await _dbContext.ScheduledJobs.FirstOrDefaultAsync(s => s.OccasionId == occasion.Id && s.Status == "Pending");
        if (scheduledJob != null)
        {
            scheduledJob.Status = isSuccess ? "Completed" : "Failed";
            scheduledJob.ProcessedTime = DateTime.UtcNow;
            if (!isSuccess) scheduledJob.ErrorMessage = "Meta API failed to return success status.";
        }

        await _dbContext.SaveChangesAsync();
        
        if (!isSuccess)
            throw new Exception("WhatsApp meta API message sending failed.");
    }

    public async Task ScheduleDailyGreetingsAsync()
    {
        // For production, timezone comparison is necessary. Using UTC date equality here.
        var today = DateTime.UtcNow.Date;

        // Occasions where day and month match today
        var occasionsToday = await _dbContext.Occasions
            .Where(o => o.OccasionDate.Day == today.Day && o.OccasionDate.Month == today.Month)
            .ToListAsync();

        foreach (var occasion in occasionsToday)
        {
            // Create a pending job
            var job = new ScheduledJob
            {
                OccasionId = occasion.Id,
                ScheduledTime = DateTime.UtcNow,
                Status = "Pending"
            };
            _dbContext.ScheduledJobs.Add(job);
            await _dbContext.SaveChangesAsync();

            // Enqueue Hangfire background job
            BackgroundJob.Enqueue<DailyGreetingWorker>(worker => worker.ProcessGreetingsAsync(occasion.Id));
        }
    }
}
