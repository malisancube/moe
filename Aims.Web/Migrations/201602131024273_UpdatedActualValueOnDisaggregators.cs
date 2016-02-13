namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdatedActualValueOnDisaggregators : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Disaggregators", "ActualValue", c => c.Double());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Disaggregators", "ActualValue", c => c.Double(nullable: false));
        }
    }
}
