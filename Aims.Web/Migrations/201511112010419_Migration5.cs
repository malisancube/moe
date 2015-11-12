namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Migration5 : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.AmrefOfficeTypes", name: "Id", newName: "amrefOfficeTypeId");
        }
        
        public override void Down()
        {
            RenameColumn(table: "dbo.AmrefOfficeTypes", name: "amrefOfficeTypeId", newName: "Id");
        }
    }
}
