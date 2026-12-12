using System.Collections.Generic;
using PracticeProject.Domain.BaseInfo.Answers;
using PracticeProject.Domain.BaseInfo.Exams;
using PracticeProject.Domain.BaseInfo.Users;

namespace PracticeProject.Domain.BaseInfo.ExamAttempts;

public class ExamAttempt : IEntity
{
    public ExamAttempt()
    {
        Answers = new List<Answer>();
    }
    
    public int Id { get; set; }
    
    public int StudentId { get; set; }
    
    public User  Student { get; set; }
    
    public int ExamId { get; set; }
    
    public Exam Exam { get; set; }
    
    public List<Answer> Answers { get; set; }
    
    public int TotalScore { get; set; }
}