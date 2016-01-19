namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectIndicators : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectIndicators", "firstDisaggregator_Id", c => c.Guid());
            AddColumn("dbo.ProjectIndicators", "secondDisaggregator_Id", c => c.Guid());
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
            DropColumn("dbo.ProjectIndicators", "secondDisaggregator_Id");
            DropColumn("dbo.ProjectIndicators", "firstDisaggregator_Id");
        }
    }
}
