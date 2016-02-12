namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectIndicatorRectified : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProjectIndicators", new[] { "aggregatorId" });
            AddColumn("dbo.ProjectIndicators", "firstDisaggregator_Id", c => c.Guid());
            AddColumn("dbo.ProjectIndicators", "secondDisaggregator_Id", c => c.Guid());
            AlterColumn("dbo.ProjectIndicators", "aggregatorId", c => c.Guid());
            AlterColumn("dbo.ProjectIndicators", "disaggregator1", c => c.Guid());
            AlterColumn("dbo.ProjectIndicators", "disaggregator2", c => c.Guid());
            CreateIndex("dbo.ProjectIndicators", "aggregatorId");
            CreateIndex("dbo.ProjectIndicators", "firstDisaggregator_Id");
            CreateIndex("dbo.ProjectIndicators", "secondDisaggregator_Id");
            AddForeignKey("dbo.ProjectIndicators", "firstDisaggregator_Id", "dbo.Disaggregators", "disaggregatorId");
            AddForeignKey("dbo.ProjectIndicators", "secondDisaggregator_Id", "dbo.Disaggregators", "disaggregatorId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectIndicators", "secondDisaggregator_Id", "dbo.Disaggregators");
            DropForeignKey("dbo.ProjectIndicators", "firstDisaggregator_Id", "dbo.Disaggregators");
            DropIndex("dbo.ProjectIndicators", new[] { "secondDisaggregator_Id" });
            DropIndex("dbo.ProjectIndicators", new[] { "firstDisaggregator_Id" });
            DropIndex("dbo.ProjectIndicators", new[] { "aggregatorId" });
            AlterColumn("dbo.ProjectIndicators", "disaggregator2", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProjectIndicators", "disaggregator1", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProjectIndicators", "aggregatorId", c => c.Guid(nullable: false));
            DropColumn("dbo.ProjectIndicators", "secondDisaggregator_Id");
            DropColumn("dbo.ProjectIndicators", "firstDisaggregator_Id");
            CreateIndex("dbo.ProjectIndicators", "aggregatorId");
        }
    }
}
