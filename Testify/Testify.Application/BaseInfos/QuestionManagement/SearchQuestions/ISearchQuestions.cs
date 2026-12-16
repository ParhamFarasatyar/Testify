using System.Linq;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Application.BaseInfos.QuestionManagement.SearchQuestions;

public interface ISearchQuestions
{
    IQueryable<Question> Respond(Request request);

    public class Request
    {
        public int? Id { get; set; }
        
        public int? ExamId { get; set; }
    }
}