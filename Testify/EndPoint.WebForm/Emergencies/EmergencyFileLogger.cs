using System;
using System.IO;
using System.Text;

namespace EndPoint.WebForm.Emergencies;

public static class EmergencyFileLogger
{
    public static void Write(Exception originalException, Exception loggingException)
    {
        var directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "EmergencyLogs");

        if (!Directory.Exists(directoryPath))
            Directory.CreateDirectory(directoryPath);

        var fileName = $"Exception-{DateTime.UtcNow:yyyy-MM-dd}.log";
        var filePath = Path.Combine(directoryPath, fileName);

        var logContent = new StringBuilder();

        logContent.AppendLine("========================================");
        logContent.AppendLine($"Date (UTC): {DateTime.UtcNow:O}");
        logContent.AppendLine("EMERGENCY LOG");
        
        logContent.AppendLine("----------------------------------------");
        logContent.AppendLine("Original Exception:");
        logContent.AppendLine(originalException?.ToString() ?? "Not available");
        logContent.AppendLine("----------------------------------------");

        logContent.AppendLine("Logging Exception");
        logContent.AppendLine(loggingException?.ToString() ?? "Not available");
        logContent.AppendLine("========================================");

        File.WriteAllText(filePath, logContent.ToString());
    }
}