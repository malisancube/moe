namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FocusAreas : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.FocusAreas", "focusAreaCode", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.FocusAreas", "focusAreaCode");
        }
    }
}
