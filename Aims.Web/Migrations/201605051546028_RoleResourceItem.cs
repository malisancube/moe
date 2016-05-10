namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RoleResourceItem : DbMigration
    {
        public override void Up()
        {
            DropTable("dbo.Roles");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        roleId = c.Guid(nullable: false),
                        roleName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.roleId);
            
        }
    }
}
