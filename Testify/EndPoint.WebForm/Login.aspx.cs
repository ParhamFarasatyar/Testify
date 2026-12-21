using System;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.UserManagement.LoginUser;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class Login : BasePage
{
    public ILoginUser LoginUser { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack) SessionToast.ShowSessionMessage(this);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        TryCatchException(() =>
        {
            var request = new ILoginUser.LoginUserRequest
            {
                Email = tboxEmail.Value,
                Password = tboxPassword.Value
            };

            var user = LoginUser.Execute(request);

            AuthCookie.Set(CurrentUser.From(user));

            SessionToast.SetSessionMessage($"Welcome back {user.Person.FirstName}");

            RedirectTo(GetDashboardUrl(user.Role));
        }, this);
    }
}