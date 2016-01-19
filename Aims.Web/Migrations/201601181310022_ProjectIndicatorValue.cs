namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectIndicatorValue : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectIndicatorValues", "oct", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "nov", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "dec", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "jan", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "feb", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "mar", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "apr", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "may", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "jun", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "jul", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "aug", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "sept", c => c.Int());
            AddColumn("dbo.ProjectIndicatorValues", "confirmed", c => c.Boolean(nullable: false));
            DropColumn("dbo.ProjectIndicatorValues", "month");
            DropColumn("dbo.ProjectIndicatorValues", "value");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectIndicatorValues", "value", c => c.Int(nullable: false));
            AddColumn("dbo.ProjectIndicatorValues", "month", c => c.String(nullable: false));
            DropColumn("dbo.ProjectIndicatorValues", "confirmed");
            DropColumn("dbo.ProjectIndicatorValues", "sept");
            DropColumn("dbo.ProjectIndicatorValues", "aug");
            DropColumn("dbo.ProjectIndicatorValues", "jul");
            DropColumn("dbo.ProjectIndicatorValues", "jun");
            DropColumn("dbo.ProjectIndicatorValues", "may");
            DropColumn("dbo.ProjectIndicatorValues", "apr");
            DropColumn("dbo.ProjectIndicatorValues", "mar");
            DropColumn("dbo.ProjectIndicatorValues", "feb");
            DropColumn("dbo.ProjectIndicatorValues", "jan");
            DropColumn("dbo.ProjectIndicatorValues", "dec");
            DropColumn("dbo.ProjectIndicatorValues", "nov");
            DropColumn("dbo.ProjectIndicatorValues", "oct");
        }
    }
}
