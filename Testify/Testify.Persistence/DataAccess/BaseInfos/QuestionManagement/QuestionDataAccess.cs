using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Persistence.DataAccess.BaseInfos.QuestionManagement;

public class QuestionDataAccess(IDb db) : IQuestionDataAccess
{
    public void Create(Question question)
    {
        db.Add(question);
    }
}