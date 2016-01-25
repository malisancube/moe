namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class projectindicatorvalue : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectIndicatorValues", "comments", c => c.String());
            AddColumn("dbo.ProjectIndicatorValues", "ActualValue", c => c.Double());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectIndicatorValues", "value");
            DropColumn("dbo.ProjectIndicatorValues", "comments");
        }
    }
}
