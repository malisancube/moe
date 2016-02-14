namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedFinancialYearName : DbMigration
    {
        public override void Up()
        {
            Sql("ALTER TABLE dbo.ProjectIndicatorValues DROP CONSTRAINT [FK_dbo.ProjectIndicatorValues_dbo.Disaggregators_Disaggregators_disaggregatorId]");
            DropIndex("dbo.ProjectIndicatorValues", new[] { "Disaggregators_Id" });
            //RenameColumn(table: "dbo.DisaggregatorSets", name: "Disaggregators_Id", newName: "ProjectIndicatorValue_Id");
            CreateTable(
                "dbo.DisaggregatorSets",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ActualValue = c.String(),
                        disaggregator1_Id = c.Guid(),
                        disaggregator2_Id = c.Guid(),
                        ProjectIndicatorValue_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregator1_Id)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregator2_Id)
                .Index(t => t.disaggregator1_Id)
                .Index(t => t.disaggregator2_Id)
                .Index(t => t.ProjectIndicatorValue_Id);
            
            AddColumn("dbo.ProjectIndicatorValues", "FinancialYearName", c => c.String());
            DropColumn("dbo.ProjectIndicatorValues", "Disaggregators_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectIndicatorValues", "Disaggregators_Id", c => c.Guid());
            DropForeignKey("dbo.DisaggregatorSets", "disaggregator2_Id", "dbo.Disaggregators");
            DropForeignKey("dbo.DisaggregatorSets", "disaggregator1_Id", "dbo.Disaggregators");
            DropIndex("dbo.DisaggregatorSets", new[] { "ProjectIndicatorValue_Id" });
            DropIndex("dbo.DisaggregatorSets", new[] { "disaggregator2_Id" });
            DropIndex("dbo.DisaggregatorSets", new[] { "disaggregator1_Id" });
            DropColumn("dbo.ProjectIndicatorValues", "FinancialYearName");
            DropTable("dbo.DisaggregatorSets");
            //RenameColumn(table: "dbo.DisaggregatorSets", name: "ProjectIndicatorValue_Id", newName: "Disaggregators_Id");
            CreateIndex("dbo.ProjectIndicatorValues", "Disaggregators_Id");
        }
    }
}
