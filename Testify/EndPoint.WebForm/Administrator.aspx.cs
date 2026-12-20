using System;
using System.Linq;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.Extensions;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.PersonManagement.SearchPersons;
using Testify.Application.BaseInfos.UserManagement.DeleteUser;
using Testify.Application.Common.GetPage;
using Testify.Application.BaseInfos.UserManagement.SearchUsers;

namespace EndPoint.WebForm;

public partial class Administrator : AdminBasePage
{
    public IDeleteUser DeleteUser { get; set; }
    public IGetPage GetPage { get; set; }
    public ISearchUsers SearchUsers { get; set; }

    private int CurrentPage
    {
        get => ViewState["CurrentPage"] is null ? 1 : (int)ViewState["CurrentPage"];
        set => ViewState["CurrentPage"] = value;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            SessionToast.ShowSessionMessage(this);
            
            CurrentPage = 1;
            BindUsers();
        }
    }

    private void BindUsers(string keyword = null)
    {
        var items = SearchUsers.Respond(new ISearchUsers.Request
        {
            KeyWords = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Split(' '),
            PersonRequest = string.IsNullOrWhiteSpace(tboxSearchFirstNameOrLastName.Value)
                ? null
                : new ISearchPersons.Request
                {
                    Keywords = tboxSearchFirstNameOrLastName.Value.Split(' ')
                }
        });

        var response = GetPage.Respond(
            items.OrderBy(u => u.Id),
            new IGetPage.Request { PageNumber = CurrentPage });

        if (response is null)
        {
            Toast.Error(this, "Request failed.", 3000);
            return;
        }

        var resultList = response.Items.Select(i => new
        {
            i.Id,
            i.Email,
            i.Role,
            i.PersonId,
            i.Person.FirstName,
            i.Person.LastName,
            i.Person.Gender,
            i.Person.Age
        }).ToList();

        gvUsers.DataSource = resultList;
        gvUsers.DataBind();

        CurrentPage = response.CurrentPage;

        lblCurrentPage.Text = response.TotalPages == 0
            ? "Page 0 of 0"
            : $"Page {response.CurrentPage} of {response.TotalPages}";

        btnPrevious.Enabled = response.CurrentPage > 1;

        btnNext.Enabled = response.CurrentPage < response.TotalPages;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        CurrentPage = 1;
        BindUsers(tboxSearchEmail.Value);
    }

    protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        TryCatchException(() =>
        {
            switch (e.CommandName)
            {
                case "EditUser":
                    var userId = Convert.ToInt32(e.CommandArgument);

                    RedirectTo(PageInfo.EditUser.Url.Format(userId));
                    return;

                case "DeleteUser":
                    var ids = e.CommandArgument.ToString().Split(',');
                    userId = Convert.ToInt32(ids[0]);
                    var personId = Convert.ToInt32(ids[1]);

                    DeleteUser.Execute(new IDeleteUser.Request
                    {
                        UserId = userId,
                        PersonId = personId
                    });

                    if (CurrentUser?.UserId == userId)
                    {
                        AuthCookie.Clear();
                        RedirectTo(PageInfo.Login.Url);
                    }

                    BindUsers();
                    Toast.Success(this, "User removed", 3000);
                    return;
            }
        }, this);
    }

    protected void btnAddUser_Click(object sender, EventArgs e)
    {
        RedirectTo(PageInfo.AddUser.Url);
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            BindUsers();
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (btnNext.Enabled)
        {
            CurrentPage++;
            BindUsers();
        }
    }
}