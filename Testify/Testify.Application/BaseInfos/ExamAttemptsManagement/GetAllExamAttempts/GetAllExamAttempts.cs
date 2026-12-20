using System.Linq;
using Testify.Domain.BaseInfo.ExamAttempts;

namespace Testify.Application.BaseInfos.ExamAttemptsManagement.GetAllExamAttempts;

public class GetAllExamAttempts(IExamAttemptDataAccess examAttemptDataAccess) : IGetAllExamAttempts
{
    public IQueryable<ExamAttempt> Execute() => examAttemptDataAccess.GetAll();
}