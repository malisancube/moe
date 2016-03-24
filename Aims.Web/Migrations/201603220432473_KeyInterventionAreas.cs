namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KeyInterventionAreas : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.OfficeInterventionAreas",
                c => new
                    {
                        officeInterventionAreaId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                        keyInterventionAreaId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.officeInterventionAreaId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.KeyInterventionAreas", t => t.keyInterventionAreaId)
                .Index(t => t.amrefOfficeId)
                .Index(t => t.keyInterventionAreaId);
            
            CreateTable(
                "dbo.ProgramInterventionAreas",
                c => new
                    {
                        programInterventionAreaId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                        officeInterventionAreaId = c.String(),
                        OfficeInterventionAreas_officeInterventionAreaId = c.Guid(),
                    })
                .PrimaryKey(t => t.programInterventionAreaId)
                .ForeignKey("dbo.OfficeInterventionAreas", t => t.OfficeInterventionAreas_officeInterventionAreaId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .Index(t => t.officeProgramId)
                .Index(t => t.OfficeInterventionAreas_officeInterventionAreaId);
            
            CreateTable(
                "dbo.ProjectInterventionAreas",
                c => new
                    {
                        projectInterventionAreaId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        keyInterventionAreaId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectInterventionAreaId)
                .ForeignKey("dbo.KeyInterventionAreas", t => t.keyInterventionAreaId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.keyInterventionAreaId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectInterventionAreas", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectInterventionAreas", "keyInterventionAreaId", "dbo.KeyInterventionAreas");
            DropForeignKey("dbo.ProgramInterventionAreas", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.ProgramInterventionAreas", "OfficeInterventionAreas_officeInterventionAreaId", "dbo.OfficeInterventionAreas");
            DropForeignKey("dbo.OfficeInterventionAreas", "keyInterventionAreaId", "dbo.KeyInterventionAreas");
            DropForeignKey("dbo.OfficeInterventionAreas", "amrefOfficeId", "dbo.AmrefOffices");
            DropIndex("dbo.ProjectInterventionAreas", new[] { "keyInterventionAreaId" });
            DropIndex("dbo.ProjectInterventionAreas", new[] { "projectId" });
            DropIndex("dbo.ProgramInterventionAreas", new[] { "OfficeInterventionAreas_officeInterventionAreaId" });
            DropIndex("dbo.ProgramInterventionAreas", new[] { "officeProgramId" });
            DropIndex("dbo.OfficeInterventionAreas", new[] { "keyInterventionAreaId" });
            DropIndex("dbo.OfficeInterventionAreas", new[] { "amrefOfficeId" });
            DropTable("dbo.ProjectInterventionAreas");
            DropTable("dbo.ProgramInterventionAreas");
            DropTable("dbo.OfficeInterventionAreas");
        }
    }
}
