using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Domain.BaseInfo.Answers;

namespace Testify.Persistence.DataAccess.BaseInfos.ExamAttemptManagement;

public class AnswerDataAccess(IDb db) : IAnswerDataAccess
{
    public IQueryable<Answer> GetByExamAttemptId(int examAttemptId)
    {
        return db.Query<Answer>().Where(answer => answer.ExamAttemptId == examAttemptId);
    }
}
