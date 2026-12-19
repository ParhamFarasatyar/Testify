using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using EndPoint.WebForm.Commons;
using static EndPoint.WebForm.Commons.Glossary;
using EndPoint.WebForm.Cookies;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.ExamManagement.CreateExam;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class AddExam : InstructorBasePage
{
    public ICreateExam CreateExamApp { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnCreateExam_Click(object sender, EventArgs e)
    {
        TryCatchException(() =>
        {
            var questions = new JavaScriptSerializer().Deserialize<List<Question>>(hdnQuestions.Value);
        
            var request = new ICreateExam.Request
            {
                InstructorId = AuthCookie.Get().UserId,
                State = (ExamState)Convert.ToInt32(ddlState.SelectedValue),
                Title = tboxTitle.Value,
                Description = string.IsNullOrWhiteSpace(tboxDescription.Text) ? null : tboxDescription.Text,
                Difficulty = (SkillLevel)Convert.ToInt32(ddlDifficulty.SelectedValue),
                Questions = questions,
                TimeLimit = tboxTimeLimit.Value,
                HasNegativePoint = chkHasNegativePoint.Checked,
                IncorrectAnswersPerNegativePoint = tboxNegativePoint.Value == 0 ? null : tboxNegativePoint.Value
            };

            var exam = CreateExamApp.Respond(request);
        
            SessionToast.SetSessionMessage($"New exam \"{exam.Title}\" created", MessageTypes.Success);

            RedirectTo(Instructors().Url);
        }, this);
    }
}