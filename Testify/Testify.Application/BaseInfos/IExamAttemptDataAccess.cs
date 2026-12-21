using System.Linq;
using Testify.Domain.BaseInfo.ExamAttempts;

namespace Testify.Application.BaseInfos;

public interface IExamAttemptDataAccess
{
    void Create(ExamAttempt examAttempt);

    IQueryable<ExamAttempt> GetAll();
}
