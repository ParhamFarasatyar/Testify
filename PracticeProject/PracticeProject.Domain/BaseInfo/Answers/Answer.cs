using PracticeProject.Domain.BaseInfo.Questions;
using PracticeProject.Domain.BaseInfo.Users;

namespace PracticeProject.Domain.BaseInfo.Answers;

public class Answer : IEntity
{
    public int Id { get; set; }
    
    public int StudentId { get; set; }
    
    public User Student { get; set; }
    
    public int QuestionId { get; set; }
    
    public Question Question { get; set; }
    
    public QuestionOption QuestionOption { get; set; }
}