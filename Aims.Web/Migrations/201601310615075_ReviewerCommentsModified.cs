namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReviewerCommentsModified : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ProposalReviewerComments", "proposalSubmissionId", "dbo.ProposalSubmissions");
            DropIndex("dbo.ProposalReviewerComments", new[] { "proposalSubmissionId" });
            RenameColumn(table: "dbo.ProposalReviewers", name: "assignProposalReviewerId", newName: "proposalReviewerId");
            AddColumn("dbo.ProposalReviewerComments", "proposalReviewerId", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProposalReviewerComments", "proposalReviewerId");
            AddForeignKey("dbo.ProposalReviewerComments", "proposalReviewerId", "dbo.ProposalReviewers", "proposalReviewerId");
            DropColumn("dbo.ProposalReviewerComments", "proposalSubmissionId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProposalReviewerComments", "proposalSubmissionId", c => c.Guid(nullable: false));
            DropForeignKey("dbo.ProposalReviewerComments", "proposalReviewerId", "dbo.ProposalReviewers");
            DropIndex("dbo.ProposalReviewerComments", new[] { "proposalReviewerId" });
            DropColumn("dbo.ProposalReviewerComments", "proposalReviewerId");
            RenameColumn(table: "dbo.ProposalReviewers", name: "proposalReviewerId", newName: "assignProposalReviewerId");
            CreateIndex("dbo.ProposalReviewerComments", "proposalSubmissionId");
            AddForeignKey("dbo.ProposalReviewerComments", "proposalSubmissionId", "dbo.ProposalSubmissions", "proposalSubmissionId");
        }
    }
}
