using Autofac.Integration.Web;
using System;
using System.Web;
using EndPoint.WebForm.Emergencies;
using EndPoint.WebForm.Helpers;

namespace EndPoint.WebForm;

public class Global : HttpApplication, IContainerProviderAccessor
{
    private static IContainerProvider _containerProvider;

    public IContainerProvider ContainerProvider => _containerProvider;

    protected void Application_Start(object sender, EventArgs e)
    {
        var container = AutofacConfig.BuildContainer();

        _containerProvider = new ContainerProvider(container);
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
        try
        {
            if (exception is null)
                return;

            ExceptionLoggers.LogException(exception);
        }
        catch (Exception loggingException)
        {
            EmergencyFileLogger.Write(exception, loggingException);
        }
    }

    protected void Session_End(object sender, EventArgs e)
    {
    }

    protected void Application_End(object sender, EventArgs e)
    {
    }
}