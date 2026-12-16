using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Application.BaseInfos.QuestionManagement.SearchQuestionOptions;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Persistence.DataAccess.BaseInfos.QuestionManagement;

public class QuestionOptionDataAccess(IDb db, ISearchQuestionOptions searchQuestionOptions) : IQuestionOptionDataAccess
{
    public void Create(QuestionOption questionOption)
    {
        db.Add(questionOption);
    }

    public IQueryable<QuestionOption> GetByQuestionId(int questionId)
    {
        return searchQuestionOptions.Respond(new ISearchQuestionOptions.Request
        {
            QuestionId = questionId
        });
    }
}