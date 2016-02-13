namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class OfficeIndicatorValueChange1 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "OfficeDepartments_Id" });
            RenameColumn(table: "dbo.DepartmentIndicatorValues", name: "OfficeDepartments_Id", newName: "OfficeDepartmentId");
            AddColumn("dbo.DepartmentIndicatorValues", "ActualValue", c => c.Double());
            AddColumn("dbo.DepartmentIndicatorValues", "indicatorId", c => c.Guid(nullable: false));
            AddColumn("dbo.DepartmentIndicatorValues", "DisaggregatorValue", c => c.String());
            AlterColumn("dbo.DepartmentIndicatorValues", "OfficeDepartmentId", c => c.Guid(nullable: false));
            CreateIndex("dbo.DepartmentIndicatorValues", "OfficeDepartmentId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "OfficeDepartmentId" });
            AlterColumn("dbo.DepartmentIndicatorValues", "OfficeDepartmentId", c => c.Guid());
            DropColumn("dbo.DepartmentIndicatorValues", "DisaggregatorValue");
            DropColumn("dbo.DepartmentIndicatorValues", "indicatorId");
            DropColumn("dbo.DepartmentIndicatorValues", "ActualValue");
            RenameColumn(table: "dbo.DepartmentIndicatorValues", name: "OfficeDepartmentId", newName: "OfficeDepartments_Id");
            CreateIndex("dbo.DepartmentIndicatorValues", "OfficeDepartments_Id");
        }
    }
}
