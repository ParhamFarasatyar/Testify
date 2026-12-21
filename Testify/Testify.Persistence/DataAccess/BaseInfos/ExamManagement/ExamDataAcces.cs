using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Application.BaseInfos.ExamManagement.SearchExams;
using Testify.Domain.BaseInfo.Exams;

namespace Testify.Persistence.DataAccess.BaseInfos.ExamManagement;

public class ExamDataAcces(IDb db, ISearchExams searchExams) : IExamDataAccess
{
    public void Create(Exam exam)
    {
        db.Add(exam);
    }

    public void DeleteById(int id)
    {
        var exam = GetById(id);

        if (exam is null)
            return;

        db.Remove(exam);
    }

    public Exam GetById(int id)
    {
        return searchExams.Respond(new ISearchExams.Request
        {
            Id = id
        }).SingleOrDefault(e => e.Id == id);
    }

    public void Update(Exam exam)
    {
        db.Update(exam);
    }

    public Exam GetExamByToken(string token)
    {
        return searchExams.Respond(null).SingleOrDefault(e => e.Token == token);
    }
}