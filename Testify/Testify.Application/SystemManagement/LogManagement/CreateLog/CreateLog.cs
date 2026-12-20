using System;
using System.Data;
using Testify.Application.BaseInfos;
using Testify.Domain.SystemManagement.Logs;

namespace Testify.Application.SystemManagement.LogManagement.CreateLog;

public class CreateLog(ILogDataAccess logDataAccess, IDb db) : ICreateLog
{
    public void Execute(ICreateLog.Request request)
    {
        ValidateRequest(request);

        var log = new Log
        {
            Date = request.Date ?? TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Iran Standard Time"),
            Location = request.Location,
            Ip = request.Ip,
            Description = request.Description,
            ExceptionType = request.ExceptionType,
            StackTrace = request.StackTrace,
            RequestMethod = request.RequestMethod,
            UserId = request.UserId,
            UserAgent = request.UserAgent
        };

        logDataAccess.Create(log);
        db.SaveChanges();
    }

    private void ValidateRequest(ICreateLog.Request request)
    {
        if (request is null)
            throw new NoNullAllowedException("Request cannot be null");

        if (request.Description is null)
            throw new NoNullAllowedException("Null value for description is not allowed.");

        if ((request.Location is not null && request.Location.Length > 2000) ||
            (request.Ip is not null && request.Ip.Length > 45) ||
            (request.ExceptionType is not null && request.ExceptionType.Length > 500) ||
            (request.RequestMethod is not null && request.RequestMethod.Length > 10) ||
            (request.UserAgent is not null && request.UserAgent.Length > 1000))
            throw new ArgumentOutOfRangeException("One or more fields exceed the maximum allowed length.");
    }
}