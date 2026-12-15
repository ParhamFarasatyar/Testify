using Autofac.Integration.Web;
using System;
using System.Web;
using EndPoint.WebForm.Emergencies;
using EndPoint.WebForm.Helpers;
using Testify.Application.SystemManagement.LogManagement.CreateLog;

namespace EndPoint.WebForm;

public class Global : HttpApplication, IContainerProviderAccessor
{
    private static IContainerProvider _containerProvider;

    public IContainerProvider ContainerProvider => _containerProvider;

    protected void Application_Start(object sender, EventArgs e)
    {
        var container = AutofacConfig.BuildContainer();

        _containerProvider = new ContainerProvider(container);

        EmergencyLogRecovery.Start();
    }

    protected void Session_Start(object sender, EventArgs e)
    {
    }

    protected void Application_BeginRequest(object sender, EventArgs e)
    {
    }

    protected void Application_AuthenticateRequest(object sender, EventArgs e)
    {
    }

    protected void Application_Error(object sender, EventArgs e)
    {
        var exception = Server.GetLastError();
        var context = HttpContext.Current;

        if (context is null || exception is null)
            return;
        
        int? userId = AuthCookie.Get()?.UserId;
        
        ICreateLog.Request request = new ICreateLog.Request
        {
            Location = context.Request.Url?.AbsolutePath,
            Ip = context.Request.UserHostAddress,
            Description = exception.Message,
            ExceptionType = exception.GetType().FullName,
            StackTrace = exception.ToString(),
            RequestMethod = context.Request.HttpMethod,
            UserId = userId,
            UserAgent = context.Request.UserAgent
        };
        try
        {
            ExceptionLoggers.LogException(request, exception);
        }
        catch (Exception loggingException)
        {
            EmergencyFileLogger.Write(request, exception, loggingException);
        }
    }

    protected void Session_End(object sender, EventArgs e)
    {
    }

    protected void Application_End(object sender, EventArgs e)
    {
        EmergencyLogRecovery.Stop();
    }
}