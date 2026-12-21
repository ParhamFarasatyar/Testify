using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.Extensions;
using EndPoint.WebForm.PageInfos;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.ExamAttemptsManagement.CheckStudentExamAttempt;
using Testify.Application.BaseInfos.ExamAttemptsManagement.SubmitExamAttempt;
using Testify.Application.BaseInfos.ExamManagement.GetExamById;
using Testify.Application.BaseInfos.ExamManagement.RateExam;
using Testify.Application.BaseInfos.UserManagement.GetUserById;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Users;
using Testify.Domain.Exceptions;

namespace EndPoint.WebForm;

public partial class AttemptExam : StudentBasePage
{
    public IGetExamById GetExamById { get; set; }

    public ICheckStudentExamAttempt CheckStudentExamAttempt { get; set; }

    public ISubmitExamAttempt SubmitExamAttempt { get; set; }

    public IRateExam RateExam { get; set; }

    public IGetUserById GetUserById { get; set; }

    private int ExamId => Request.QueryString.GetId();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
            return;

        TryCatchException(() =>
        {
            var check = CheckStudentExamAttempt.Execute(new ICheckStudentExamAttempt.Request
            {
                ExamId = ExamId,
                StudentId = AuthCookie.Get().UserId
            });

            if (check.HasAttempted)
            {
                SessionToast.SetSessionMessage("You have already attempted this exam.", MessageTypes.Error);
                RedirectTo(PageInfo.Students.Url);
                return;
            }

            var exam = GetExamById.Execute(ExamId);

            if (exam.State == ExamState.Closed)
            {
                SessionToast.SetSessionMessage("This exam is closed.", MessageTypes.Error);
                RedirectTo(PageInfo.Students.Url);
                return;
            }

            var user = GetUserById.Execute(AuthCookie.Get().UserId);
            var studentLevel = user.SkillLevel ?? SkillLevel.Beginner;

            if (exam.Difficulty > studentLevel)
            {
                SessionToast.SetSessionMessage($"You cannot attempt this exam. It needs {exam.Difficulty} level or higher.", MessageTypes.Error);
                RedirectTo(PageInfo.Students.Url);
                return;
            }

            litExamTitle.Text = exam.Title;
            lblExamTimer.Text = FormatTime(exam.TimeLimit);
            hdnExamTimeLimit.Value = exam.TimeLimit.ToString();

            var questions = exam.Questions
                .OrderBy(question => question.Id)
                .Select(question => new
                {
                    question.Id,
                    question.Title,
                    question.Content,
                    question.Grade,
                    Options = question.Options
                        .OrderBy(option => option.Id)
                        .Select(option => new
                        {
                            option.Id,
                            option.Content
                        }).ToList()
                }).ToList();

            rptQuestions.DataSource = questions;
            rptQuestions.DataBind();
        }, this);
    }

    protected void btnFinishExam_Click(object sender, EventArgs e)
    {
        TryCatchException(() =>
        {
            var result = SubmitExamAttempt.Execute(new ISubmitExamAttempt.Request
            {
                ExamId = ExamId,
                StudentId = AuthCookie.Get().UserId,
                Answers = ReadAnswers()
            });

            litFinalScore.Text = result.EarnedScore.ToString();
            litFinalTotalScore.Text = result.TotalScore.ToString();
            pnlResultModal.CssClass = "modal-overlay active";
        }, this);
    }

    protected void btnDone_Click(object sender, EventArgs e)
    {
        TryCatchException(() =>
        {
            if (int.TryParse(hdnExamRating.Value, out var rate) && rate >= 1 && rate <= 5)
            {
                RateExam.Execute(new IRateExam.Request
                {
                    ExamId = ExamId,
                    Rate = rate
                });
            }

            RedirectTo(PageInfo.Students.Url);
        }, this);
    }

    private List<ISubmitExamAttempt.AnswerItem> ReadAnswers()
    {
        if (string.IsNullOrWhiteSpace(hdnAnswers.Value))
            return new List<ISubmitExamAttempt.AnswerItem>();

        try
        {
            return new JavaScriptSerializer()
                       .Deserialize<List<ISubmitExamAttempt.AnswerItem>>(hdnAnswers.Value)
                   ?? new List<ISubmitExamAttempt.AnswerItem>();
        }
        catch (Exception)
        {
            throw new AppException("The answers could not be read.");
        }
    }

    private static string FormatTime(int minutes)
    {
        var safeMinutes = minutes < 0 ? 0 : minutes;
        return $"{safeMinutes:00}:00";
    }
}
