namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedActualValueOnDisaggregators : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Disaggregators", "ActualValue", c => c.Double(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Disaggregators", "ActualValue");
        }
    }
}
