using System.Linq;
using Testify.Domain.BaseInfo.Answers;

namespace Testify.Application.BaseInfos;

public interface IAnswerDataAccess
{
    IQueryable<Answer> GetByExamAttemptId(int examAttemptId);
}
