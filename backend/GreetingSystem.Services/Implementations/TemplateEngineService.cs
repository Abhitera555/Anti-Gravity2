using GreetingSystem.Core.Entities;
using System.Collections.Generic;

namespace GreetingSystem.Services.Implementations;

public interface ITemplateEngineService
{
    string CompileTemplate(string template, Employee employee);
}

public class TemplateEngineService : ITemplateEngineService
{
    public string CompileTemplate(string template, Employee employee)
    {
        if (string.IsNullOrWhiteSpace(template)) return string.Empty;

        var mergedContext = template
            .Replace("{{EmployeeName}}", employee.Name)
            .Replace("{{Department}}", employee.Department)
            .Replace("{{EmployeeCode}}", employee.EmployeeCode);
            
        return mergedContext;
    }
}
