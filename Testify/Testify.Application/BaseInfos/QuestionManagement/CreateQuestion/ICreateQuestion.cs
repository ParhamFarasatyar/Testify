using System.Collections.Generic;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Application.BaseInfos.QuestionManagement.CreateQuestion;

public interface ICreateQuestion
{
    Question Respond(Request request);
    
    public class Request
    {
        public int ExamId { get; set; }
        
        public string Title { get; set; }
        
        public string Content { get; set; }
        
        public int Grade { get; set; }
        
        public List<QuestionOption> Options { get; set; }
    }
}