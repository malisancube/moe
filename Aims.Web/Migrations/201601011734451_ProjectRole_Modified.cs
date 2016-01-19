namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectRole_Modified : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectRoles", "active", c => c.Boolean(nullable: false));
            AlterColumn("dbo.ProjectRoles", "role", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ProjectRoles", "role", c => c.String());
            DropColumn("dbo.ProjectRoles", "active");
        }
    }
}
