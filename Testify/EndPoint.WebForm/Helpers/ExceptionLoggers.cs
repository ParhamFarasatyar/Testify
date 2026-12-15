using Autofac;
using Autofac.Integration.Web;
using Testify.Application.SystemManagement.LogManagement.CreateLog;
using System;
using System.Web;
using EndPoint.WebForm.Emergencies;

namespace EndPoint.WebForm.Helpers;

public static class ExceptionLoggers
{
    public static void LogException(ICreateLog.Request request, Exception exception)
    {
        try
        {
            var context = HttpContext.Current;

            if (context is null)
                return;

            var containerProvider = ((IContainerProviderAccessor)context.ApplicationInstance).ContainerProvider;

            var createLog = containerProvider
                .RequestLifetime
                .Resolve<ICreateLog>();

            createLog.Execute(request);
        }
        catch (Exception loggingException)
        {
            EmergencyFileLogger.Write(request, exception, loggingException);
        }
    }
}