using System.Linq;
using Testify.Domain.BaseInfo.ExamAttempts;

namespace Testify.Application.BaseInfos;

public interface IExamAttemptDataAccess
{
    IQueryable<ExamAttempt> GetAll();
}