using System;
using System.Linq;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Application.BaseInfos.ExamManagement;

internal static class InstructorRatingCalculator
{
    public static void Recalculate(IDb db, int instructorId)
    {
        var instructor = db.Set<User>().SingleOrDefault(user => user.Id == instructorId);

        if (instructor is null)
            return;

        var rates = db.Query<Exam>()
            .Where(exam => exam.InstructorId == instructorId && exam.Rate > 0)
            .Select(exam => exam.Rate)
            .ToList();

        instructor.Rate = rates.Count == 0
            ? 0m
            : Math.Round((decimal)rates.Average(), 2);
    }
}
