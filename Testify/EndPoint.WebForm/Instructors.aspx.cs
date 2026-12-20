using System;
using System.Linq;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.Extensions;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.ExamManagement.DeleteExam;
using Testify.Application.BaseInfos.ExamManagement.SearchExams;
using Testify.Application.BaseInfos.UserManagement.GetUserById;
using Testify.Application.Common.GetPage;

namespace EndPoint.WebForm;

public partial class Instructors : InstructorBasePage
{
    public IGetUserById GetUserById { get; set; }
    
    public ISearchExams SearchExams { get; set; }
    
    public IGetPage GetPage { get; set; }
    
    public IDeleteExam DeleteExam { get; set; }
    
    private int CurrentPage
    {
        get => ViewState["CurrentPage"] is null ? 1 : (int)ViewState["CurrentPage"];
        set => ViewState["CurrentPage"] = value;
    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        var user = GetUserById.Execute(AuthCookie.Get().UserId);

        lblProfileEmail.Text = user.Email;
        lblProfileFullName.Text = user.Person.FirstName + ' ' + user.Person.LastName;
        lblProfileName.Text = user.Person.FirstName;
        lblProfileRating.Text = user.Rate.ToString();
        lblProfileRole.Text = user.Role.ToString();
        
        SessionToast.ShowSessionMessage(this);

        CurrentPage = 1;
        BindExams();
    }

    private void BindExams(string keyword = null)
    {
        var items = SearchExams.Respond(new ISearchExams.Request
        {
            InstructorId = AuthCookie.Get().UserId,
            KeyWords = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Split(' ')
        });

        var response = GetPage.Respond(items.OrderByDescending(e => e.CreatedAt), new IGetPage.Request
        {
            PageNumber = CurrentPage
        });

        if (response is null)
        {
            Toast.Error(this, "Request failed", 3000);
            return;
        }

        var resultList = response.Items.Select(e => new
        {
            e.Id,
            e.State,
            e.Title,
            e.Difficulty,
            e.TimeLimit,
            e.CreatedAt,
            e.UpdatedAt,
        }).ToList();

        gvExams.DataSource = resultList;
        gvExams.DataBind();

        CurrentPage = response.CurrentPage;

        lblCurrentPage.Text = response.TotalPages == 0
            ? "Page 0 of 0"
            : $"Page {response.CurrentPage} of {response.TotalPages}";

        btnPrevious.Enabled = response.CurrentPage > 1;

        btnNext.Enabled = response.CurrentPage < response.TotalPages;
    }

    protected void gvExams_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        TryCatchException(() =>
        {
            int examId = Convert.ToInt32(e.CommandArgument);
            switch (e.CommandName)
            {
                case "EditExam":
                    RedirectTo(PageInfo.EditExam.Url.Format(examId));
                    break;
                
                case "DeleteExam":
                    DeleteExam.Execute(examId);
                    Toast.Success(this, "Exam deleted", 3000);
                    BindExams();
                    break;
            }
        }, this);
    }

    protected void btnProfile_Click(object sender, EventArgs e)
    {
        pnlProfile.Visible = true;
    }

    protected void btnCloseProfile_Click(object sender, EventArgs e)
    {
        pnlProfile.Visible = false;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindExams(tboxSearchExam.Value);
    }

    protected void btnAddExam_Click(object sender, EventArgs e)
    {
        RedirectTo(PageInfo.AddExam.Url);
    }
    
    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            BindExams();
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (btnNext.Enabled)
        {
            CurrentPage++;
            BindExams();
        }
    }
}