using System;
using System.Linq;
using System.Web.Script.Serialization;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Extensions;
using Testify.Application.BaseInfos.ExamManagement.GetExamById;

namespace EndPoint.WebForm;

public partial class EditExam : InstructorBasePage
{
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
                        })
                        .ToList()
                })
                .ToList();

            hdnQuestions.Value = new JavaScriptSerializer().Serialize(questions);
        }, this);
    }

    protected void btnSaveExam_Click(object sender, EventArgs e)
    {
        
    }
}