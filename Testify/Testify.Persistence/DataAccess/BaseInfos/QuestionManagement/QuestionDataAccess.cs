using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Application.BaseInfos.QuestionManagement.SearchQuestions;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Persistence.DataAccess.BaseInfos.QuestionManagement;

public class QuestionDataAccess(IDb db, ISearchQuestions searchQuestions) : IQuestionDataAccess
{
    public void Create(Question question)
    {
        db.Add(question);
    }

    public IQueryable<Question> GetByExamId(int examId)
    {
        return searchQuestions.Respond(new ISearchQuestions.Request
        {
            ExamId = examId
        });
    }
}