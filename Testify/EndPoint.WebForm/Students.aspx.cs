using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.ExamAttemptsManagement.CheckStudentExamAttempt;
using Testify.Application.BaseInfos.ExamAttemptsManagement.GetAllExamAttempts;
using Testify.Application.BaseInfos.ExamAttemptsManagement.GetExamAttemptById;
using Testify.Application.BaseInfos.ExamManagement.GetExamByToken;
using Testify.Application.BaseInfos.UserManagement.GetUserById;
using Testify.Application.Common.GetPage;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class Students : StudentBasePage
{
    private int CurrentPage
    {
        get => ViewState["CurrentPage"] is null ? 1 : (int)ViewState["CurrentPage"];
        set => ViewState["CurrentPage"] = value;
    }

    private int ExamId
    {
        get => ViewState["ExamId"] is null ? 0 : (int)ViewState["ExamId"];
        set => ViewState["ExamId"] = value;
    }
    
    public IGetUserById GetUserById { get; set; }
    
    public IGetAllExamAttempts GetAllExamAttempts { get; set; }
    
    public IGetPage GetPage { get; set; }
    
    public IGetExamByToken GetExamByToken { get; set; }

    public IGetExamAttemptById GetExamAttemptById { get; set; }

    public ICheckStudentExamAttempt CheckStudentExamAttempt { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            SessionToast.ShowSessionMessage(this);
            CurrentPage = 1;
        }
        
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
            i.ExamTitle,
            i.InstructorFullName,
            i.Date,
            i.EarnedScore,
            i.TotalScore,
            i.Rate
        }).ToList();

        gvAnswers.DataSource = resultList;
        gvAnswers.DataBind();

        CurrentPage = response.CurrentPage;
        BindPagination(response, lblCurrentPage, btnPrevious, btnNext);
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
            var user = GetUserById.Execute(AuthCookie.Get().UserId);
            var studentLevel = user.SkillLevel ?? SkillLevel.Beginner;

            if (response.Difficulty > studentLevel)
            {
                Toast.Error(this, $"You cannot attempt this exam. It needs {response.Difficulty} level or higher.", 3000);
                return;
            }

            pnlExamPreview.CssClass += " active";
            ViewState["ExamId"] = response.Id;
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
        CloseExamPreview();
    }

    protected void btnCancelExamPreview_Click(object sender, EventArgs e)
    {
        CloseExamPreview();
    }

    private void CloseExamPreview()
    {
        pnlExamPreview.CssClass = pnlExamPreview.CssClass.Replace("active", "").Trim();
    }

    protected void btnStartExam_Click(object sender, EventArgs e)
    {
        TryCatchException(() =>
        {
            var check = CheckStudentExamAttempt.Execute(new ICheckStudentExamAttempt.Request
            {
                ExamId = ExamId,
                StudentId = AuthCookie.Get().UserId
            });

            if (check.HasAttempted)
            {
                Toast.Error(this, "You have already attempted this exam.", 3000);
                CloseExamPreview();
                return;
            }

            RedirectTo(PageInfo.AttemptExam.Format(ExamId));
        }, this);
    }

    protected void gvAnswers_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "ViewDetail")
            return;

        if (!int.TryParse(e.CommandArgument?.ToString(), out var attemptId))
            return;

        TryCatchException(() =>
        {
            var response = GetExamAttemptById.Execute(new IGetExamAttemptById.Request
            {
                AttemptId = attemptId,
                StudentId = AuthCookie.Get().UserId
            });

            litDetailExamTitle.Text = response.ExamTitle;
            litDetailInstructor.Text = response.InstructorFullName;
            litDetailDate.Text = response.Date.ToString("yyyy-MM-dd HH:mm");
            litDetailScore.Text = $"{response.EarnedScore} / {response.TotalScore}";
            litDetailRating.Text = response.Rate > 0 ? response.Rate.ToString() : "No rating yet";
            litDetailAnswers.Text = BuildAnswersText(response.Answers);

            pnlAttemptDetail.CssClass = "modal-overlay active";
        }, this);
    }

    protected void btnCloseAttemptDetail_Click(object sender, EventArgs e)
    {
        pnlAttemptDetail.CssClass = "modal-overlay";
    }

    private static string BuildAnswersText(List<IGetExamAttemptById.AnswerItem> answers)
    {
        if (answers is null || answers.Count == 0)
            return "No answers.";

        return string.Join(Environment.NewLine, answers.Select((answer, index) =>
        {
            var selected = answer.SelectedOption ?? "No answer";
            var status = answer.IsCorrect ? "Correct" : "Wrong";

            return $"{index + 1}. {answer.QuestionTitle}{Environment.NewLine}   Your answer: {selected} ({status})";
        }));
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