namespace Testify.Persistence.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ConfigureExamProperty : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Exams", "Description", c => c.String(maxLength: 150));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Exams", "Description", c => c.String(nullable: false, maxLength: 150));
        }
    }
}
