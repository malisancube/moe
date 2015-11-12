namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Migration41 : DbMigration
    {
        public override void Up()
        {
            Sql("ALTER TABLE dbo.AmrefOffices ADD CONSTRAINT PK_amrefOfficeId PRIMARY KEY CLUSTERED (amrefOfficeId)");
            CreateTable(
                "dbo.OfficePrograms",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                        officeProgramName = c.String(nullable: false),
                        status = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AmrefOffices", t => t.Id)
                .Index(t => t.amrefOfficeId);
        }
        
        public override void Down()
        {
            Sql("ALTER TABLE dbo.AmrefOffices DROP CONSTRAINT PK_amrefOfficeId");

            DropForeignKey("dbo.OfficePrograms", "amrefOfficeId", "dbo.AmrefOffices");
            DropIndex("dbo.OfficePrograms", new[] { "amrefOfficeId" });
            DropTable("dbo.OfficePrograms");
        }
    }
}
