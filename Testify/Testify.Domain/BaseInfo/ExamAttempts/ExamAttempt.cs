using System;
using System.Collections.Generic;
using Testify.Domain.BaseInfo.Answers;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Domain.BaseInfo.ExamAttempts;

public class ExamAttempt : IEntity
{
    public ExamAttempt()
    {
        Answers = new List<Answer>();
    }
    
    public int Id { get; set; }
    
    public int StudentId { get; set; }
    
    public User  Student { get; set; }
    
    public int? ExamId { get; set; }
    
    public Exam Exam { get; set; }
    
    public string ExamTitle { get; set; }
    
    public string InstructorFullName { get; set; }
    
    public int TotalScore { get; set; }
    
    public int Rate { get; set; }
    
    public List<Answer> Answers { get; set; }
    
    public int EarnedScore { get; set; }
    
    public DateTime Date { get; set; }
}
