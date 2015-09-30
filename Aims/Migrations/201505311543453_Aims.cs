namespace Aims.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Aims : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AccountCategoryCodes", "accountCategoryId", "dbo.AccountCategories");
            DropForeignKey("dbo.AccountCategoryCodes", "accountCategoryCodeTypeId", "dbo.AccountCategoryCodeTypes");
            DropForeignKey("dbo.ActivityDescriptionCodes", "activityDescriptionCodeTypeId", "dbo.ActivityDescriptionCodeTypes");
            DropForeignKey("dbo.ActivityDescriptionCodes", "activityDescriptionId", "dbo.ActivityDescriptions");
            DropForeignKey("dbo.Workplans", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Workplans", "businessPlanObjectiveId", "dbo.BusinessPlanObjectives");
            DropForeignKey("dbo.Workplans", "accountDescriptionId", "dbo.AccountDescriptions");
            DropForeignKey("dbo.Workplans", "activityDescriptionId", "dbo.ActivityDescriptions");
            DropForeignKey("dbo.AccountDescriptions", "accountCategoryId", "dbo.AccountCategories");
            DropForeignKey("dbo.WorkplanNumbers", "workplanId", "dbo.Workplans");
            DropIndex("dbo.AccountCategoryCodes", new[] { "accountCategoryId" });
            DropIndex("dbo.AccountCategoryCodes", new[] { "accountCategoryCodeTypeId" });
            DropIndex("dbo.ActivityDescriptionCodes", new[] { "activityDescriptionCodeTypeId" });
            DropIndex("dbo.ActivityDescriptionCodes", new[] { "activityDescriptionId" });
            DropIndex("dbo.Workplans", new[] { "projectId" });
            DropIndex("dbo.Workplans", new[] { "businessPlanObjectiveId" });
            DropIndex("dbo.Workplans", new[] { "accountDescriptionId" });
            DropIndex("dbo.Workplans", new[] { "activityDescriptionId" });
            DropIndex("dbo.AccountDescriptions", new[] { "accountCategoryId" });
            DropIndex("dbo.WorkplanNumbers", new[] { "workplanId" });
            DropTable("dbo.AccountCategories");
            DropTable("dbo.AccountCategoryCodes");
            DropTable("dbo.AccountCategoryCodeTypes");
            DropTable("dbo.ActivityDescriptions");
            DropTable("dbo.ActivityDescriptionCodes");
            DropTable("dbo.ActivityDescriptionCodeTypes");
            DropTable("dbo.Workplans");
            DropTable("dbo.AccountDescriptions");
            DropTable("dbo.WorkplanNumbers");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.WorkplanNumbers",
                c => new
                    {
                        workplanNmbersId = c.Guid(nullable: false),
                        workplanId = c.Guid(nullable: false),
                        octNum = c.Int(nullable: false),
                        novNum = c.Int(nullable: false),
                        decNum = c.Int(nullable: false),
                        janNum = c.Int(nullable: false),
                        febNum = c.Int(nullable: false),
                        marNum = c.Int(nullable: false),
                        aprNum = c.Int(nullable: false),
                        mayNum = c.Int(nullable: false),
                        junNum = c.Int(nullable: false),
                        julNum = c.Int(nullable: false),
                        augNum = c.Int(nullable: false),
                        sepNum = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.workplanNmbersId);
            
            CreateTable(
                "dbo.AccountDescriptions",
                c => new
                    {
                        accountDescriptionId = c.Guid(nullable: false),
                        accountCategoryId = c.Guid(nullable: false),
                        accountDescritionName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountDescriptionId);
            
            CreateTable(
                "dbo.Workplans",
                c => new
                    {
                        workplanId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        businessPlanObjectiveId = c.Guid(nullable: false),
                        activityDescriptionId = c.Guid(nullable: false),
                        activityOutput = c.String(nullable: false),
                        persons = c.String(nullable: false),
                        accountDescriptionId = c.Guid(nullable: false),
                        unitCost = c.Single(nullable: false),
                        riskAssumptions = c.String(nullable: false),
                        octNum = c.Int(nullable: false),
                        novNum = c.Int(nullable: false),
                        decNum = c.Int(nullable: false),
                        janNum = c.Int(nullable: false),
                        febNum = c.Int(nullable: false),
                        marNum = c.Int(nullable: false),
                        aprNum = c.Int(nullable: false),
                        mayNum = c.Int(nullable: false),
                        junNum = c.Int(nullable: false),
                        julNum = c.Int(nullable: false),
                        augNum = c.Int(nullable: false),
                        sepNum = c.Int(nullable: false),
                        OctUnit = c.Int(nullable: false),
                        novUnit = c.Int(nullable: false),
                        decUnit = c.Int(nullable: false),
                        janUnit = c.Int(nullable: false),
                        febUnit = c.Int(nullable: false),
                        marUnit = c.Int(nullable: false),
                        aprUnit = c.Int(nullable: false),
                        mayUnit = c.Int(nullable: false),
                        junUnit = c.Int(nullable: false),
                        julUnit = c.Int(nullable: false),
                        augUnit = c.Int(nullable: false),
                        sepUnit = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.workplanId);
            
            CreateTable(
                "dbo.ActivityDescriptionCodeTypes",
                c => new
                    {
                        activityDescriptionCodeTypeId = c.Guid(nullable: false),
                        activityDescriptionCodeTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.activityDescriptionCodeTypeId);
            
            CreateTable(
                "dbo.ActivityDescriptionCodes",
                c => new
                    {
                        activityDescriptionCodeId = c.Guid(nullable: false),
                        activityDescriptionCodeTypeId = c.Guid(nullable: false),
                        activityDescriptionId = c.Guid(nullable: false),
                        codeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.activityDescriptionCodeId);
            
            CreateTable(
                "dbo.ActivityDescriptions",
                c => new
                    {
                        activityDescriptionId = c.Guid(nullable: false),
                        activityDescriptionName = c.String(nullable: false),
                        actvityCosted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.activityDescriptionId);
            
            CreateTable(
                "dbo.AccountCategoryCodeTypes",
                c => new
                    {
                        accountCategoryCodeTypeId = c.Guid(nullable: false),
                        accountCategoryCodeTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountCategoryCodeTypeId);
            
            CreateTable(
                "dbo.AccountCategoryCodes",
                c => new
                    {
                        accountCategoryCodeId = c.Guid(nullable: false),
                        accountCategoryCodeTypeId = c.Guid(nullable: false),
                        accountCategoryId = c.Guid(nullable: false),
                        codeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountCategoryCodeId);
            
            CreateTable(
                "dbo.AccountCategories",
                c => new
                    {
                        accountCategoryId = c.Guid(nullable: false),
                        categoryName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountCategoryId);
            
            CreateIndex("dbo.WorkplanNumbers", "workplanId");
            CreateIndex("dbo.AccountDescriptions", "accountCategoryId");
            CreateIndex("dbo.Workplans", "activityDescriptionId");
            CreateIndex("dbo.Workplans", "accountDescriptionId");
            CreateIndex("dbo.Workplans", "businessPlanObjectiveId");
            CreateIndex("dbo.Workplans", "projectId");
            CreateIndex("dbo.ActivityDescriptionCodes", "activityDescriptionId");
            CreateIndex("dbo.ActivityDescriptionCodes", "activityDescriptionCodeTypeId");
            CreateIndex("dbo.AccountCategoryCodes", "accountCategoryCodeTypeId");
            CreateIndex("dbo.AccountCategoryCodes", "accountCategoryId");
            AddForeignKey("dbo.WorkplanNumbers", "workplanId", "dbo.Workplans", "workplanId", cascadeDelete: true);
            AddForeignKey("dbo.AccountDescriptions", "accountCategoryId", "dbo.AccountCategories", "accountCategoryId", cascadeDelete: true);
            AddForeignKey("dbo.Workplans", "activityDescriptionId", "dbo.ActivityDescriptions", "activityDescriptionId", cascadeDelete: true);
            AddForeignKey("dbo.Workplans", "accountDescriptionId", "dbo.AccountDescriptions", "accountDescriptionId", cascadeDelete: true);
            AddForeignKey("dbo.Workplans", "businessPlanObjectiveId", "dbo.BusinessPlanObjectives", "businessPlanObjectiveId", cascadeDelete: true);
            AddForeignKey("dbo.Workplans", "projectId", "dbo.Projects", "projectId", cascadeDelete: true);
            AddForeignKey("dbo.ActivityDescriptionCodes", "activityDescriptionId", "dbo.ActivityDescriptions", "activityDescriptionId", cascadeDelete: true);
            AddForeignKey("dbo.ActivityDescriptionCodes", "activityDescriptionCodeTypeId", "dbo.ActivityDescriptionCodeTypes", "activityDescriptionCodeTypeId", cascadeDelete: true);
            AddForeignKey("dbo.AccountCategoryCodes", "accountCategoryCodeTypeId", "dbo.AccountCategoryCodeTypes", "accountCategoryCodeTypeId", cascadeDelete: true);
            AddForeignKey("dbo.AccountCategoryCodes", "accountCategoryId", "dbo.AccountCategories", "accountCategoryId", cascadeDelete: true);
        }
    }
}
