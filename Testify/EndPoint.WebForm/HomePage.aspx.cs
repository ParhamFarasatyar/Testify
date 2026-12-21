using System;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;

namespace EndPoint.WebForm;

public partial class HomePage : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var user = AuthCookie.Get();

        if (user is null)
            return;

        pnlGuest.Visible = false;
        pnlLoggedIn.Visible = true;
        litUserName.Text = user.FullName ?? string.Empty;
        litUserRole.Text = user.Role.ToString();
        hlDashboard.NavigateUrl = GetDashboardUrl(user.Role);
    }
}
