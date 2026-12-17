using System;
using System.Collections.Generic;
using System.Linq;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamManagement.UpdateExam;

public class UpdateExam(
    IExamDataAccess examDataAccess, 
    IDb db, 
    IQuestionDataAccess questionDataAccess, 
    IQuestionOptionDataAccess questionOptionDataAccess) : IUpdateExam
{
    public void Execute(IUpdateExam.Request request)
    {
        ValidateRequest(request);

        Exam exam = examDataAccess.GetById(request.Id);

        if (exam is null)
            throw new AppException("Exam not found");

        exam.Title = request.Title;
        exam.Description = request.Description;
        exam.Difficulty = request.Difficulty;
        exam.State = request.State;
        exam.TimeLimit = request.TimeLimit;
        exam.UpdatedAt = DateTime.UtcNow;
        exam.HasNegativePoint = request.HasNegativePoint;
        exam.IncorrectAnswersPerNegativePoint = request.IncorrectAnswerPerNegativePoint;

        List<Question> oldQuestions = questionDataAccess.GetByExamId(exam.Id).ToList();
        List<int> oldQuestionIds = oldQuestions.Select(q => q.Id).ToList();
        List<QuestionOption> oldOptions = questionOptionDataAccess.GetAll()
            .Where(o => oldQuestionIds.Contains(o.QuestionId)).ToList();

        foreach (Question oldQuestion in oldQuestions)
        {
            Question incoming = request.Questions.SingleOrDefault(q => q.Id == oldQuestion.Id);

            if (incoming is null)
            {
                questionDataAccess.DeleteById(oldQuestion.Id);
                continue;
            }

            oldQuestion.Title = incoming!.Title;
            oldQuestion.Content = incoming!.Content;
            oldQuestion.Grade = incoming!.Grade;

            foreach (QuestionOption oldOption in oldOptions.Where(o => o.QuestionId == oldQuestion.Id))
            {
                QuestionOption incomingOption = incoming.Options.SingleOrDefault(o => o.Id == oldOption.Id);

                if (incomingOption is null)
                {
                    questionOptionDataAccess.DeleteById(oldOption.Id);
                    continue;
                }

                oldOption.Content = incomingOption!.Content;
                oldOption.IsCorrect = incomingOption.IsCorrect;
            }
            foreach (QuestionOption newOption in incoming.Options.Where(o => o.Id == 0))
            {
                oldQuestion.Options.Add(new QuestionOption
                {
                    Content = newOption.Content,
                    IsCorrect = newOption.IsCorrect
                });
            }
        }

        foreach (Question newQuestion in request.Questions.Where(q => q.Id == 0))
        {
            exam.Questions.Add(newQuestion);
        }
        
        examDataAccess.Update(exam);
        db.SaveChanges();
    }

    private void ValidateRequest(IUpdateExam.Request request)
    {
        if (request is null)
            throw new ArgumentNullException("Invalid request");

        if (request.Id <= 0)
            throw new ArgumentOutOfRangeException("Invalid ID for exam");
        
        if ((request.Title is not null && request.Title?.Length > 50) ||
            (request.Description is not null && request.Description?.Length > 150))
            throw new AppException("Title or description field exceed the maximum allowed length");

        if (request.TimeLimit < 1 || request.TimeLimit > 180)
            throw new AppException("Time limit must between 1 or 180");

        if (request.HasNegativePoint &&
            (request.IncorrectAnswerPerNegativePoint is null || request.IncorrectAnswerPerNegativePoint <= 0))
            throw new AppException("Incorrect answer per negative point must be greater than zero");

        if (request.Questions.Count < 1)
            throw new AppException("Exams must have one or more questions");
    }
}