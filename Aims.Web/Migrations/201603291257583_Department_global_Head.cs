namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Department_global_Head : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Departments", "personId", c => c.Guid(nullable: true));
            CreateIndex("dbo.Departments", "personId");
            AddForeignKey("dbo.Departments", "personId", "dbo.People", "personId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Departments", "personId", "dbo.People");
            DropIndex("dbo.Departments", new[] { "personId" });
            DropColumn("dbo.Departments", "personId");
        }
    }
}
