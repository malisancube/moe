namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Disaggregators : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DepartmentIndicatorValues", "indicatorId", "dbo.Indicators");
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "OfficeDepartments_Id" });
            RenameColumn(table: "dbo.DepartmentIndicatorValues", name: "OfficeDepartments_Id", newName: "OfficeDepartmentId");
            AddColumn("dbo.Disaggregators", "ActualValue", c => c.String());
            AddColumn("dbo.DepartmentIndicatorValues", "ActualValue", c => c.String());
            AddColumn("dbo.DepartmentIndicatorValues", "indicatorId", c => c.Guid(nullable: false));
            AddColumn("dbo.DepartmentIndicatorValues", "DisaggregatorValue", c => c.String());
            AlterColumn("dbo.DepartmentIndicatorValues", "indicatorValue", c => c.String());
            AlterColumn("dbo.DepartmentIndicatorValues", "OfficeDepartmentId", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProjectIndicatorValues", "ActualValue", c => c.String());
            CreateIndex("dbo.DepartmentIndicatorValues", "indicatorId");
            CreateIndex("dbo.DepartmentIndicatorValues", "OfficeDepartmentId");
            AddForeignKey("dbo.DepartmentIndicatorValues", "indicatorId", "dbo.Indicators", "indicatorId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DepartmentIndicatorValues", "indicatorId", "dbo.Indicators");
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "OfficeDepartmentId" });
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "indicatorId" });
            AlterColumn("dbo.ProjectIndicatorValues", "ActualValue", c => c.Double());
            AlterColumn("dbo.DepartmentIndicatorValues", "OfficeDepartmentId", c => c.Guid());
            AlterColumn("dbo.DepartmentIndicatorValues", "indicatorValue", c => c.String(nullable: false));
            DropColumn("dbo.DepartmentIndicatorValues", "DisaggregatorValue");
            DropColumn("dbo.DepartmentIndicatorValues", "indicatorId");
            DropColumn("dbo.DepartmentIndicatorValues", "ActualValue");
            DropColumn("dbo.Disaggregators", "ActualValue");
            RenameColumn(table: "dbo.DepartmentIndicatorValues", name: "OfficeDepartmentId", newName: "OfficeDepartments_Id");
            CreateIndex("dbo.DepartmentIndicatorValues", "OfficeDepartments_Id");
        }
    }
}
