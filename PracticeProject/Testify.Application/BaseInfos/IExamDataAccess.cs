using Testify.Domain.BaseInfo.Exams;

namespace Testify.Application.BaseInfos;

public interface IExamDataAccess
{
    void Create(Exam exam);
}