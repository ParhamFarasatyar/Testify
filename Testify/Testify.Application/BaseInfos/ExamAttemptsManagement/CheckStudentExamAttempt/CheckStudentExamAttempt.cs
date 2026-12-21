using System;
using System.Linq;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamAttemptsManagement.CheckStudentExamAttempt;

public class CheckStudentExamAttempt(IExamAttemptDataAccess examAttemptDataAccess) : ICheckStudentExamAttempt
{
    public ICheckStudentExamAttempt.Response Execute(ICheckStudentExamAttempt.Request request)
    {
        ValidateRequest(request);

        var hasAttempted = examAttemptDataAccess.GetAll()
            .Any(attempt => attempt.StudentId == request.StudentId && attempt.ExamId == request.ExamId);

        return new ICheckStudentExamAttempt.Response
        {
            HasAttempted = hasAttempted
        };
    }

    private static void ValidateRequest(ICheckStudentExamAttempt.Request request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (request.ExamId <= 0)
            throw new AppException("Exam not found.");

        if (request.StudentId <= 0)
            throw new AppException("Student not found.");
    }
}
