namespace PracticeProject.Persistence.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NewEntitiesAdded : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Answers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        QuestionId = c.Int(nullable: false),
                        QuestionOptionId = c.Int(),
                        ExamAttemptId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ExamAttempts", t => t.ExamAttemptId, cascadeDelete: true)
                .ForeignKey("dbo.Questions", t => t.QuestionId)
                .ForeignKey("dbo.QuestionOptions", t => t.QuestionOptionId)
                .Index(t => new { t.ExamAttemptId, t.QuestionId }, unique: true, name: "IX_Answer_ExamAttempt_Question")
                .Index(t => t.QuestionOptionId);
            
            CreateTable(
                "dbo.ExamAttempts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        ExamId = c.Int(nullable: false),
                        TotalScore = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Exams", t => t.ExamId)
                .ForeignKey("dbo.Users", t => t.StudentId, cascadeDelete: true)
                .Index(t => new { t.StudentId, t.ExamId }, unique: true, name: "IX_ExamAttempt_Student_Exam");
            
            CreateTable(
                "dbo.Exams",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InstructorId = c.Int(nullable: false),
                        State = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 50),
                        Description = c.String(nullable: false, maxLength: 150),
                        Difficulty = c.Int(nullable: false),
                        TimeLimit = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        StartedAt = c.DateTime(),
                        FinishedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(nullable: false),
                        HasNegativePoint = c.Boolean(nullable: false),
                        IncorrectAnswersPerNegativePoint = c.Int(),
                        Token = c.String(nullable: false, maxLength: 200),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InstructorId, cascadeDelete: true)
                .Index(t => t.InstructorId);
            
            CreateTable(
                "dbo.Questions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ExamId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 50),
                        Content = c.String(nullable: false, maxLength: 2000),
                        Grade = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Exams", t => t.ExamId, cascadeDelete: true)
                .Index(t => t.ExamId);
            
            CreateTable(
                "dbo.QuestionOptions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        QuestionId = c.Int(nullable: false),
                        Content = c.String(nullable: false, maxLength: 200),
                        IsCorrect = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Questions", t => t.QuestionId, cascadeDelete: true)
                .Index(t => t.QuestionId);
            
            AddColumn("dbo.Users", "SkillLevel", c => c.Int());
            AddColumn("dbo.Users", "TotalXp", c => c.Int());
            AddColumn("dbo.Users", "Rate", c => c.Decimal(nullable: false, precision: 3, scale: 2));
            CreateIndex("dbo.Users", "Email", unique: true, name: "IX_User_Email");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Answers", "QuestionOptionId", "dbo.QuestionOptions");
            DropForeignKey("dbo.Answers", "QuestionId", "dbo.Questions");
            DropForeignKey("dbo.ExamAttempts", "StudentId", "dbo.Users");
            DropForeignKey("dbo.ExamAttempts", "ExamId", "dbo.Exams");
            DropForeignKey("dbo.Questions", "ExamId", "dbo.Exams");
            DropForeignKey("dbo.QuestionOptions", "QuestionId", "dbo.Questions");
            DropForeignKey("dbo.Exams", "InstructorId", "dbo.Users");
            DropForeignKey("dbo.Answers", "ExamAttemptId", "dbo.ExamAttempts");
            DropIndex("dbo.QuestionOptions", new[] { "QuestionId" });
            DropIndex("dbo.Questions", new[] { "ExamId" });
            DropIndex("dbo.Users", "IX_User_Email");
            DropIndex("dbo.Exams", new[] { "InstructorId" });
            DropIndex("dbo.ExamAttempts", "IX_ExamAttempt_Student_Exam");
            DropIndex("dbo.Answers", new[] { "QuestionOptionId" });
            DropIndex("dbo.Answers", "IX_Answer_ExamAttempt_Question");
            DropColumn("dbo.Users", "Rate");
            DropColumn("dbo.Users", "TotalXp");
            DropColumn("dbo.Users", "SkillLevel");
            DropTable("dbo.QuestionOptions");
            DropTable("dbo.Questions");
            DropTable("dbo.Exams");
            DropTable("dbo.ExamAttempts");
            DropTable("dbo.Answers");
        }
    }
}
