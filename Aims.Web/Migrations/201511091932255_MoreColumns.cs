namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MoreColumns : DbMigration
    {
        public override void Up()
        {
            //DropColumn("dbo.AmrefOffices", "countryCode");
        }
        
        public override void Down()
        {
            //AddColumn("dbo.AmrefOffices", "countryCode", c => c.Guid(nullable: false));
        }
    }
}
