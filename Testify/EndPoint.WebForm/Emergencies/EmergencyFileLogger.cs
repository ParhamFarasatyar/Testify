using System;
using System.Globalization;
using System.IO;
using System.Text;
using Testify.Application.SystemManagement.LogManagement.CreateLog;

namespace EndPoint.WebForm.Emergencies;

public static class EmergencyFileLogger
{
    public static string DirectoryPath =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "EmergencyLogs");

    public static void Write(ICreateLog.Request request, Exception originalException, Exception loggingException)
    {
        var directoryPath = DirectoryPath;

        if (!Directory.Exists(directoryPath))
            Directory.CreateDirectory(directoryPath);
        
        var fileName = $"Exception-{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss-fff}.log";
        var filePath = Path.Combine(directoryPath, fileName);
        
        File.WriteAllText(filePath, BuildContent(request, originalException, loggingException));
    }

    private static string BuildContent(ICreateLog.Request request, Exception originalException, Exception loggingException)
    {
        var date = request.Date ??
                   TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Iran Standard Time");

        var logContent = new StringBuilder();

        logContent.AppendLine("========================================");
        logContent.AppendLine($"Date: {date.ToString("o", CultureInfo.InvariantCulture)}");
        logContent.AppendLine($"Location: {request.Location}");
        logContent.AppendLine($"IP: {request.Ip}");
        logContent.AppendLine($"Description: {request.Description}");
        logContent.AppendLine($"ExceptionType: {request.ExceptionType}");
        logContent.AppendLine($"StackTrace: {request.StackTrace}");
        logContent.AppendLine($"RequestMethod: {request.RequestMethod}");
        logContent.AppendLine($"UserID: {request.UserId?.ToString(CultureInfo.InvariantCulture)}");
        logContent.AppendLine($"UserAgent: {request.UserAgent}");

        logContent.AppendLine("EMERGENCY LOG");

        logContent.AppendLine("----------------------------------------");
        logContent.AppendLine("Original Exception:");
        logContent.AppendLine(originalException?.ToString() ?? "Not available");
        logContent.AppendLine("----------------------------------------");

        logContent.AppendLine("Logging Exception");
        logContent.AppendLine(loggingException?.ToString() ?? "Not available");
        logContent.AppendLine("========================================");

        return logContent.ToString();
    }
}
