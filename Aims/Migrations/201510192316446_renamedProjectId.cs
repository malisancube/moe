namespace Aims.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class renamedProjectId : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.FocusAreas", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.ProjectIndicatorReportTemplates", "projectId", "dbo.Projects");
            DropForeignKey("dbo.IndicatorTargets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.IndicatorValues", "projectId", "dbo.Projects");
            DropForeignKey("dbo.MonthlyActuals", "projectId", "dbo.Projects");
            DropForeignKey("dbo.MonthlyTargets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAchievements", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAnnualBudgets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAttributes", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectChallenges", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectCountries", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDocuments", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDonors", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectHeathSystemBlocks", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectImplementingOffices", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectIndicators", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectInnovations", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectLessons", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectLocations", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectObjectives", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectOutcomes", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectOutputs", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectPartners", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectResearchQuestions", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectStrategicDirections", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectSupportOffices", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectUserGroups", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Workplans", "projectId", "dbo.Projects");
            DropIndex("dbo.FocusAreas", new[] { "strategicDirectionId" });
            DropPrimaryKey("dbo.Projects");
            CreateTable(
                "dbo.StrategicDirectionObjectives",
                c => new
                    {
                        strategicDirectionObjectiveId = c.Guid(nullable: false),
                        businessPlanStrategicDirectionId = c.Guid(nullable: false),
                        strategicDirectionObjective = c.String(),
                    })
                .PrimaryKey(t => t.strategicDirectionObjectiveId)
                .ForeignKey("dbo.BusinessPlanStrategicDirections", t => t.businessPlanStrategicDirectionId, cascadeDelete: true)
                .Index(t => t.businessPlanStrategicDirectionId);
            
            AddColumn("dbo.Projects", "Id", c => c.Guid(nullable: false));
            AddColumn("dbo.FocusAreas", "StrategicDirectionObjectiveId", c => c.Guid(nullable: false));
            AddPrimaryKey("dbo.Projects", "Id");
            CreateIndex("dbo.FocusAreas", "StrategicDirectionObjectiveId");
            AddForeignKey("dbo.FocusAreas", "StrategicDirectionObjectiveId", "dbo.StrategicDirectionObjectives", "strategicDirectionObjectiveId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectIndicatorReportTemplates", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.IndicatorTargets", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.IndicatorValues", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.MonthlyActuals", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.MonthlyTargets", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectAchievements", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectAnnualBudgets", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectAttributes", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectChallenges", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectCountries", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectDocuments", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectDonors", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectHeathSystemBlocks", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectImplementingOffices", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectIndicators", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectInnovations", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectLessons", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectLocations", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectObjectives", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectOutcomes", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectOutputs", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectPartners", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectResearchQuestions", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectStrategicDirections", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectSupportOffices", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ProjectUserGroups", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Workplans", "projectId", "dbo.Projects", "Id", cascadeDelete: true);
            DropColumn("dbo.Projects", "projectId");
            DropColumn("dbo.FocusAreas", "strategicDirectionId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.FocusAreas", "strategicDirectionId", c => c.Guid(nullable: false));
            AddColumn("dbo.Projects", "projectId", c => c.Guid(nullable: false));
            DropForeignKey("dbo.Workplans", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectUserGroups", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectSupportOffices", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectStrategicDirections", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectResearchQuestions", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectPartners", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectOutputs", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectOutcomes", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectObjectives", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectLocations", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectLessons", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectInnovations", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectIndicators", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectImplementingOffices", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectHeathSystemBlocks", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDonors", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDocuments", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectCountries", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectChallenges", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAttributes", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAnnualBudgets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAchievements", "projectId", "dbo.Projects");
            DropForeignKey("dbo.MonthlyTargets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.MonthlyActuals", "projectId", "dbo.Projects");
            DropForeignKey("dbo.IndicatorValues", "projectId", "dbo.Projects");
            DropForeignKey("dbo.IndicatorTargets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectIndicatorReportTemplates", "projectId", "dbo.Projects");
            DropForeignKey("dbo.FocusAreas", "StrategicDirectionObjectiveId", "dbo.StrategicDirectionObjectives");
            DropForeignKey("dbo.StrategicDirectionObjectives", "businessPlanStrategicDirectionId", "dbo.BusinessPlanStrategicDirections");
            DropIndex("dbo.StrategicDirectionObjectives", new[] { "businessPlanStrategicDirectionId" });
            DropIndex("dbo.FocusAreas", new[] { "StrategicDirectionObjectiveId" });
            DropPrimaryKey("dbo.Projects");
            DropColumn("dbo.FocusAreas", "StrategicDirectionObjectiveId");
            DropColumn("dbo.Projects", "Id");
            DropTable("dbo.StrategicDirectionObjectives");
            AddPrimaryKey("dbo.Projects", "projectId");
            CreateIndex("dbo.FocusAreas", "strategicDirectionId");
            AddForeignKey("dbo.Workplans", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectUserGroups", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectSupportOffices", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectStrategicDirections", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectResearchQuestions", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectPartners", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectOutputs", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectOutcomes", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectObjectives", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectLocations", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectLessons", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectInnovations", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectIndicators", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectImplementingOffices", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectHeathSystemBlocks", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectDonors", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectDocuments", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectCountries", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectChallenges", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectAttributes", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectAnnualBudgets", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectAchievements", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.MonthlyTargets", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.MonthlyActuals", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.IndicatorValues", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.IndicatorTargets", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ProjectIndicatorReportTemplates", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.FocusAreas", "strategicDirectionId", "dbo.StrategicDirections", "strategicDirectionId", cascadeDelete: true);
        }
    }
}
