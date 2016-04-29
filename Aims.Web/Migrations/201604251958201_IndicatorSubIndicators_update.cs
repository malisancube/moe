namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IndicatorSubIndicators_update : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.IndicatorMeasureTypes",
                c => new
                    {
                        indicatorMeasureTypeId = c.Guid(nullable: false),
                        measureType = c.String(),
                    })
                .PrimaryKey(t => t.indicatorMeasureTypeId);
            
            CreateTable(
                "dbo.IndicatorSubIndicators",
                c => new
                    {
                        indicatorSubIndicatorId = c.Guid(nullable: false),
                        primaryIndicatorId = c.Guid(nullable: false),
                        subIndicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorSubIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.primaryIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.subIndicatorId)
                .Index(t => t.primaryIndicatorId)
                .Index(t => t.subIndicatorId);
            
            CreateTable(
                "dbo.OfficeIndicatorSubIndicators",
                c => new
                    {
                        officeIndicatorSubIndicatorId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                        indicatorSubIndicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.officeIndicatorSubIndicatorId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.IndicatorSubIndicators", t => t.indicatorSubIndicatorId)
                .Index(t => t.amrefOfficeId)
                .Index(t => t.indicatorSubIndicatorId);
            
            CreateTable(
                "dbo.ProgramIndicatorSubIndicators",
                c => new
                    {
                        programIndicatorSubIndicatorId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                        indicatorSubIndicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.programIndicatorSubIndicatorId)
                .ForeignKey("dbo.IndicatorSubIndicators", t => t.indicatorSubIndicatorId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .Index(t => t.officeProgramId)
                .Index(t => t.indicatorSubIndicatorId);
            
            AddColumn("dbo.ProjectIndicators", "cumulative", c => c.Boolean(nullable: false));
            AddColumn("dbo.ProjectIndicators", "reducing", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProgramIndicatorSubIndicators", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.ProgramIndicatorSubIndicators", "indicatorSubIndicatorId", "dbo.IndicatorSubIndicators");
            DropForeignKey("dbo.OfficeIndicatorSubIndicators", "indicatorSubIndicatorId", "dbo.IndicatorSubIndicators");
            DropForeignKey("dbo.OfficeIndicatorSubIndicators", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.IndicatorSubIndicators", "subIndicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorSubIndicators", "primaryIndicatorId", "dbo.Indicators");
            DropIndex("dbo.ProgramIndicatorSubIndicators", new[] { "indicatorSubIndicatorId" });
            DropIndex("dbo.ProgramIndicatorSubIndicators", new[] { "officeProgramId" });
            DropIndex("dbo.OfficeIndicatorSubIndicators", new[] { "indicatorSubIndicatorId" });
            DropIndex("dbo.OfficeIndicatorSubIndicators", new[] { "amrefOfficeId" });
            DropIndex("dbo.IndicatorSubIndicators", new[] { "subIndicatorId" });
            DropIndex("dbo.IndicatorSubIndicators", new[] { "primaryIndicatorId" });
            DropColumn("dbo.ProjectIndicators", "reducing");
            DropColumn("dbo.ProjectIndicators", "cumulative");
            DropTable("dbo.ProgramIndicatorSubIndicators");
            DropTable("dbo.OfficeIndicatorSubIndicators");
            DropTable("dbo.IndicatorSubIndicators");
            DropTable("dbo.IndicatorMeasureTypes");
        }
    }
}
