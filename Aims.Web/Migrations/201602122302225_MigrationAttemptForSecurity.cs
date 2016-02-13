namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MigrationAttemptForSecurity : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.UserRoles", new[] { "RoleId" });
            CreateIndex("dbo.UserRoles", "roleId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.UserRoles", new[] { "roleId" });
            CreateIndex("dbo.UserRoles", "RoleId");
        }
    }
}
