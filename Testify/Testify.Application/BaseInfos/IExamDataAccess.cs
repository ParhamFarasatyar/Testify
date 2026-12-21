using Testify.Domain.BaseInfo.Exams;

namespace Testify.Application.BaseInfos;

public interface IExamDataAccess
{
    void Create(Exam exam);

    void DeleteById(int id);

    Exam GetById(int id);

    void Update(Exam exam);

    Exam GetExamByToken(string token);
}