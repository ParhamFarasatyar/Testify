using System;
using EndPoint.WebForm.Commons;
using static EndPoint.WebForm.Commons.Glossary;
using EndPoint.WebForm.Extensions;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.UserManagement.GetUserById;
using Testify.Application.BaseInfos.UserManagement.UpdateUser;
using Testify.Domain.BaseInfo.Persons;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class EditUser : AdminBasePage
{
    public IGetUserById GetUserById { get; set; }
    public IUpdateUser UpdateUser { get; set; }
    private int UserId => Request.QueryString.GetId();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
            return;
        
        TryCatchException(() =>
        {
            var user = GetUserById.Execute(UserId);

            tboxFirstName.Value = user.Person.FirstName;
            tboxLastName.Value = user.Person.LastName;
            tboxAge.Value = user.Person.Age;
            tboxEmail.Value = user.Email;
            tboxPassword.Value = user.Password;
        }, this);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        TryCatchException(() =>
        {
            var request = new IUpdateUser.Request
            {
                Id = UserId,
                FirstName = string.IsNullOrWhiteSpace(tboxFirstName.Value) ? null : tboxFirstName.Value,
                LastName = string.IsNullOrWhiteSpace(tboxLastName.Value) ? null : tboxLastName.Value,
                Age = tboxAge.Value == 0 ? null : tboxAge.Value,
                Gender = ddlGender.SelectedValue == "" ? null : (Gender)Convert.ToInt32(ddlGender.SelectedValue),
                Role = ddlRole.SelectedValue == "" ? null : (Role)Convert.ToInt32(ddlRole.SelectedValue),
                Email = string.IsNullOrWhiteSpace(tboxEmail.Value) ? null : tboxEmail.Value,
                Password = string.IsNullOrWhiteSpace(tboxPassword.Value) ? null : tboxPassword.Value
            };

            if (request is
                {
                    FirstName: null,
                    LastName: null,
                    Age: null,
                    Gender: null,
                    Role: null,
                    Email: null,
                    Password: null
                })
            {
                SessionToast.SetSessionMessage("Nothing modified");
                
                RedirectTo(PageInfo.Admin.Url);
                return;
            }
            
            UpdateUser.Execute(request);

            SessionToast.SetSessionMessage("User modified", MessageTypes.Success);
            
            RedirectTo(PageInfo.Admin.Url);
        }, this);
    }
}