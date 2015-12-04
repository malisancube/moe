namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTables : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.StrategicDirectionObjectives", "strategicDirectionObjective", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.StrategicDirectionObjectives", "strategicDirectionObjective", c => c.String());
        }
    }
}
