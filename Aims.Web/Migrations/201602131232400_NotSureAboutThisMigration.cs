namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NotSureAboutThisMigration : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DepartmentIndicatorValues", "indicatorValue", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DepartmentIndicatorValues", "indicatorValue", c => c.String(nullable: false));
        }
    }
}
