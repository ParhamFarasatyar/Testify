using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos.QuestionManagement.SearchQuestions;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Persistence.DataAccess.BaseInfos.QuestionManagement;

public class SearchQuestions(IDb db) : ISearchQuestions
{
    public IQueryable<Question> Respond(ISearchQuestions.Request request)
    {
        return Respond(request, db.Query<Question>());
    }

    private IQueryable<Question> Respond(ISearchQuestions.Request request, IQueryable<Question> items)
    {
        if (request is null)
            return items;

        if (request.Id.HasValue)
            items = items.Where(q => q.Id == request.Id);

        if (request.ExamId.HasValue)
            items = items.Where(q => q.ExamId == request.ExamId);

        return items;
    }
}