namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedNewDisaggregatorField : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectIndicatorValues", "DisaggregatorValue", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectIndicatorValues", "DisaggregatorValue");
        }
    }
}
