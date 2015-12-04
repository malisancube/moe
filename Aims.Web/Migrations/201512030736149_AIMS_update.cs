namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AIMS_update : DbMigration
    {
        public override void Up()
        {

            CreateTable(
              "dbo.StrategicDirectionObjectives",
              c => new
              {
                  strategicDirectionObjectiveId = c.Guid(nullable: false),
                  businessPlanStrategicDirectionId = c.Guid(nullable: false),
                  strategicDirectionObjective = c.String(),
                  
              })
              .PrimaryKey(t => t.strategicDirectionObjectiveId)
              .ForeignKey("dbo.BusinessPlanStrategicDirections", t => t.businessPlanStrategicDirectionId);
        }
        
        public override void Down()
        {
        }
    }
}
