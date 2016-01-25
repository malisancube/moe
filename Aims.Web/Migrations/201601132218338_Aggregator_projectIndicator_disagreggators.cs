namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Aggregator_projectIndicator_disagreggators : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Aggregators", "defaultAggregator", c => c.Boolean(nullable: false));
            AddColumn("dbo.ProjectIndicators", "disaggregator1", c => c.Guid(nullable: false));
            AddColumn("dbo.ProjectIndicators", "disaggregator2", c => c.Guid(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectIndicators", "disaggregator2");
            DropColumn("dbo.ProjectIndicators", "disaggregator1");
            DropColumn("dbo.Aggregators", "defaultAggregator");
        }
    }
}
