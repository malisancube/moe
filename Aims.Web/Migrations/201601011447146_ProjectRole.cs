namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectRole : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectRoles",
                c => new
                    {
                        projectRoleId = c.Guid(nullable: false),
                        role = c.String(),
                    })
                .PrimaryKey(t => t.projectRoleId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ProjectRoles");
        }
    }
}
