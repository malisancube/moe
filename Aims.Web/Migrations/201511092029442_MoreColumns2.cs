namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MoreColumns2 : DbMigration
    {
        public override void Up()
        {
            Sql("ALTER TABLE dbo.Projects ADD CONSTRAINT PK_projectId PRIMARY KEY CLUSTERED (projectId)");
            CreateTable(
                "dbo.ProjectCoRecepients",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(),
                        TypeOfRecepient = c.Int(nullable: false),
                        AmountReceived = c.Double(nullable: false),
                        Currency = c.String(),
                        ProjectId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Projects", t => t.ProjectId)
                .Index(t => t.ProjectId);
            
        }
        
        public override void Down()
        {
            Sql("ALTER TABLE dbo.Projects DROP CONSTRAINT PK_projectId");
            DropForeignKey("dbo.ProjectCoRecepients", "ProjectId", "dbo.Projects");
            DropIndex("dbo.ProjectCoRecepients", new[] { "ProjectId" });
            DropTable("dbo.ProjectCoRecepients");
        }
    }
}
