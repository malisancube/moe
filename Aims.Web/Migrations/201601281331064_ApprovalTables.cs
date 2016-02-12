namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ApprovalTables : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Proposals", "personId", "dbo.People");
            DropIndex("dbo.Proposals", new[] { "personId" });
            CreateTable(
                "dbo.ApproveDepartmentUpdates",
                c => new
                    {
                        ApproveDeparmentUpdateId = c.Guid(nullable: false),
                        officeDepartmentId = c.Guid(nullable: false),
                        financialYearId = c.Guid(nullable: false),
                        month = c.String(nullable: false),
                        personId = c.Guid(nullable: false),
                        approvalDate = c.DateTime(nullable: false),
                        approved = c.Boolean(nullable: false),
                        rejected = c.Boolean(nullable: false),
                        comments = c.String(),
                    })
                .PrimaryKey(t => t.ApproveDeparmentUpdateId)
                .ForeignKey("dbo.FinancialYears", t => t.financialYearId)
                .ForeignKey("dbo.OfficeDepartments", t => t.officeDepartmentId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.officeDepartmentId)
                .Index(t => t.financialYearId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.ApproveProjectMonthlyActuals",
                c => new
                    {
                        approveProjectMonthlyActualid = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        financialYearId = c.Guid(nullable: false),
                        month = c.String(nullable: false),
                        comments = c.String(),
                        personId = c.Guid(nullable: false),
                        approved = c.Boolean(nullable: false),
                        confirm = c.Boolean(nullable: false),
                        approvalDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.approveProjectMonthlyActualid)
                .ForeignKey("dbo.FinancialYears", t => t.financialYearId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.financialYearId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.AssignProposalReviewers",
                c => new
                    {
                        assignProposalReviewerId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        reviewerId = c.Guid(nullable: false),
                        readerId = c.Guid(nullable: false),
                        assigner = c.Guid(nullable: false),
                        dateAssigned = c.DateTime(nullable: false),
                        comments = c.String(),
                        Assigner_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.assignProposalReviewerId)
                .ForeignKey("dbo.People", t => t.Assigner_Id)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .ForeignKey("dbo.People", t => t.readerId)
                .ForeignKey("dbo.People", t => t.reviewerId)
                .Index(t => t.proposalId)
                .Index(t => t.reviewerId)
                .Index(t => t.readerId)
                .Index(t => t.Assigner_Id);
            
            AddColumn("dbo.Proposals", "received", c => c.Boolean(nullable: false));
            AddColumn("dbo.Proposals", "dateReceived", c => c.DateTime());
            AddColumn("dbo.Proposals", "receivedBy", c => c.Guid());
            AddColumn("dbo.Proposals", "Persons_Id", c => c.Guid());
            AddColumn("dbo.Proposals", "ReceivedBy_Id", c => c.Guid());
            CreateIndex("dbo.Proposals", "Persons_Id");
            CreateIndex("dbo.Proposals", "ReceivedBy_Id");
            AddForeignKey("dbo.Proposals", "ReceivedBy_Id", "dbo.People", "personId");
            AddForeignKey("dbo.Proposals", "Persons_Id", "dbo.People", "personId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Proposals", "Persons_Id", "dbo.People");
            DropForeignKey("dbo.AssignProposalReviewers", "reviewerId", "dbo.People");
            DropForeignKey("dbo.AssignProposalReviewers", "readerId", "dbo.People");
            DropForeignKey("dbo.AssignProposalReviewers", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.Proposals", "ReceivedBy_Id", "dbo.People");
            DropForeignKey("dbo.AssignProposalReviewers", "Assigner_Id", "dbo.People");
            DropForeignKey("dbo.ApproveProjectMonthlyActuals", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ApproveProjectMonthlyActuals", "personId", "dbo.People");
            DropForeignKey("dbo.ApproveProjectMonthlyActuals", "financialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.ApproveDepartmentUpdates", "personId", "dbo.People");
            DropForeignKey("dbo.ApproveDepartmentUpdates", "officeDepartmentId", "dbo.OfficeDepartments");
            DropForeignKey("dbo.ApproveDepartmentUpdates", "financialYearId", "dbo.FinancialYears");
            DropIndex("dbo.Proposals", new[] { "ReceivedBy_Id" });
            DropIndex("dbo.Proposals", new[] { "Persons_Id" });
            DropIndex("dbo.AssignProposalReviewers", new[] { "Assigner_Id" });
            DropIndex("dbo.AssignProposalReviewers", new[] { "readerId" });
            DropIndex("dbo.AssignProposalReviewers", new[] { "reviewerId" });
            DropIndex("dbo.AssignProposalReviewers", new[] { "proposalId" });
            DropIndex("dbo.ApproveProjectMonthlyActuals", new[] { "personId" });
            DropIndex("dbo.ApproveProjectMonthlyActuals", new[] { "financialYearId" });
            DropIndex("dbo.ApproveProjectMonthlyActuals", new[] { "projectId" });
            DropIndex("dbo.ApproveDepartmentUpdates", new[] { "personId" });
            DropIndex("dbo.ApproveDepartmentUpdates", new[] { "financialYearId" });
            DropIndex("dbo.ApproveDepartmentUpdates", new[] { "officeDepartmentId" });
            DropColumn("dbo.Proposals", "ReceivedBy_Id");
            DropColumn("dbo.Proposals", "Persons_Id");
            DropColumn("dbo.Proposals", "receivedBy");
            DropColumn("dbo.Proposals", "dateReceived");
            DropColumn("dbo.Proposals", "received");
            DropTable("dbo.AssignProposalReviewers");
            DropTable("dbo.ApproveProjectMonthlyActuals");
            DropTable("dbo.ApproveDepartmentUpdates");
            CreateIndex("dbo.Proposals", "personId");
            AddForeignKey("dbo.Proposals", "personId", "dbo.People", "personId");
        }
    }
}
