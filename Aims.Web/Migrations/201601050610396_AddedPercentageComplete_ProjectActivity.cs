namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedPercentageComplete_ProjectActivity : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectActivities", "percentageComplete", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectActivities", "percentageComplete");
        }
    }
}
