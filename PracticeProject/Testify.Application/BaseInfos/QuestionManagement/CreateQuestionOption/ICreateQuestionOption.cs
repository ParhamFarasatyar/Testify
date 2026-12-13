using Testify.Domain.BaseInfo.Questions;

namespace Testify.Application.BaseInfos.QuestionManagement.CreateQuestionOption;

public interface ICreateQuestionOption
{
    QuestionOption Respond(Request request);
    
    public class Request
    {
        public int QuestionId { get; set; }
        
        public string Content { get; set; }
        
        public bool IsCorrect { get; set; }
    }
}