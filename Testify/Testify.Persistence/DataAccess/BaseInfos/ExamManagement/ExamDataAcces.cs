using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Domain.BaseInfo.Exams;

namespace Testify.Persistence.DataAccess.BaseInfos.ExamManagement;

public class ExamDataAcces(IDb db) : IExamDataAccess
{
    public void Create(Exam exam)
    {
        db.Add(exam);
    }
}