using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using EndPoint.WebForm.Commons;
using static EndPoint.WebForm.Commons.Glossary;
using EndPoint.WebForm.Extensions;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.BaseInfos.ExamManagement.GetExamById;
using Testify.Application.BaseInfos.ExamManagement.UpdateExam;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class EditExam : InstructorBasePage
{
    public IUpdateExam UpdateExam { get; set; }
    
    public IGetExamById GetExamById { get; set; }
    
    private int ExamId => Request.QueryString.GetId();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;
        
        TryCatchException(() =>
        {
            var exam = GetExamById.Execute(ExamId);

            tboxTitle.Value = exam.Title;
            tboxDescription.Text = exam.Description;
            ddlState.SelectedIndex = Convert.ToInt32(exam.State);
            ddlDifficulty.SelectedIndex = Convert.ToInt32(exam.Difficulty);
            tboxTimeLimit.Value = exam.TimeLimit;
            chkHasNegativePoint.Checked = exam.HasNegativePoint;
            tboxNegativePoint.Value = exam.IncorrectAnswersPerNegativePoint ?? 0;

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
                            option.Content,
                            option.IsCorrect
                        }).ToList()
                }).ToList();

            hdnQuestions.Value = new JavaScriptSerializer().Serialize(questions);
        }, this);
    }

    protected void btnSaveExam_Click(object sender, EventArgs e)
    {
        TryCatchException(() =>
        {
            IUpdateExam.Request request = new IUpdateExam.Request
            {
                Id = ExamId,
                Title = string.IsNullOrWhiteSpace(tboxTitle.Value) ? null : tboxTitle.Value,
                Description = string.IsNullOrWhiteSpace(tboxDescription.Text) ? null : tboxDescription.Text,
                Difficulty = (SkillLevel)Convert.ToInt32(ddlDifficulty.SelectedValue),
                State = (ExamState)Convert.ToInt32(ddlState.SelectedValue),
                HasNegativePoint = chkHasNegativePoint.Checked,
                TimeLimit = tboxTimeLimit.Value,
                IncorrectAnswerPerNegativePoint = tboxNegativePoint.Value,
                Questions = new JavaScriptSerializer().Deserialize<List<Question>>(hdnQuestions.Value)
            };
            
            UpdateExam.Execute(request);
            
            SessionToast.SetSessionMessage("Exam Updated", MessageTypes.Success);
            RedirectTo(Instructors().Url);
        }, this);
    }
}