namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class correctProgramIntervention : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProgramInterventionAreas", new[] { "OfficeInterventionAreas_officeInterventionAreaId" });
            DropColumn("dbo.ProgramInterventionAreas", "officeInterventionAreaId");
            RenameColumn(table: "dbo.ProgramInterventionAreas", name: "OfficeInterventionAreas_officeInterventionAreaId", newName: "officeInterventionAreaId");
            AlterColumn("dbo.ProgramInterventionAreas", "officeInterventionAreaId", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProgramInterventionAreas", "officeInterventionAreaId", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProgramInterventionAreas", "officeInterventionAreaId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ProgramInterventionAreas", new[] { "officeInterventionAreaId" });
            AlterColumn("dbo.ProgramInterventionAreas", "officeInterventionAreaId", c => c.Guid());
            AlterColumn("dbo.ProgramInterventionAreas", "officeInterventionAreaId", c => c.String());
            RenameColumn(table: "dbo.ProgramInterventionAreas", name: "officeInterventionAreaId", newName: "OfficeInterventionAreas_officeInterventionAreaId");
            AddColumn("dbo.ProgramInterventionAreas", "officeInterventionAreaId", c => c.String());
            CreateIndex("dbo.ProgramInterventionAreas", "OfficeInterventionAreas_officeInterventionAreaId");
        }
    }
}
