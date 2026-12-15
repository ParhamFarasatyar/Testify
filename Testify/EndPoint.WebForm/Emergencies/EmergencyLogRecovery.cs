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

        _timer = new Timer(_ => Run(), null, TimeSpan.FromSeconds(15), TimeSpan.FromMinutes(2));
    }

    public static void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }
    
    public static int TryRecoverAll()
    {
        var directoryPath = EmergencyFileLogger.DirectoryPath;

        if (!Directory.Exists(directoryPath))
            return 0;

        var saved = 0;

        foreach (var filePath in Directory.GetFiles(directoryPath, "*.log"))
        {
            try
            {
                if (!RecoverFile(filePath))
                    break;

                saved++;
            }
            catch
            {
                break;
            }
        }

        return saved;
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

    private static void Run()
    {
        try
        {
            TryRecoverAll();
        }
        catch
        {
            // A timer thread must not throw.
        }
    }
}