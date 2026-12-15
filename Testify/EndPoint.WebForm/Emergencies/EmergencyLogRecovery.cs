using System;
using System.IO;
using System.Threading;
using Testify.Application.SystemManagement.LogManagement.CreateLog;
using Testify.Persistence.Contexts;
using Testify.Persistence.DataAccess.SystemManagement.LogManagement;

namespace EndPoint.WebForm.Emergencies;

public static class EmergencyLogRecovery
{
    private static Timer _timer;

    public static void Start()
    {
        if (_timer is not null)
            return;

        _timer = new Timer(_ => Run(), null, TimeSpan.FromSeconds(15), TimeSpan.FromMinutes(30));
    }
    private static void Run()
    {
        try
        {
            TryRecoverAll();
        }
        catch (Exception exception)
        {
            SaveExceptionLog(exception);
        }
    }

    private static void SaveExceptionLog(Exception exception)
    {
        try
        {
            using var db = new DataBaseContext();
            var createLog = new CreateLog(new LogDataAccess(db), db);

            createLog.Execute(new ICreateLog.Request
            {
                Date = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Iran Standard Time"),
                Location = nameof(EmergencyLogRecovery),
                Description = string.IsNullOrWhiteSpace(exception.Message)
                    ? exception.GetType().FullName
                    : exception.Message,
                ExceptionType = exception.GetType().FullName,
                StackTrace = exception.ToString()
            });
        }
        catch
        {
            // Ignored. The timer callback must not throw, and the database may be down.
        }
    }
    
    public static void TryRecoverAll()
    {
        var directoryPath = EmergencyFileLogger.DirectoryPath;

        if (!Directory.Exists(directoryPath))
            return;

        foreach (var filePath in Directory.GetFiles(directoryPath, "*.log"))
        {
            try
            {
                if (!RecoverFile(filePath))
                    break;
            }
            catch
            {
                break;
            }
        }
    }
    
    private static bool RecoverFile(string filePath)
    {
        string content;

        try
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
            using var reader = new StreamReader(stream);

            content = reader.ReadToEnd();
        }
        catch (IOException)
        {
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }

        var request = EmergencyLogParser.ParseLog(content);
        
        if (request is null || string.IsNullOrWhiteSpace(request.Description))
        {
            MoveToInvalid(filePath);
            return true;
        }

        try
        {
            using var db = new DataBaseContext();
            var createLog = new CreateLog(new LogDataAccess(db), db);

            createLog.Execute(request);
        }
        catch
        {
            return false;
        }

        try
        {
            File.Delete(filePath);
        }
        catch (IOException)
        {
            // The row is in the database. A failed delete is not a reason to stop.
        }

        return true;
    }
    
    private static void MoveToInvalid(string filePath)
    {
        try
        {
            File.Move(filePath, filePath + ".invalid");
        }
        catch
        {
            // Ignored
        }
    }
    
    public static void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }
}