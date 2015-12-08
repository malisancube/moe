namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Added_ProjectRecepientType : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectCoRecepients",
                c => new
                    {
                        projectCoRecepientId = c.Guid(nullable: false),
                        projectRecepientTypeName = c.String(nullable: false),
                        projectRecepientTypeId = c.Guid(nullable: false),
                        AmountReceived = c.Double(nullable: false),
                        Currency = c.String(nullable: false),
                        ProjectId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectCoRecepientId)
                .ForeignKey("dbo.Projects", t => t.ProjectId)
                .Index(t => t.ProjectId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectCoRecepients", "projectRecepientTypeId", "dbo.ProjectRecepientTypes");
            DropForeignKey("dbo.ProjectCoRecepients", "ProjectId", "dbo.Projects");
            DropIndex("dbo.ProjectCoRecepients", new[] { "ProjectId" });
            DropIndex("dbo.ProjectCoRecepients", new[] { "projectRecepientTypeId" });
            DropTable("dbo.ProjectCoRecepients");
        }
    }
}
