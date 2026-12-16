using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos.QuestionManagement.SearchQuestionOptions;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Persistence.DataAccess.BaseInfos.QuestionManagement;

public class SearchQuestionOptions(IDb db) : ISearchQuestionOptions
{
    public IQueryable<QuestionOption> Respond(ISearchQuestionOptions.Request request)
    {
        return Respond(request, db.Query<QuestionOption>());
    }

    private IQueryable<QuestionOption> Respond(ISearchQuestionOptions.Request request, IQueryable<QuestionOption> items)
    {
        if (request is null)
            return items;

        if (request.Id.HasValue)
            items = items.Where(o => o.Id == request.Id);

        if (request.QuestionId.HasValue)
            items = items.Where(o => o.QuestionId == request.QuestionId);

        return items;
    }
}