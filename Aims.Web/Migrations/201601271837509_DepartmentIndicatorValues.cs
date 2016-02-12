namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DepartmentIndicatorValues : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "officeDepartmentId" });
            RenameColumn(table: "dbo.DepartmentIndicatorValues", name: "indicatorId", newName: "departmentThemeIndicatorId");
            RenameColumn(table: "dbo.DepartmentIndicatorValues", name: "officeDepartmentId", newName: "OfficeDepartments_Id");
            RenameIndex(table: "dbo.DepartmentIndicatorValues", name: "IX_indicatorId", newName: "IX_departmentThemeIndicatorId");
            AddColumn("dbo.DepartmentIndicatorValues", "financialYearId", c => c.Guid(nullable: false));
            AddColumn("dbo.DepartmentIndicatorValues", "month", c => c.String(nullable: false));
            AddColumn("dbo.DepartmentIndicatorValues", "approved", c => c.Boolean(nullable: false));
            AddColumn("dbo.DepartmentIndicatorValues", "datePosted", c => c.DateTime(nullable: false));
            AlterColumn("dbo.DepartmentIndicatorValues", "OfficeDepartments_Id", c => c.Guid());
            CreateIndex("dbo.DepartmentIndicatorValues", "financialYearId");
            CreateIndex("dbo.DepartmentIndicatorValues", "OfficeDepartments_Id");
            AddForeignKey("dbo.DepartmentIndicatorValues", "financialYearId", "dbo.FinancialYears", "fincancialYearId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DepartmentIndicatorValues", "financialYearId", "dbo.FinancialYears");
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "OfficeDepartments_Id" });
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "financialYearId" });
            AlterColumn("dbo.DepartmentIndicatorValues", "OfficeDepartments_Id", c => c.Guid(nullable: false));
            DropColumn("dbo.DepartmentIndicatorValues", "datePosted");
            DropColumn("dbo.DepartmentIndicatorValues", "approved");
            DropColumn("dbo.DepartmentIndicatorValues", "month");
            DropColumn("dbo.DepartmentIndicatorValues", "financialYearId");
            RenameIndex(table: "dbo.DepartmentIndicatorValues", name: "IX_departmentThemeIndicatorId", newName: "IX_indicatorId");
            RenameColumn(table: "dbo.DepartmentIndicatorValues", name: "OfficeDepartments_Id", newName: "officeDepartmentId");
            RenameColumn(table: "dbo.DepartmentIndicatorValues", name: "departmentThemeIndicatorId", newName: "indicatorId");
            CreateIndex("dbo.DepartmentIndicatorValues", "officeDepartmentId");
        }
    }
}
