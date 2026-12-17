using System.Linq;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Application.BaseInfos;

public interface IQuestionDataAccess
{
    void Create(Question question);

    IQueryable<Question> GetByExamId(int examId);

    Question GetById(int id);

    void DeleteById(int id);
}