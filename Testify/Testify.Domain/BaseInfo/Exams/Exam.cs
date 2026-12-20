using System;
using System.Collections.Generic;
using Testify.Domain.BaseInfo.ExamAttempts;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Domain.BaseInfo.Exams;

public class Exam : IEntity
{
    public Exam()
    {
        Questions = new List<Question>();
        Attempts = new List<ExamAttempt>();
        Token = $"exam_{Guid.NewGuid()}";
    }
    
    public int Id { get; set; }
    
    public int InstructorId { get; set; }
    
    public User Instructor { get; set; }
    
    public ExamState State { get; set; }
    
    public string Title { get; set; }
    
    public string Description { get; set; }
    
    public SkillLevel Difficulty { get; set; }

    public List<Question> Questions { get; set; }

    public List<ExamAttempt> Attempts { get; set; }
    
    public int TimeLimit { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime? StartedAt { get; set; }
    
    public DateTime? FinishedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    
    public bool HasNegativePoint { get; set; }
    
    public int? IncorrectAnswersPerNegativePoint { get; set; }
    
    public string Token { get; set; }
    
    public int TotalScore { get; set; }
    
    public int Rate { get; set; }
}