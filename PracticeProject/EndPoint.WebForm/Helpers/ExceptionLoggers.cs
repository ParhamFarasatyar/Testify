using Autofac;
using Autofac.Integration.Web;
using Testify.Application.SystemManagement.LogManagement.CreateLog;
using System;
using System.Web;

namespace EndPoint.WebForm.Helpers;

public static class ExceptionLoggers
{
    public static void LogException(Exception exception)
    {
        var context = HttpContext.Current;

        if (context is null)
            return;

        var containerProvider = ((IContainerProviderAccessor)context.ApplicationInstance).ContainerProvider;

        var createLog = containerProvider
            .RequestLifetime
            .Resolve<ICreateLog>();

        int? userId = AuthCookie.Get()?.UserId;

        createLog.Execute(new ICreateLog.Request
        {
            Location = context.Request.Url?.AbsolutePath,
            Ip = context.Request.UserHostAddress,
            Description = exception.Message,
            ExceptionType = exception.GetType().FullName,
            StackTrace = exception.ToString(),
            RequestMethod = context.Request.HttpMethod,
            UserId = userId,
            UserAgent = context.Request.UserAgent
        });
    }
}