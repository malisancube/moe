namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ModelChanged : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ProjectIndicators", "firstDisaggregator_Id", "dbo.Disaggregators");
            DropForeignKey("dbo.ProjectIndicators", "secondDisaggregator_Id", "dbo.Disaggregators");
            DropIndex("dbo.ProjectIndicators", new[] { "firstDisaggregator_Id" });
            DropIndex("dbo.ProjectIndicators", new[] { "secondDisaggregator_Id" });
            DropColumn("dbo.ProjectIndicators", "firstDisaggregator_Id");
            DropColumn("dbo.ProjectIndicators", "secondDisaggregator_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectIndicators", "secondDisaggregator_Id", c => c.Guid());
            AddColumn("dbo.ProjectIndicators", "firstDisaggregator_Id", c => c.Guid());
            CreateIndex("dbo.ProjectIndicators", "secondDisaggregator_Id");
            CreateIndex("dbo.ProjectIndicators", "firstDisaggregator_Id");
            AddForeignKey("dbo.ProjectIndicators", "secondDisaggregator_Id", "dbo.Disaggregators", "disaggregatorId");
            AddForeignKey("dbo.ProjectIndicators", "firstDisaggregator_Id", "dbo.Disaggregators", "disaggregatorId");
        }
    }
}
