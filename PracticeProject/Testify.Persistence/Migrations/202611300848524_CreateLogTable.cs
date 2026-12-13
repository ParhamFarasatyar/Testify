namespace Testify.Persistence.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateLogTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Logs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date = c.DateTime(nullable: false),
                        Location = c.String(maxLength: 2000),
                        Ip = c.String(maxLength: 45),
                        Description = c.String(nullable: false),
                        ExceptionType = c.String(maxLength: 500),
                        StackTrace = c.String(),
                        RequestMethod = c.String(maxLength: 10),
                        UserId = c.Int(),
                        UserAgent = c.String(maxLength: 1000),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Logs");
        }
    }
}
