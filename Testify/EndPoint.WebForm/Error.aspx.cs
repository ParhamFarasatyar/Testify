using System;
using System.Web;
using System.Web.UI;
using Autofac;
using Autofac.Integration.Web;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.Emergencies;
using EndPoint.WebForm.Helpers;
using Testify.Application.SystemManagement.LogManagement.CreateLog;

namespace EndPoint.WebForm;

public partial class Error : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var exception = Server.GetLastError();
        var context = HttpContext.Current;
        
        if (context is null || exception is null)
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