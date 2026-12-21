using System;
using System.Collections.Generic;
using System.Linq;
using Testify.Domain.BaseInfo.Answers;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamManagement.UpdateExam;

public class UpdateExam(IDb db) : IUpdateExam
{
    public void Execute(IUpdateExam.Request request)
    {
        ValidateRequest(request);

        var exam = db.Set<Exam>().SingleOrDefault(e => e.Id == request.Id);

        if (exam is null)
            throw new AppException("Exam not found");

        UpdateExamFields(exam, request);

        foreach (var oldQuestion in LoadOldQuestions(exam.Id))
            UpdateQuestion(oldQuestion, request.Questions);

        foreach (var newQuestion in request.Questions.Where(q => q.Id == 0))
            AddNewQuestion(exam.Id, newQuestion);

        exam.TotalScore = exam.Questions.Sum(q => q.Grade);

        db.SaveChanges();
    }

    private void UpdateExamFields(Exam exam, IUpdateExam.Request request)
    {
        exam.Title = request.Title;
        exam.Description = request.Description;
        exam.Difficulty = request.Difficulty;
        exam.State = request.State;
        exam.TimeLimit = request.TimeLimit;
        exam.UpdatedAt = DateTime.UtcNow;
        exam.HasNegativePoint = request.HasNegativePoint;
        exam.IncorrectAnswersPerNegativePoint = request.IncorrectAnswerPerNegativePoint;
    }

    private List<Question> LoadOldQuestions(int examId)
    {
        return db.Set<Question>().Where(q => q.ExamId == examId).ToList();
    }

    private void UpdateQuestion(Question oldQuestion, List<Question> incomingQuestions)
    {
        var incoming = incomingQuestions.SingleOrDefault(q => q.Id == oldQuestion.Id);

        if (incoming is null)
        {
            DeleteQuestion(oldQuestion);
            return;
        }

        oldQuestion.Title = incoming.Title;
        oldQuestion.Content = incoming.Content;
        oldQuestion.Grade = incoming.Grade;

        UpdateOptions(oldQuestion.Id, incoming.Options ?? new List<QuestionOption>());
    }

    private void UpdateOptions(int questionId, List<QuestionOption> incomingOptions)
    {
        var oldOptions = db.Set<QuestionOption>()
            .Where(o => o.QuestionId == questionId)
            .ToList();

        foreach (var oldOption in oldOptions)
        {
            var incomingOption = incomingOptions.SingleOrDefault(o => o.Id == oldOption.Id);

            if (incomingOption is null)
            {
                if (db.Set<Answer>().Any(a => a.QuestionOptionId == oldOption.Id))
                    throw new AppException("Cannot remove an option that has student answers.");

                db.Remove(oldOption);
                continue;
            }

            oldOption.Content = incomingOption.Content;
            oldOption.IsCorrect = incomingOption.IsCorrect;
        }

        foreach (var newOption in incomingOptions.Where(o => o.Id == 0))
            db.Add(new QuestionOption
            {
                QuestionId = questionId,
                Content = newOption.Content,
                IsCorrect = newOption.IsCorrect
            });
    }

    private void DeleteQuestion(Question question)
    {
        if (db.Set<Answer>().Any(a => a.QuestionId == question.Id))
            throw new AppException("Cannot remove a question that has student answers.");

        var options = db.Set<QuestionOption>()
            .Where(o => o.QuestionId == question.Id)
            .ToList();

        foreach (var option in options)
            db.Remove(option);

        db.Remove(question);
    }

    private void AddNewQuestion(int examId, Question newQuestion)
    {
        db.Add(new Question
        {
            ExamId = examId,
            Title = newQuestion.Title,
            Content = newQuestion.Content,
            Grade = newQuestion.Grade,
            Options = (newQuestion.Options ?? new List<QuestionOption>())
                .Select(o => new QuestionOption
                {
                    Content = o.Content,
                    IsCorrect = o.IsCorrect
                }).ToList()
        });
    }

    private void ValidateRequest(IUpdateExam.Request request)
    {
        if (request is null)
            throw new ArgumentNullException("Invalid request");

        if (request.Id <= 0)
            throw new ArgumentOutOfRangeException("Invalid ID for exam");

        if ((request.Title is not null && request.Title.Length > 50) ||
            (request.Description is not null && request.Description.Length > 150))
            throw new AppException("Title or description field exceed the maximum allowed length");

        if (request.TimeLimit < 1 || request.TimeLimit > 180)
            throw new AppException("Time limit must between 1 or 180");

        if (request.HasNegativePoint &&
            (request.IncorrectAnswerPerNegativePoint is null || request.IncorrectAnswerPerNegativePoint <= 0))
            throw new AppException("Incorrect answer per negative point must be greater than zero");

        if (request.Questions is null || request.Questions.Count < 1)
            throw new AppException("Exams must have one or more questions");
    }
}