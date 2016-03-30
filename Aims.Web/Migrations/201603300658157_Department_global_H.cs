namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Department_global_H : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.FocusAreaIndicators",
                c => new
                    {
                        focusAreaindicatorId = c.Guid(nullable: false),
                        focusAreaId = c.Guid(nullable: false),
                        indicatorCode = c.String(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.focusAreaindicatorId)
                .ForeignKey("dbo.FocusAreas", t => t.focusAreaId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .Index(t => t.focusAreaId)
                .Index(t => t.indicatorId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.FocusAreaIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.FocusAreaIndicators", "focusAreaId", "dbo.FocusAreas");
            DropIndex("dbo.FocusAreaIndicators", new[] { "indicatorId" });
            DropIndex("dbo.FocusAreaIndicators", new[] { "focusAreaId" });
            DropTable("dbo.FocusAreaIndicators");
        }
    }
}
