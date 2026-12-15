using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.Helpers;

namespace EndPoint.WebForm.Emergencies;

public static class EmergencyFileLogger
{
    public static string DirectoryPath =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "EmergencyLogs");

    public static void Write(HttpContext context, Exception exception)
    {
        var directoryPath = DirectoryPath;

        if (!Directory.Exists(directoryPath))
            Directory.CreateDirectory(directoryPath);
        
        var fileName = $"Exception-{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss-fff}.log";
        var filePath = Path.Combine(directoryPath, fileName);
        
        File.WriteAllText(filePath, BuildContent(context, exception));
    }

    private static string BuildContent(HttpContext context, Exception exception)
    {
        var date = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Iran Standard Time");

        var logContent = new StringBuilder();

        logContent.AppendLine("========================================");
        logContent.AppendLine("EMERGENCY LOG");
        logContent.AppendLine($"Date: {date.ToString("o", CultureInfo.InvariantCulture)}");
        logContent.AppendLine($"Location: {context.Request.Url?.AbsolutePath}");
        logContent.AppendLine($"IP: {context.Request.UserHostAddress}");
        logContent.AppendLine($"Description: {exception.Message}");
        logContent.AppendLine($"ExceptionType: {exception.GetType().FullName}");
        logContent.AppendLine($"StackTrace: {exception}");
        logContent.AppendLine($"RequestMethod: {context.Request.HttpMethod}");
        logContent.AppendLine($"UserID: {AuthCookie.Get()?.UserId.ToString(CultureInfo.InvariantCulture)}");
        logContent.AppendLine($"UserAgent: {context.Request.UserAgent}");
        logContent.AppendLine("========================================");

        return logContent.ToString();
    }
}
