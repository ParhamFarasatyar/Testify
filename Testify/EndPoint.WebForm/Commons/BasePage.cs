using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.Common.GetPage;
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

    protected static string GetDashboardUrl(Role role)
    {
        return role switch
        {
            Role.Admin => PageInfo.Admin.Url,
            Role.Instructor => PageInfo.Instructors.Url,
            Role.Student => PageInfo.Students.Url,
            _ => PageInfo.Home.Url
        };
    }

    protected static void BindPagination<T>(
        IGetPage.Response<T> response,
        Label pageLabel,
        LinkButton previousButton,
        LinkButton nextButton)
    {
        pageLabel.Text = response.TotalPages == 0
            ? "Page 0 of 0"
            : $"Page {response.CurrentPage} of {response.TotalPages}";

        previousButton.Enabled = response.CurrentPage > 1;
        nextButton.Enabled = response.CurrentPage < response.TotalPages;
    }
}
