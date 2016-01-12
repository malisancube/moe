namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class departmentThemeIndicators4 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AnnualTargets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.ProjectAnnualBudgets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.MonthlyTargets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.Proposals", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.QuarterlyTargets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.SemiAnnualTargets", "fincancialYearId", "dbo.FinancialYears");
            DropIndex("dbo.AnnualTargets", new[] { "fincancialYearId" });
            DropIndex("dbo.ProjectAnnualBudgets", new[] { "fincancialYearId" });
            DropIndex("dbo.MonthlyActuals", new[] { "FinancialYears_fincancialYearId" });
            DropIndex("dbo.MonthlyTargets", new[] { "fincancialYearId" });
            DropIndex("dbo.Proposals", new[] { "fincancialYearId" });
            DropIndex("dbo.QuarterlyTargets", new[] { "fincancialYearId" });
            DropIndex("dbo.SemiAnnualTargets", new[] { "fincancialYearId" });
            DropColumn("dbo.MonthlyActuals", "financialYearId");
            RenameColumn(table: "dbo.MonthlyActuals", name: "FinancialYears_fincancialYearId", newName: "financialYearId");
            AddColumn("dbo.AnnualTargets", "FinancialYears_Id", c => c.Guid());
            AddColumn("dbo.ProjectAnnualBudgets", "FinancialYears_Id", c => c.Guid());
            AddColumn("dbo.MonthlyTargets", "FinancialYears_Id", c => c.Guid());
            AddColumn("dbo.Proposals", "FinancialYears_Id", c => c.Guid());
            AddColumn("dbo.QuarterlyTargets", "FinancialYears_Id", c => c.Guid());
            AddColumn("dbo.SemiAnnualTargets", "FinancialYears_Id", c => c.Guid());
            AlterColumn("dbo.MonthlyActuals", "financialYearId", c => c.Guid(nullable: false));
            CreateIndex("dbo.AnnualTargets", "FinancialYears_Id");
            CreateIndex("dbo.ProjectAnnualBudgets", "FinancialYears_Id");
            CreateIndex("dbo.MonthlyActuals", "financialYearId");
            CreateIndex("dbo.MonthlyTargets", "FinancialYears_Id");
            CreateIndex("dbo.Proposals", "FinancialYears_Id");
            CreateIndex("dbo.QuarterlyTargets", "FinancialYears_Id");
            CreateIndex("dbo.SemiAnnualTargets", "FinancialYears_Id");
            AddForeignKey("dbo.AnnualTargets", "FinancialYears_Id", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.ProjectAnnualBudgets", "FinancialYears_Id", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.MonthlyTargets", "FinancialYears_Id", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.Proposals", "FinancialYears_Id", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.QuarterlyTargets", "FinancialYears_Id", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.SemiAnnualTargets", "FinancialYears_Id", "dbo.FinancialYears", "fincancialYearId");
        }

        public override void Down()
        {
            DropForeignKey("dbo.SemiAnnualTargets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.QuarterlyTargets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.Proposals", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.MonthlyTargets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.ProjectAnnualBudgets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.AnnualTargets", "FinancialYears_Id", "dbo.FinancialYears");
            DropIndex("dbo.SemiAnnualTargets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.QuarterlyTargets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.Proposals", new[] { "FinancialYears_Id" });
            DropIndex("dbo.MonthlyTargets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.MonthlyActuals", new[] { "financialYearId" });
            DropIndex("dbo.ProjectAnnualBudgets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.AnnualTargets", new[] { "FinancialYears_Id" });
            AlterColumn("dbo.MonthlyActuals", "financialYearId", c => c.Guid());
            DropColumn("dbo.SemiAnnualTargets", "FinancialYears_Id");
            DropColumn("dbo.QuarterlyTargets", "FinancialYears_Id");
            DropColumn("dbo.Proposals", "FinancialYears_Id");
            DropColumn("dbo.MonthlyTargets", "FinancialYears_Id");
            DropColumn("dbo.ProjectAnnualBudgets", "FinancialYears_Id");
            DropColumn("dbo.AnnualTargets", "FinancialYears_Id");
            RenameColumn(table: "dbo.MonthlyActuals", name: "financialYearId", newName: "FinancialYears_fincancialYearId");
            AddColumn("dbo.MonthlyActuals", "financialYearId", c => c.Guid(nullable: false));
            CreateIndex("dbo.SemiAnnualTargets", "fincancialYearId");
            CreateIndex("dbo.QuarterlyTargets", "fincancialYearId");
            CreateIndex("dbo.Proposals", "fincancialYearId");
            CreateIndex("dbo.MonthlyTargets", "fincancialYearId");
            CreateIndex("dbo.MonthlyActuals", "FinancialYears_fincancialYearId");
            CreateIndex("dbo.ProjectAnnualBudgets", "fincancialYearId");
            CreateIndex("dbo.AnnualTargets", "fincancialYearId");
            AddForeignKey("dbo.SemiAnnualTargets", "fincancialYearId", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.QuarterlyTargets", "fincancialYearId", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.Proposals", "fincancialYearId", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.MonthlyTargets", "fincancialYearId", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.ProjectAnnualBudgets", "fincancialYearId", "dbo.FinancialYears", "fincancialYearId");
            AddForeignKey("dbo.AnnualTargets", "fincancialYearId", "dbo.FinancialYears", "fincancialYearId");
        }
    }
}
