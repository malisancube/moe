namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NotSureAboutThisMigrationEither : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DepartmentIndicatorValues", "indicatorId", "dbo.Indicators");
            CreateIndex("dbo.DepartmentIndicatorValues", "indicatorId");
            AddForeignKey("dbo.DepartmentIndicatorValues", "indicatorId", "dbo.Indicators", "indicatorId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DepartmentIndicatorValues", "indicatorId", "dbo.Indicators");
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "indicatorId" });
        }
    }
}
