namespace Testify.Persistence.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KeepAttemptsAfterExamDelete : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Answers", "IX_Answer_ExamAttempt_Question");
            DropIndex("dbo.ExamAttempts", "IX_ExamAttempt_Student_Exam");
            AddColumn("dbo.Answers", "QuestionTitle", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.Answers", "SelectedOption", c => c.String(maxLength: 200));
            AddColumn("dbo.Answers", "IsCorrect", c => c.Boolean(nullable: false));
            AddColumn("dbo.ExamAttempts", "ExamTitle", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.ExamAttempts", "InstructorFullName", c => c.String(maxLength: 200));
            AddColumn("dbo.ExamAttempts", "TotalScore", c => c.Int(nullable: false));
            AddColumn("dbo.ExamAttempts", "Rate", c => c.Int(nullable: false));
            AlterColumn("dbo.Answers", "QuestionId", c => c.Int());
            AlterColumn("dbo.ExamAttempts", "ExamId", c => c.Int());
            CreateIndex("dbo.Answers", "QuestionId");
            CreateIndex("dbo.Answers", "ExamAttemptId");
            CreateIndex("dbo.ExamAttempts", "StudentId");
            CreateIndex("dbo.ExamAttempts", "ExamId");

            Sql(@"
UPDATE a SET
    a.ExamTitle = e.Title,
    a.InstructorFullName = LTRIM(RTRIM(p.FirstName + ' ' + ISNULL(p.LastName, ''))),
    a.TotalScore = CASE WHEN e.TotalScore > 0 THEN e.TotalScore ELSE ISNULL((SELECT SUM(q.Grade) FROM dbo.Questions q WHERE q.ExamId = e.Id), 0) END,
    a.Rate = e.Rate
FROM dbo.ExamAttempts a
INNER JOIN dbo.Exams e ON a.ExamId = e.Id
INNER JOIN dbo.Users u ON e.InstructorId = u.Id
INNER JOIN dbo.Persons p ON u.PersonId = p.Id;

UPDATE an SET
    an.QuestionTitle = q.Title,
    an.SelectedOption = qo.Content,
    an.IsCorrect = CASE WHEN qo.IsCorrect = 1 THEN 1 ELSE 0 END
FROM dbo.Answers an
INNER JOIN dbo.Questions q ON an.QuestionId = q.Id
LEFT JOIN dbo.QuestionOptions qo ON an.QuestionOptionId = qo.Id;
");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ExamAttempts", new[] { "ExamId" });
            DropIndex("dbo.ExamAttempts", new[] { "StudentId" });
            DropIndex("dbo.Answers", new[] { "ExamAttemptId" });
            DropIndex("dbo.Answers", new[] { "QuestionId" });
            AlterColumn("dbo.ExamAttempts", "ExamId", c => c.Int(nullable: false));
            AlterColumn("dbo.Answers", "QuestionId", c => c.Int(nullable: false));
            DropColumn("dbo.ExamAttempts", "Rate");
            DropColumn("dbo.ExamAttempts", "TotalScore");
            DropColumn("dbo.ExamAttempts", "InstructorFullName");
            DropColumn("dbo.ExamAttempts", "ExamTitle");
            DropColumn("dbo.Answers", "IsCorrect");
            DropColumn("dbo.Answers", "SelectedOption");
            DropColumn("dbo.Answers", "QuestionTitle");
            CreateIndex("dbo.ExamAttempts", new[] { "StudentId", "ExamId" }, unique: true, name: "IX_ExamAttempt_Student_Exam");
            CreateIndex("dbo.Answers", new[] { "ExamAttemptId", "QuestionId" }, unique: true, name: "IX_Answer_ExamAttempt_Question");
        }
    }
}
