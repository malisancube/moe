namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedDepartmentIndicatorValue : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DepartmentIndicatorValues",
                c => new
                    {
                        departmentIndicatorValueId = c.Guid(nullable: false),
                        officeDepartmentId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                        indicatorValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.departmentIndicatorValueId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.OfficeDepartments", t => t.officeDepartmentId)
                .Index(t => t.officeDepartmentId)
                .Index(t => t.indicatorId);
            
            AddColumn("dbo.Disaggregators", "DepartmentIndicatorValue_Id", c => c.Guid());
            CreateIndex("dbo.Disaggregators", "DepartmentIndicatorValue_Id");
            AddForeignKey("dbo.Disaggregators", "DepartmentIndicatorValue_Id", "dbo.DepartmentIndicatorValues", "departmentIndicatorValueId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DepartmentIndicatorValues", "officeDepartmentId", "dbo.OfficeDepartments");
            DropForeignKey("dbo.DepartmentIndicatorValues", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.Disaggregators", "DepartmentIndicatorValue_Id", "dbo.DepartmentIndicatorValues");
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "indicatorId" });
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "officeDepartmentId" });
            DropIndex("dbo.Disaggregators", new[] { "DepartmentIndicatorValue_Id" });
            DropColumn("dbo.Disaggregators", "DepartmentIndicatorValue_Id");
            DropTable("dbo.DepartmentIndicatorValues");
        }
    }
}
