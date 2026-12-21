using System;
using System.Linq;
using Testify.Domain.BaseInfo.ExamAttempts;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamManagement.RateExam;

public class RateExam(IDb db) : IRateExam
{
    public void Execute(IRateExam.Request request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (request.Rate < 1 || request.Rate > 5)
            throw new AppException("Rating must be between 1 and 5.");

        if (request.ExamId <= 0)
            throw new AppException("Exam not found.");

        var exam = db.Set<Exam>().SingleOrDefault(item => item.Id == request.ExamId);

        if (exam is null)
            throw new AppException("Exam not found.");

        exam.Rate = request.Rate;

        foreach (var attempt in db.Set<ExamAttempt>().Where(item => item.ExamId == request.ExamId))
            attempt.Rate = request.Rate;

        db.SaveChanges();

        InstructorRatingCalculator.Recalculate(db, exam.InstructorId);
        db.SaveChanges();
    }
}
