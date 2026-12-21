using Testify.Domain.BaseInfo.ExamAttempts;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Domain.BaseInfo.Answers;

public class Answer : IEntity
{
    public int Id { get; set; }
    
    public int? QuestionId { get; set; }
    
    public Question Question { get; set; }
    
    public int? QuestionOptionId { get; set; }
    
    public QuestionOption QuestionOption { get; set; }
    
    public string QuestionTitle { get; set; }
    
    public string SelectedOption { get; set; }
    
    public bool IsCorrect { get; set; }
    
    public int ExamAttemptId { get; set; }

    public ExamAttempt ExamAttempt { get; set; }
}
