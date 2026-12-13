using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Web.UI;
using EndPoint.WebForm.Helpers;
using Testify.Application.BaseInfos.ExamManagement.CreateExam;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class CreateExam : InstructorBasePage
{
    public ICreateExam CreateExamApp { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnCreateExam_Click(object sender, EventArgs e)
    {
        var questions = new JavaScriptSerializer().Deserialize<List<Question>>(hdnQuestions.Value);
        
        var request = new ICreateExam.Request
        {
            InstructorId = AuthCookie.Get().UserId,
            State = (ExamState)Convert.ToInt32(ddlState.SelectedValue),
            Title = tboxTitle.Text,
            Description = tboxTitle.Text,
            Difficulty = (SkillLevel)Convert.ToInt32(ddlDifficulty.SelectedValue),
            Questions = questions,
            TimeLimit = Convert.ToInt32(tboxTimeLimit.Text),
            HasNegativePoint = chkHasNegativePoint.Checked,
            IncorrectAnswersPerNegativePoint = Convert.ToInt32(tboxNegativePoint.Text)
        };

        var exam = CreateExamApp.Respond(request);
        
        SessionToast.SetSessionMessage($"New exam \"{exam.Title.Substring(0, Math.Min(exam.Title.Length, 5))}\" created");
    }
}