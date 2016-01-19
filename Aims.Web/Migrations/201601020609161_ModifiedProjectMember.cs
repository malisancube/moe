namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ModifiedProjectMember : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ProjectMembers", "userRoleId", "dbo.UserRoles");
            DropIndex("dbo.ProjectMembers", new[] { "userRoleId" });
            AddColumn("dbo.ProjectMembers", "projectRoleId", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProjectMembers", "projectRoleId");
            AddForeignKey("dbo.ProjectMembers", "projectRoleId", "dbo.ProjectRoles", "projectRoleId");
            DropColumn("dbo.ProjectMembers", "userRoleId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectMembers", "userRoleId", c => c.Guid(nullable: false));
            DropForeignKey("dbo.ProjectMembers", "projectRoleId", "dbo.ProjectRoles");
            DropIndex("dbo.ProjectMembers", new[] { "projectRoleId" });
            DropColumn("dbo.ProjectMembers", "projectRoleId");
            CreateIndex("dbo.ProjectMembers", "userRoleId");
            AddForeignKey("dbo.ProjectMembers", "userRoleId", "dbo.UserRoles", "userRoleId");
        }
    }
}
