namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FocusAreas1 : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.KeyInterventionAreas", "focusAreaId");
            AddForeignKey("dbo.KeyInterventionAreas", "focusAreaId", "dbo.FocusAreas", "focusAreaId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.KeyInterventionAreas", "focusAreaId", "dbo.FocusAreas");
            DropIndex("dbo.KeyInterventionAreas", new[] { "focusAreaId" });
        }
    }
}
