using System;
using System.Web.UI;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Domain.BaseInfo.Users;
using Testify.Domain.Exceptions;

namespace EndPoint.WebForm.Commons;
public class BasePage : Page
{
    protected CurrentUser CurrentUser { get; private set; }

    protected void TryCatchException(Action action, Page page)
    {
        try
        {
            action();
        }
        catch (AppException ex)
        {
            Toast.Error(page, ex.Message, 3000);
        }
    }

    protected bool RequireRole(Role? role = null)
    {
        var user = AuthCookie.Get();

        if (user is null)
        {
            RedirectTo(PageInfo.Login.Url);
            return false;
        }

        if (role.HasValue && user.Role != role.Value)
        {
            RedirectTo(PageInfo.AccessDenied.Url);
            return false;
        }

        CurrentUser = user;
        return true;
    }

    protected void RedirectTo(string url)
    {
        Response.Redirect(url, false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
