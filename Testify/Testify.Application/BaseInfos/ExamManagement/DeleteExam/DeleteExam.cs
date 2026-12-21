using System;
using System.Data.Entity;
using System.Linq;
using Testify.Domain.BaseInfo.Exams;

namespace Testify.Application.BaseInfos.ExamManagement.DeleteExam;

public class DeleteExam(IDb db) : IDeleteExam
{
    public void Execute(int examId)
    {
        if (examId <= 0)
            throw new ArgumentOutOfRangeException("Invalid Exam ID");

        var exam = db.Set<Exam>()
            .Include(e => e.Attempts.Select(a => a.Answers))
            .Include(e => e.Questions.Select(q => q.Options))
            .SingleOrDefault(e => e.Id == examId);

        if (exam is null)
            return;

        foreach (var attempt in exam.Attempts.ToList())
        {
            attempt.ExamId = null;
            attempt.Exam = null;

            foreach (var answer in attempt.Answers.ToList())
            {
                answer.QuestionId = null;
                answer.Question = null;
                answer.QuestionOptionId = null;
                answer.QuestionOption = null;
            }
        }

        db.SaveChanges();

        foreach (var question in exam.Questions.ToList())
            db.Remove(question);

        db.Remove(exam);
        db.SaveChanges();
    }
}
