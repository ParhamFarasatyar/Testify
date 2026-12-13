using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Persistence.DataAccess.BaseInfos.QuestionManagement;

public class QuestionOptionDataAccess(IDb db) : IQuestionOptionDataAccess
{
    public void Create(QuestionOption questionOption)
    {
        db.Add(questionOption);
    }
}