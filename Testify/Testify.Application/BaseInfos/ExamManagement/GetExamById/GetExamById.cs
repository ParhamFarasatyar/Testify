using System;
using System.Linq;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamManagement.GetExamById;

public class GetExamById(
    IExamDataAccess examDataAccess,
    IQuestionDataAccess questionDataAccess,
    IQuestionOptionDataAccess questionOptionDataAccess) : IGetExamById
{
    public Exam Execute(int examId)
    {
        if (examId <= 0)
            throw new ArgumentOutOfRangeException("Invalid Exam ID");

        Exam exam = examDataAccess.GetById(examId);
        if (exam is null)
            throw new AppException("Exam not found");
        
        var questions = questionDataAccess.GetByExamId(exam.Id).ToList();

        foreach (Question question in questions)
        {
            question.Options = questionOptionDataAccess.GetByQuestionId(question.Id).ToList();
        }

        exam.Questions = questions;
        
        return exam;
    }
}