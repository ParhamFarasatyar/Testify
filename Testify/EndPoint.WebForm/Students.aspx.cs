using System;
using System.Linq;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.ExamAttemptsManagement.GetAllExamAttempts;
using Testify.Application.BaseInfos.ExamManagement.GetExamByToken;
using Testify.Application.BaseInfos.UserManagement.GetUserById;
using Testify.Application.Common.GetPage;

namespace EndPoint.WebForm;

public partial class Students : StudentBasePage
{
    private int CurrentPage
    {
        get => ViewState["CurrentPage"] is null ? 1 : (int)ViewState["CurrentPage"];
        set => ViewState["CurrentPage"] = value;
    }
    
    public IGetUserById GetUserById { get; set; }
    
    public IGetAllExamAttempts GetAllExamAttempts { get; set; }
    
    public IGetPage GetPage { get; set; }
    
    public IGetExamByToken GetExamByToken { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            CurrentPage = 1;
        
        BindExamAttempts();
    }

    private void BindExamAttempts()
    {
        var examAttempts = GetAllExamAttempts.Execute();

        var response = GetPage.Respond(examAttempts.OrderByDescending(e => e.Date), new IGetPage.Request
        {
            PageNumber = CurrentPage
        });
        
        if (response is null)
        {
            Toast.Error(this, "Request failed.", 3000);
            return;
        }

        var resultList = response.Items.Select(i => new
        {
            i.Id,
            i.Exam.Title,
            i.Exam.Instructor.Person.FirstName,
            i.Date,
            i.EarnedScore,
            i.Exam.TotalScore,
            i.Exam.Rate
        }).ToList();

        gvAnswers.DataSource = resultList;
        gvAnswers.DataBind();

        CurrentPage = response.CurrentPage;
        lblCurrentPage.Text = response.TotalPages == 0 ? "Page 0 of 0" : $"Page {CurrentPage} of {response.TotalPages}";
        btnNext.Enabled = response.CurrentPage < response.TotalPages;
        btnPrevious.Enabled = response.CurrentPage > 1;
    }

    protected void btnProfile_Click(object sender, EventArgs e)
    {
        TryCatchException(() =>
        {
            var user = GetUserById.Execute(AuthCookie.Get().UserId);

            pnlProfile.Visible = true;
            lblProfileFullName.Text = AuthCookie.Get().FullName;
            lblProfileEmail.Text = user.Email;
            lblProfileLevel.Text = user.SkillLevel.ToString();
            lblProfileXp.Text = user.TotalXp.ToString();
        }, this);
    }

    protected void btnCloseProfile_Click(object sender, EventArgs e)
    {
        pnlProfile.Visible = false;
    }

    protected void btnContinueJoinExam_Click(object sender, EventArgs e)
    {
        TryCatchException(() =>
        {
            string token = tboxJoinExamToken.Text.Trim();

            var response = GetExamByToken.Execute(token);

            pnlExamPreview.CssClass += " active";
            litExamPreviewTitle.Text = response.Title;
            litExamPreviewDescription.Text = response.Description;
            litExamPreviewInstructor.Text = response.InstructorFullName;
            litExamPreviewDifficulty.Text = response.Difficulty.ToString();
            litExamPreviewDuration.Text = response.Duration.ToString();
            litExamPreviewTotalScore.Text = response.TotalScore.ToString();
        }, this);
    }

    protected void btnCloseExamPreview_Click(object sender, EventArgs e)
    {
        pnlExamPreview.CssClass = pnlExamPreview.CssClass.Replace("active", "").Trim();
    }

    protected void btnCancelExamPreview_Click(object sender, EventArgs e)
    {
        pnlExamPreview.CssClass = pnlExamPreview.CssClass.Replace("active", "").Trim();
    }

    protected void btnStartExam_Click(object sender, EventArgs e)
    {
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        if (CurrentPage > 1) CurrentPage--;
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (btnNext.Enabled) CurrentPage++;
    }
}