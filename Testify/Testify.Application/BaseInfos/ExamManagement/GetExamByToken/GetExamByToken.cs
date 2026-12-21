using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamManagement.GetExamByToken;

public class GetExamByToken(
    IExamDataAccess examDataAccess, 
    IUserDataAccess userDataAccess,
    IPersonDataAccess personDataAccess) : IGetExamByToken
{
    public IGetExamByToken.Response Execute(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new AppException("Token cannot be null");

        if (!token.StartsWith("exam_"))
            throw new AppException("Invalid token");

        Exam exam = examDataAccess.GetExamByToken(token);

        if (exam is null)
            throw new AppException("Exam not found");

        if (exam.State == ExamState.Closed)
            throw new AppException("This exam is closed.");

        var instructor = personDataAccess.GetById(userDataAccess.GetById(exam.InstructorId).PersonId);

        return new IGetExamByToken.Response
        {
            Id = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            InstructorFullName = instructor.FirstName + " " + instructor.LastName,
            Difficulty = exam.Difficulty,
            Duration = exam.TimeLimit,
            TotalScore = exam.TotalScore
        };
    }
}