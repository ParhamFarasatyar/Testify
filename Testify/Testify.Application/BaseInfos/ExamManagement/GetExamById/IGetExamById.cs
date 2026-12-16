using Testify.Domain.BaseInfo.Exams;

namespace Testify.Application.BaseInfos.ExamManagement.GetExamById;

public interface IGetExamById
{
    Exam Execute(int examId);
}