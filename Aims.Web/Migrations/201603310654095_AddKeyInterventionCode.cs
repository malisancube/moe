namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddKeyInterventionCode : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.OfficeProgramIndicators", "keyInterventionCode", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.OfficeProgramIndicators", "keyInterventionCode");
        }
    }
}
