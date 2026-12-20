namespace Testify.Persistence.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ConfigureExamAttemptAndExamProperty : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ExamAttempts", "EarnedScore", c => c.Int(nullable: false));
            AddColumn("dbo.ExamAttempts", "Date", c => c.DateTime(nullable: false));
            AddColumn("dbo.Exams", "TotalScore", c => c.Int(nullable: false));
            AddColumn("dbo.Exams", "Rate", c => c.Int(nullable: false));
            DropColumn("dbo.ExamAttempts", "TotalScore");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ExamAttempts", "TotalScore", c => c.Int(nullable: false));
            DropColumn("dbo.Exams", "Rate");
            DropColumn("dbo.Exams", "TotalScore");
            DropColumn("dbo.ExamAttempts", "Date");
            DropColumn("dbo.ExamAttempts", "EarnedScore");
        }
    }
}
