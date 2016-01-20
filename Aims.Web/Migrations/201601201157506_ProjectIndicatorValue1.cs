namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectIndicatorValue1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectIndicatorValues", "month", c => c.String(nullable: false));
            AddColumn("dbo.ProjectIndicatorValues", "value", c => c.Int(nullable: false));
            AlterColumn("dbo.ProjectIndicatorValues", "disaggregator1", c => c.Guid());
            AlterColumn("dbo.ProjectIndicatorValues", "disaggregator2", c => c.Guid());
            DropColumn("dbo.ProjectIndicatorValues", "oct");
            DropColumn("dbo.ProjectIndicatorValues", "nov");
            DropColumn("dbo.ProjectIndicatorValues", "dec");
            DropColumn("dbo.ProjectIndicatorValues", "jan");
            DropColumn("dbo.ProjectIndicatorValues", "feb");
            DropColumn("dbo.ProjectIndicatorValues", "mar");
            DropColumn("dbo.ProjectIndicatorValues", "apr");
            DropColumn("dbo.ProjectIndicatorValues", "may");
            DropColumn("dbo.ProjectIndicatorValues", "jun");
            DropColumn("dbo.ProjectIndicatorValues", "jul");
            DropColumn("dbo.ProjectIndicatorValues", "aug");
            DropColumn("dbo.ProjectIndicatorValues", "sept");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectIndicatorValues", "sept", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "aug", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "jul", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "jun", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "may", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "apr", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "mar", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "feb", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "jan", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "dec", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "nov", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "oct", c => c.Int());
            AlterColumn("dbo.ProjectIndicatorValues", "disaggregator2", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProjectIndicatorValues", "disaggregator1", c => c.Guid(nullable: false));
            DropColumn("dbo.ProjectIndicatorValues", "value");
            DropColumn("dbo.ProjectIndicatorValues", "month");
        }
    }
}
