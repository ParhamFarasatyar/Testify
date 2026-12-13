using System;
using System.Collections.Generic;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Application.BaseInfos.ExamManagement.CreateExam;

public interface ICreateExam
{
    Exam Respond(Request request);
    
    public class Request
    {
        public int InstructorId { get; set; }
        
        public ExamState State { get; set; }
        
        public string Title { get; set; }
        
        public string Description { get; set; }
        
        public SkillLevel Difficulty { get; set; }
        
        public List<Question> Questions { get; set; }
        
        public int TimeLimit { get; set; }
        
        public bool HasNegativePoint { get; set; }
        
        public int? IncorrectAnswersPerNegativePoint { get; set; }
    }
}