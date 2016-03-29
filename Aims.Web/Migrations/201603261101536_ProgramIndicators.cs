namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProgramIndicators : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.OfficeProgramIndicators",
                c => new
                    {
                        officeProgramIndicatorId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        keyInterventionAreaId = c.Guid(),
                    })
                .PrimaryKey(t => t.officeProgramIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.KeyInterventionAreas", t => t.keyInterventionAreaId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .Index(t => t.officeProgramId)
                .Index(t => t.indicatorId)
                .Index(t => t.keyInterventionAreaId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.OfficeProgramIndicators", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.OfficeProgramIndicators", "keyInterventionAreaId", "dbo.KeyInterventionAreas");
            DropForeignKey("dbo.OfficeProgramIndicators", "indicatorId", "dbo.Indicators");
            DropIndex("dbo.OfficeProgramIndicators", new[] { "keyInterventionAreaId" });
            DropIndex("dbo.OfficeProgramIndicators", new[] { "indicatorId" });
            DropIndex("dbo.OfficeProgramIndicators", new[] { "officeProgramId" });
            DropTable("dbo.OfficeProgramIndicators");
        }
    }
}
