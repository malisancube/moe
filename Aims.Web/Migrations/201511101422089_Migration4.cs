namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Migration4 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.EvaluationResults",
                c => new
                    {
                        evaluationResultId = c.Guid(nullable: false),
                        projectEvaluationId = c.Guid(nullable: false),
                        resultSummary = c.String(nullable: false),
                        evaluationReport = c.String(),
                    })
                .PrimaryKey(t => t.evaluationResultId)
                .ForeignKey("dbo.ProjectEvaluations", t => t.projectEvaluationId)
                .Index(t => t.projectEvaluationId);
            
            CreateTable(
                "dbo.ProjectEvaluations",
                c => new
                    {
                        projectEvaluationId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        EvaluationTitle = c.String(nullable: false),
                        EvaluationDescription = c.String(nullable: false),
                        evaluationTypeId = c.Guid(nullable: false),
                        evaluationStartDate = c.DateTime(nullable: false),
                        evaluationEndDate = c.DateTime(nullable: false),
                        accomplished = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectEvaluationId)
                .ForeignKey("dbo.EvaluationTypes", t => t.evaluationTypeId)
                .Index(t => t.evaluationTypeId);
            
            CreateTable(
                "dbo.EvaluationTypes",
                c => new
                    {
                        evaluationTypeId = c.Guid(nullable: false),
                        evaluationTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.evaluationTypeId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.EvaluationResults", "projectEvaluationId", "dbo.ProjectEvaluations");
            DropForeignKey("dbo.ProjectEvaluations", "evaluationTypeId", "dbo.EvaluationTypes");
            DropIndex("dbo.ProjectEvaluations", new[] { "evaluationTypeId" });
            DropIndex("dbo.EvaluationResults", new[] { "projectEvaluationId" });
            DropTable("dbo.EvaluationTypes");
            DropTable("dbo.ProjectEvaluations");
            DropTable("dbo.EvaluationResults");
        }
    }
}
