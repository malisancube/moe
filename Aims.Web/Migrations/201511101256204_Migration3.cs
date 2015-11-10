namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Migration3 : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.AmrefOffices", name: "Id", newName: "amrefOfficeId");
        }
        
        public override void Down()
        {
            RenameColumn(table: "dbo.AmrefOffices", name: "amrefOfficeId", newName: "Id");
        }
    }
}
