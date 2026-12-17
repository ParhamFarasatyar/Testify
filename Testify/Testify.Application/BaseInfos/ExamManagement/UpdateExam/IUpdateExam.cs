using System.Collections.Generic;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Application.BaseInfos.ExamManagement.UpdateExam;

public interface IUpdateExam
{
    void Execute(Request request);
    
    public class Request
    {
        public int Id { get; set; }
        
        public string Title { get; set; }
        
        public string Description { get; set; }
        
        public ExamState State { get; set; }
        
        public SkillLevel Difficulty { get; set; }
        
        public int TimeLimit { get; set; }
        
        public bool HasNegativePoint { get; set; }
        
        public int? IncorrectAnswerPerNegativePoint { get; set; }
        
        public List<Question> Questions { get; set; }
    }
}