namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedProgramIntervention : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProgramInterventionAreas",
                c => new
                    {
                        programInterventionAreaId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                        keyInterventionAreaId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.programInterventionAreaId)
                .ForeignKey("dbo.KeyInterventionAreas", t => t.keyInterventionAreaId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .Index(t => t.officeProgramId)
                .Index(t => t.keyInterventionAreaId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProgramInterventionAreas", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.ProgramInterventionAreas", "keyInterventionAreaId", "dbo.KeyInterventionAreas");
            DropIndex("dbo.ProgramInterventionAreas", new[] { "keyInterventionAreaId" });
            DropIndex("dbo.ProgramInterventionAreas", new[] { "officeProgramId" });
            DropTable("dbo.ProgramInterventionAreas");
        }
    }
}
