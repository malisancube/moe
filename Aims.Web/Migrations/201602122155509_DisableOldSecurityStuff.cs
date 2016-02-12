namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DisableOldSecurityStuff : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Roles", "GroupRole_groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.UserGroupGroupRoles", "UserGroup_userGroupId", "dbo.UserGroups");
            DropForeignKey("dbo.UserGroupGroupRoles", "GroupRole_groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.ProjectUserGroups", "groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.ProposalUserGroups", "groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.UserRoles", "groupRoleId", "dbo.GroupRoles");
            DropIndex("dbo.Roles", new[] { "GroupRole_groupRoleId" });
            DropIndex("dbo.ProjectUserGroups", new[] { "groupRoleId" });
            DropIndex("dbo.ProposalUserGroups", new[] { "groupRoleId" });
            DropIndex("dbo.UserRoles", new[] { "groupRoleId" });
            DropIndex("dbo.UserGroupGroupRoles", new[] { "UserGroup_userGroupId" });
            DropIndex("dbo.UserGroupGroupRoles", new[] { "GroupRole_groupRoleId" });
            AddColumn("dbo.UserRoles", "RoleId", c => c.Guid(nullable: false));
            AddColumn("dbo.UserRoles", "TargetObjectId", c => c.Guid(nullable: false));
            CreateIndex("dbo.UserRoles", "RoleId");
            DropColumn("dbo.Roles", "createRight");
            DropColumn("dbo.Roles", "editRight");
            DropColumn("dbo.Roles", "deleteRight");
            DropColumn("dbo.Roles", "GroupRole_groupRoleId");
            DropColumn("dbo.UserRoles", "groupRoleId");
            DropTable("dbo.GroupRoles");
            DropTable("dbo.UserGroupGroupRoles");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.UserGroupGroupRoles",
                c => new
                    {
                        UserGroup_userGroupId = c.Guid(nullable: false),
                        GroupRole_groupRoleId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => new { t.UserGroup_userGroupId, t.GroupRole_groupRoleId });
            
            CreateTable(
                "dbo.GroupRoles",
                c => new
                    {
                        groupRoleId = c.Guid(nullable: false),
                        userGroupId = c.Guid(nullable: false),
                        roleId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.groupRoleId);
            
            AddColumn("dbo.UserRoles", "groupRoleId", c => c.Guid(nullable: false));
            AddColumn("dbo.Roles", "GroupRole_groupRoleId", c => c.Guid());
            AddColumn("dbo.Roles", "deleteRight", c => c.Boolean(nullable: false));
            AddColumn("dbo.Roles", "editRight", c => c.Boolean(nullable: false));
            AddColumn("dbo.Roles", "createRight", c => c.Boolean(nullable: false));
            DropForeignKey("dbo.UserRoles", "RoleId", "dbo.Roles");
            DropIndex("dbo.UserRoles", new[] { "RoleId" });
            DropColumn("dbo.UserRoles", "TargetObjectId");
            DropColumn("dbo.UserRoles", "RoleId");
            CreateIndex("dbo.UserGroupGroupRoles", "GroupRole_groupRoleId");
            CreateIndex("dbo.UserGroupGroupRoles", "UserGroup_userGroupId");
            CreateIndex("dbo.UserRoles", "groupRoleId");
            CreateIndex("dbo.ProposalUserGroups", "groupRoleId");
            CreateIndex("dbo.ProjectUserGroups", "groupRoleId");
            CreateIndex("dbo.Roles", "GroupRole_groupRoleId");
            AddForeignKey("dbo.UserRoles", "groupRoleId", "dbo.GroupRoles", "groupRoleId");
            AddForeignKey("dbo.ProposalUserGroups", "groupRoleId", "dbo.GroupRoles", "groupRoleId");
            AddForeignKey("dbo.ProjectUserGroups", "groupRoleId", "dbo.GroupRoles", "groupRoleId");
            AddForeignKey("dbo.UserGroupGroupRoles", "GroupRole_groupRoleId", "dbo.GroupRoles", "groupRoleId", cascadeDelete: true);
            AddForeignKey("dbo.UserGroupGroupRoles", "UserGroup_userGroupId", "dbo.UserGroups", "userGroupId", cascadeDelete: true);
            AddForeignKey("dbo.Roles", "GroupRole_groupRoleId", "dbo.GroupRoles", "groupRoleId");
        }
    }
}
