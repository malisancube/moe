namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedNewRequestedEntities : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.CountryAdmins", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProjectImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProjectSupportOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalSubmittingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalSupportOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.AmrefOffices", "amrefOfficeTypeId", "dbo.AmrefOfficeTypes");
            RenameColumn(table: "dbo.Projects", name: "Id", newName: "projectId");
            DropPrimaryKey("dbo.AmrefOffices");
            DropPrimaryKey("dbo.AmrefOfficeTypes");
            CreateTable(
                "dbo.ProjectActivities",
                c => new
                    {
                        projectActivityId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        activity = c.String(nullable: false),
                        expectedCompletionDate = c.DateTime(nullable: false),
                        actualCompletionDate = c.DateTime(nullable: false),
                        comments = c.String(),
                        done = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectActivityId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectMembers",
                c => new
                    {
                        projectMemberId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        userRoleId = c.Guid(nullable: false),
                        photo = c.String(),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectMemberId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .ForeignKey("dbo.UserRoles", t => t.userRoleId)
                .Index(t => t.projectId)
                .Index(t => t.personId)
                .Index(t => t.userRoleId);
            
            CreateTable(
                "dbo.ProjectMilestones",
                c => new
                    {
                        projectMilestoneId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        milestoneName = c.String(nullable: false),
                        milestoneDescription = c.String(nullable: false),
                        projectMemberId = c.Guid(nullable: false),
                        expectedCompletionDate = c.DateTime(nullable: false),
                        projectPartnerId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectMilestoneId)
                .ForeignKey("dbo.ProjectMembers", t => t.projectMemberId)
                .ForeignKey("dbo.ProjectPartners", t => t.projectPartnerId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.projectMemberId)
                .Index(t => t.projectPartnerId);
            
            CreateTable(
                "dbo.ProjectSubRecepients",
                c => new
                    {
                        projectSubRecepientId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        subRecepientName = c.String(nullable: false),
                        budgetAllocation = c.Int(nullable: false),
                        status = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectSubRecepientId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.Departments",
                c => new
                    {
                        departmentId = c.Guid(nullable: false),
                        DepartmentName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.departmentId);
            
            CreateTable(
                "dbo.DepartmentThemeIndicators",
                c => new
                    {
                        departmentThemeIndicatorId = c.Guid(nullable: false),
                        officeDepartmentId = c.Guid(nullable: false),
                        themeId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.departmentThemeIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.OfficeDepartments", t => t.officeDepartmentId)
                .ForeignKey("dbo.Themes", t => t.themeId)
                .Index(t => t.officeDepartmentId)
                .Index(t => t.themeId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.OfficeDepartments",
                c => new
                    {
                        officeDepartmentId = c.Guid(nullable: false),
                        departmentId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.officeDepartmentId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.Departments", t => t.departmentId)
                .Index(t => t.departmentId)
                .Index(t => t.amrefOfficeId);
            
            CreateTable(
                "dbo.Themes",
                c => new
                    {
                        themeId = c.Guid(nullable: false),
                        themeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.themeId);
            
            CreateTable(
                "dbo.ThematicReports",
                c => new
                    {
                        thematicReportId = c.Guid(nullable: false),
                        officeDepartmentId = c.Guid(nullable: false),
                        indicatorDisaggregatorId = c.Guid(nullable: false),
                        disaggregatorValue = c.String(nullable: false),
                        dateReported = c.DateTime(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.thematicReportId)
                .ForeignKey("dbo.IndicatorDisaggregators", t => t.indicatorDisaggregatorId)
                .ForeignKey("dbo.OfficeDepartments", t => t.officeDepartmentId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.officeDepartmentId)
                .Index(t => t.indicatorDisaggregatorId)
                .Index(t => t.personId);
            
            AddColumn("dbo.AmrefOffices", "Id", c => c.Guid(nullable: false));
            AddColumn("dbo.AmrefOffices", "countryCode", c => c.Guid(nullable: false));
            AddColumn("dbo.AmrefOfficeTypes", "Id", c => c.Guid(nullable: false));
            AddPrimaryKey("dbo.AmrefOffices", "Id");
            AddPrimaryKey("dbo.AmrefOfficeTypes", "Id");
            AddForeignKey("dbo.ProjectImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices", "Id");
            AddForeignKey("dbo.ProjectSupportOffices", "amrefOfficeId", "dbo.AmrefOffices", "Id");
            AddForeignKey("dbo.CountryAdmins", "amrefOfficeId", "dbo.AmrefOffices", "Id");
            AddForeignKey("dbo.ProposalImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices", "Id");
            AddForeignKey("dbo.ProposalSubmittingOffices", "amrefOfficeId", "dbo.AmrefOffices", "Id");
            AddForeignKey("dbo.ProposalSupportOffices", "amrefOfficeId", "dbo.AmrefOffices", "Id");
            AddForeignKey("dbo.AmrefOffices", "amrefOfficeTypeId", "dbo.AmrefOfficeTypes", "Id");
            DropColumn("dbo.AmrefOffices", "amrefOfficeId");
            DropColumn("dbo.AmrefOfficeTypes", "amrefOfficeTypeId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AmrefOfficeTypes", "amrefOfficeTypeId", c => c.Guid(nullable: false));
            AddColumn("dbo.AmrefOffices", "amrefOfficeId", c => c.Guid(nullable: false));
            DropForeignKey("dbo.AmrefOffices", "amrefOfficeTypeId", "dbo.AmrefOfficeTypes");
            DropForeignKey("dbo.ProposalSupportOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalSubmittingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.CountryAdmins", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProjectSupportOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProjectImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ThematicReports", "personId", "dbo.People");
            DropForeignKey("dbo.ThematicReports", "officeDepartmentId", "dbo.OfficeDepartments");
            DropForeignKey("dbo.ThematicReports", "indicatorDisaggregatorId", "dbo.IndicatorDisaggregators");
            DropForeignKey("dbo.DepartmentThemeIndicators", "themeId", "dbo.Themes");
            DropForeignKey("dbo.DepartmentThemeIndicators", "officeDepartmentId", "dbo.OfficeDepartments");
            DropForeignKey("dbo.OfficeDepartments", "departmentId", "dbo.Departments");
            DropForeignKey("dbo.OfficeDepartments", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.DepartmentThemeIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.ProjectSubRecepients", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectMilestones", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectMilestones", "projectPartnerId", "dbo.ProjectPartners");
            DropForeignKey("dbo.ProjectMilestones", "projectMemberId", "dbo.ProjectMembers");
            DropForeignKey("dbo.ProjectMembers", "userRoleId", "dbo.UserRoles");
            DropForeignKey("dbo.ProjectMembers", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectMembers", "personId", "dbo.People");
            DropForeignKey("dbo.ProjectActivities", "projectId", "dbo.Projects");
            DropIndex("dbo.ThematicReports", new[] { "personId" });
            DropIndex("dbo.ThematicReports", new[] { "indicatorDisaggregatorId" });
            DropIndex("dbo.ThematicReports", new[] { "officeDepartmentId" });
            DropIndex("dbo.OfficeDepartments", new[] { "amrefOfficeId" });
            DropIndex("dbo.OfficeDepartments", new[] { "departmentId" });
            DropIndex("dbo.DepartmentThemeIndicators", new[] { "indicatorId" });
            DropIndex("dbo.DepartmentThemeIndicators", new[] { "themeId" });
            DropIndex("dbo.DepartmentThemeIndicators", new[] { "officeDepartmentId" });
            DropIndex("dbo.ProjectSubRecepients", new[] { "projectId" });
            DropIndex("dbo.ProjectMilestones", new[] { "projectPartnerId" });
            DropIndex("dbo.ProjectMilestones", new[] { "projectMemberId" });
            DropIndex("dbo.ProjectMilestones", new[] { "projectId" });
            DropIndex("dbo.ProjectMembers", new[] { "userRoleId" });
            DropIndex("dbo.ProjectMembers", new[] { "personId" });
            DropIndex("dbo.ProjectMembers", new[] { "projectId" });
            DropIndex("dbo.ProjectActivities", new[] { "projectId" });
            DropPrimaryKey("dbo.AmrefOfficeTypes");
            DropPrimaryKey("dbo.AmrefOffices");
            DropColumn("dbo.AmrefOfficeTypes", "Id");
            DropColumn("dbo.AmrefOffices", "countryCode");
            DropColumn("dbo.AmrefOffices", "Id");
            DropTable("dbo.ThematicReports");
            DropTable("dbo.Themes");
            DropTable("dbo.OfficeDepartments");
            DropTable("dbo.DepartmentThemeIndicators");
            DropTable("dbo.Departments");
            DropTable("dbo.ProjectSubRecepients");
            DropTable("dbo.ProjectMilestones");
            DropTable("dbo.ProjectMembers");
            DropTable("dbo.ProjectActivities");
            AddPrimaryKey("dbo.AmrefOfficeTypes", "amrefOfficeTypeId");
            AddPrimaryKey("dbo.AmrefOffices", "amrefOfficeId");
            RenameColumn(table: "dbo.Projects", name: "projectId", newName: "Id");
            AddForeignKey("dbo.AmrefOffices", "amrefOfficeTypeId", "dbo.AmrefOfficeTypes", "amrefOfficeTypeId");
            AddForeignKey("dbo.ProposalSupportOffices", "amrefOfficeId", "dbo.AmrefOffices", "amrefOfficeId");
            AddForeignKey("dbo.ProposalSubmittingOffices", "amrefOfficeId", "dbo.AmrefOffices", "amrefOfficeId");
            AddForeignKey("dbo.ProposalImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices", "amrefOfficeId");
            AddForeignKey("dbo.ProjectSupportOffices", "amrefOfficeId", "dbo.AmrefOffices", "amrefOfficeId");
            AddForeignKey("dbo.ProjectImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices", "amrefOfficeId");
            AddForeignKey("dbo.CountryAdmins", "amrefOfficeId", "dbo.AmrefOffices", "amrefOfficeId");
        }
    }
}
