namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TbpIndicatorSubIndicator : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.TbpIndicatorSubIndicators",
                c => new
                    {
                        tbpIsubIndicatorId = c.Guid(nullable: false),
                        businessPlanId = c.Guid(nullable: false),
                        primaryIndicatorId = c.Guid(nullable: false),
                        subIndicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.tbpIsubIndicatorId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.TbpIndicatorSubIndicators");
        }
    }
}
