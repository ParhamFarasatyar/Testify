using System;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public class StudentBasePage : BasePage
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        RequireRole(Role.Student);
    }
}