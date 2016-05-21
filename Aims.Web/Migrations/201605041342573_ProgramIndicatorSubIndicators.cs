namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProgramIndicatorSubIndicators : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ProgramIndicatorSubIndicators", "indicatorId", "dbo.Indicators");
            DropIndex("dbo.ProgramIndicatorSubIndicators", new[] { "indicatorId" });
            AddColumn("dbo.Indicators", "ProgramIndicatorSubIndicator_Id", c => c.Guid());
            CreateIndex("dbo.Indicators", "ProgramIndicatorSubIndicator_Id");
            AddForeignKey("dbo.Indicators", "ProgramIndicatorSubIndicator_Id", "dbo.ProgramIndicatorSubIndicators", "programIndicatorSubIndicatorId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Indicators", "ProgramIndicatorSubIndicator_Id", "dbo.ProgramIndicatorSubIndicators");
            DropIndex("dbo.Indicators", new[] { "ProgramIndicatorSubIndicator_Id" });
            DropColumn("dbo.Indicators", "ProgramIndicatorSubIndicator_Id");
            CreateIndex("dbo.ProgramIndicatorSubIndicators", "indicatorId");
            AddForeignKey("dbo.ProgramIndicatorSubIndicators", "indicatorId", "dbo.Indicators", "indicatorId");
        }
    }
}
