namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Office : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Countries", "countryCode", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Countries", "countryCode");
        }
    }
}
