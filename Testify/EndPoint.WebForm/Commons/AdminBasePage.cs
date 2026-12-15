using System;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm.Commons;

public class AdminBasePage : BasePage
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        RequireRole(Role.Admin);
    }
}
