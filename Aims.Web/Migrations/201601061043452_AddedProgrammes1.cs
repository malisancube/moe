namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedProgrammes1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AmrefOffices", "personId", c => c.Guid(nullable: false));
            AddColumn("dbo.OfficeDepartments", "personId", c => c.Guid(nullable: false));
            CreateIndex("dbo.AmrefOffices", "personId");
            CreateIndex("dbo.OfficeDepartments", "personId");
            AddForeignKey("dbo.AmrefOffices", "personId", "dbo.People", "personId");
            AddForeignKey("dbo.OfficeDepartments", "personId", "dbo.People", "personId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.OfficeDepartments", "personId", "dbo.People");
            DropForeignKey("dbo.AmrefOffices", "personId", "dbo.People");
            DropIndex("dbo.OfficeDepartments", new[] { "personId" });
            DropIndex("dbo.AmrefOffices", new[] { "personId" });
            DropColumn("dbo.OfficeDepartments", "personId");
            DropColumn("dbo.AmrefOffices", "personId");
        }
    }
}
