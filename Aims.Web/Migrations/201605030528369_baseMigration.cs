namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class baseMigration : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.IndicatorDisaggregators", "order", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.IndicatorDisaggregators", "order");
        }
    }
}
