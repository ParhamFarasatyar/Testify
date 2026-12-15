using Autofac;
using Autofac.Integration.Web;
using Testify.Application.SystemManagement.LogManagement.CreateLog;
using System;
using System.Web;
using EndPoint.WebForm.Emergencies;

namespace EndPoint.WebForm.Helpers;

public static class ExceptionLoggers
{
    public static void LogException(Exception exception)
    {
        var context = HttpContext.Current;
        
        if (context is null)
            return;
        
        try
        {
            ICreateLog.Request request = new ICreateLog.Request
            {
                Location = context.Request.Url?.AbsolutePath,
                Ip = context.Request.UserHostAddress,
                Description = exception.Message,
                ExceptionType = exception.GetType().FullName,
                StackTrace = exception.ToString(),
                RequestMethod = context.Request.HttpMethod,
                UserId = AuthCookie.Get()?.UserId,
                UserAgent = context.Request.UserAgent
            };

            var containerProvider = ((IContainerProviderAccessor)context.ApplicationInstance).ContainerProvider;

            var createLog = containerProvider
                .RequestLifetime
                .Resolve<ICreateLog>();

            createLog.Execute(request);
        }
        catch (Exception loggingException)
        {
            EmergencyFileLogger.Write(context, exception);
            EmergencyFileLogger.Write(context, loggingException);
        }
    }
}