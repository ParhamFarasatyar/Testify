using System.Linq;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Application.BaseInfos.QuestionManagement.SearchQuestionOptions;

public interface ISearchQuestionOptions
{
    IQueryable<QuestionOption> Respond(Request request);

    public class Request
    {
        public int? Id { get; set; }
        
        public int? QuestionId { get; set; }
    }
}