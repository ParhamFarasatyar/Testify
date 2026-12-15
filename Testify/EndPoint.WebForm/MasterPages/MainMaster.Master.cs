using System;
using System.IO;
using System.Web.UI;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.ToastNotifications;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm.MasterPages;

public partial class MainMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ConfigureNavbar();
    }

    private void ConfigureNavbar()
    {
        var user = AuthCookie.Get();

        if (user is null)
        {
            phGuestNavbar.Visible = true;
            phAdminNavbar.Visible = false;
            phUserNavbar.Visible = false;
            return;
        }

        var isAdmin = user.Role == Role.Admin;
        var isUser = user.Role == Role.Instructor || user.Role == Role.Student;

        phGuestNavbar.Visible = false;
        phAdminNavbar.Visible = isAdmin;
        phUserNavbar.Visible = isUser;

        var fullName = user.FullName ?? "";

        if (isAdmin)
        {
            lblAdminFullName.Text = fullName;

            var currentPage =
                Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath);

            if (currentPage!.Equals(
                    "Logs.aspx",
                    StringComparison.OrdinalIgnoreCase))
            {
                hlAdminNavigation.Text = "Admin";
                hlAdminNavigation.NavigateUrl = "~/Administrator.aspx";
            }
            else
            {
                hlAdminNavigation.Text = "Logs";
                hlAdminNavigation.NavigateUrl = "~/Logs.aspx";
            }
        }
        else if (isUser)
        {
            lblUserFullName.Text = fullName;
        }
    }

    protected void btnMasterLogout_Click(object sender, EventArgs e)
    {
        AuthCookie.Clear();
        Session.Clear();

        SessionToast.SetSessionMessage("Hope to see you again");

        Response.Redirect("~/Login.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
}