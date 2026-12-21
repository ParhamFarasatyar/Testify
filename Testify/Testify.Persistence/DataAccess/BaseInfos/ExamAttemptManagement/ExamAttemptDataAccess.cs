using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Domain.BaseInfo.ExamAttempts;

namespace Testify.Persistence.DataAccess.BaseInfos.ExamAttemptManagement;

public class ExamAttemptDataAccess(IDb db) : IExamAttemptDataAccess
{
    public void Create(ExamAttempt examAttempt)
    {
        db.Add(examAttempt);
    }

    public IQueryable<ExamAttempt> GetAll() => db.Query<ExamAttempt>();
}
