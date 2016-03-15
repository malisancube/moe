namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProposalAssistantReviewer : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProposalAssistantReviewers",
                c => new
                    {
                        proposalAssistantRevieweeId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalAssistantRevieweeId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.personId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProposalAssistantReviewers", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalAssistantReviewers", "personId", "dbo.People");
            DropIndex("dbo.ProposalAssistantReviewers", new[] { "personId" });
            DropIndex("dbo.ProposalAssistantReviewers", new[] { "proposalId" });
            DropTable("dbo.ProposalAssistantReviewers");
        }
    }
}
