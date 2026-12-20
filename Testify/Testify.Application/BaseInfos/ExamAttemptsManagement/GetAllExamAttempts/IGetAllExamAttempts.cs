using System.Linq;
using Testify.Domain.BaseInfo.ExamAttempts;

namespace Testify.Application.BaseInfos.ExamAttemptsManagement.GetAllExamAttempts;

public interface IGetAllExamAttempts
{
    IQueryable<ExamAttempt> Execute();
}