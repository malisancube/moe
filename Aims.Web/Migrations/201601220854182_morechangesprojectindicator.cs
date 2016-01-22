namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class morechangesprojectindicator : DbMigration
    {
        public override void Up()
        {
            //AddColumn("dbo.ProjectIndicatorValues", "ActualValue", c => c.Double());
            DropColumn("dbo.ProjectIndicatorValues", "value");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectIndicatorValues", "value", c => c.Double());
            //DropColumn("dbo.ProjectIndicatorValues", "ActualValue");
        }
    }
}
