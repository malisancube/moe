namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedProgrammes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Programmes",
                c => new
                    {
                        programmeId = c.Guid(nullable: false),
                        programme = c.String(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.programmeId);
            
            AddColumn("dbo.OfficePrograms", "programmeId", c => c.Guid(nullable: false));
            AddColumn("dbo.OfficePrograms", "personId", c => c.Guid(nullable: false));
            CreateIndex("dbo.OfficePrograms", "programmeId");
            CreateIndex("dbo.OfficePrograms", "personId");
            AddForeignKey("dbo.OfficePrograms", "personId", "dbo.People", "personId");
            AddForeignKey("dbo.OfficePrograms", "programmeId", "dbo.Programmes", "programmeId");
            DropColumn("dbo.OfficePrograms", "officeProgramName");
        }
        
        public override void Down()
        {
            AddColumn("dbo.OfficePrograms", "officeProgramName", c => c.String(nullable: false));
            DropForeignKey("dbo.OfficePrograms", "programmeId", "dbo.Programmes");
            DropForeignKey("dbo.OfficePrograms", "personId", "dbo.People");
            DropIndex("dbo.OfficePrograms", new[] { "personId" });
            DropIndex("dbo.OfficePrograms", new[] { "programmeId" });
            DropColumn("dbo.OfficePrograms", "personId");
            DropColumn("dbo.OfficePrograms", "programmeId");
            DropTable("dbo.Programmes");
        }
    }
}
