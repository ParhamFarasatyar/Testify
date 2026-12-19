using System;
using EndPoint.WebForm.Commons;
using static EndPoint.WebForm.Commons.Glossary;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.UserManagement.CreateUser;
using Testify.Domain.BaseInfo.Persons;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class AddUser : AdminBasePage
{
    public ICreateUser CreateUser { get; set; }
    
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;
        
        TryCatchException(() =>
            {
                var request = new ICreateUser.Request
                {
                    FirstName = tboxFirstName.Value,
                    LastName = tboxLastName.Value,
                    Age = tboxAge.Value,
                    Gender = (Gender)Convert.ToInt32(ddlGender.SelectedValue),
                    Role = (Role)Convert.ToInt32(ddlRole.SelectedValue),
                    Email = tboxEmail.Value,
                    Password = tboxPassword.Value
                };

                CreateUser.Execute(request);

                SessionToast.SetSessionMessage(
                    $"User {request.FirstName} Created",
                    MessageTypes.Success);

                RedirectTo(Admin().Url);
            },
            this);
    }
}