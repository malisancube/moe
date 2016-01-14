namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Aggregator_projectIndicator_disagreggator : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Disaggregators", name: "Aggregator_aggregatorId", newName: "Aggregator_Id");
            RenameIndex(table: "dbo.Disaggregators", name: "IX_Aggregator_aggregatorId", newName: "IX_Aggregator_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.Disaggregators", name: "IX_Aggregator_Id", newName: "IX_Aggregator_aggregatorId");
            RenameColumn(table: "dbo.Disaggregators", name: "Aggregator_Id", newName: "Aggregator_aggregatorId");
        }
    }
}
