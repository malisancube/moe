namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class removedoldrole : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UserRoles", "roleId", "dbo.Roles");
            DropIndex("dbo.UserRoles", new[] { "roleId" });
            AddColumn("dbo.UserRoles", "ResourceItem", c => c.Int(nullable: false));
            AlterColumn("dbo.UserRoles", "TargetObjectId", c => c.Guid());
            DropColumn("dbo.UserRoles", "roleId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.UserRoles", "roleId", c => c.Guid(nullable: false));
            AlterColumn("dbo.UserRoles", "TargetObjectId", c => c.Guid(nullable: false));
            DropColumn("dbo.UserRoles", "ResourceItem");
            CreateIndex("dbo.UserRoles", "roleId");
            AddForeignKey("dbo.UserRoles", "roleId", "dbo.Roles", "roleId");
        }
    }
}
