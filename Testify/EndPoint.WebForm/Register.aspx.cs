using System;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.UserManagement.CreateUser;
using Testify.Domain.BaseInfo.Persons;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class Register : BasePage
{
    public ICreateUser CreateUserUseCase { get; set; }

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

            var createdUser = CreateUserUseCase.Execute(request);

            AuthCookie.Set(new CurrentUser
            {
                UserId = createdUser.Id,
                Role = createdUser.Role,
                FullName = createdUser.Person.FirstName + " " + createdUser.Person.LastName
            });

            SessionToast.SetSessionMessage(
                $"Hi! Welcome to Testify {createdUser.Person.FirstName}",
                MessageTypes.Success);

            if (createdUser.Role == Role.Instructor)
                RedirectTo(PageInfo.Instructors.Url);
            else if (createdUser.Role == Role.Student)
                RedirectTo(PageInfo.Students.Url);
            else
                RedirectTo(PageInfo.Admin.Url);
        }, this);
    }
}