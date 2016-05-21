namespace Aims.Tests.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initiallMigration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Data",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Item = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Data");
        }
    }
}
