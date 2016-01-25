namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class doubledisaggregator : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.ProjectIndicatorValues", name: "Disaggregators_disaggregatorId", newName: "Disaggregators_Id");
            RenameIndex(table: "dbo.ProjectIndicatorValues", name: "IX_Disaggregators_disaggregatorId", newName: "IX_Disaggregators_Id");
            AddColumn("dbo.AggregatorDisaggregators", "disaggregator2", c => c.Guid(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AggregatorDisaggregators", "disaggregator2");
            RenameIndex(table: "dbo.ProjectIndicatorValues", name: "IX_Disaggregators_Id", newName: "IX_Disaggregators_disaggregatorId");
            RenameColumn(table: "dbo.ProjectIndicatorValues", name: "Disaggregators_Id", newName: "Disaggregators_disaggregatorId");
        }
    }
}
