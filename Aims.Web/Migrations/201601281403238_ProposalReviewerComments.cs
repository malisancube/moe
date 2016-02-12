namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProposalReviewerComments : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProposalReviewerComments",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        proposalSubmissionId = c.Guid(nullable: false),
                        dateCommented = c.DateTime(nullable: false),
                        comment = c.String(),
                        personId = c.Guid(nullable: false),
                        signedOff = c.Boolean(nullable: false),
                        submittedToDonor = c.Boolean(nullable: false),
                        dateSubmittedToDonor = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ProposalSubmissions", t => t.proposalSubmissionId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.proposalSubmissionId)
                .Index(t => t.personId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProposalReviewerComments", "personId", "dbo.People");
            DropForeignKey("dbo.ProposalReviewerComments", "proposalSubmissionId", "dbo.ProposalSubmissions");
            DropIndex("dbo.ProposalReviewerComments", new[] { "personId" });
            DropIndex("dbo.ProposalReviewerComments", new[] { "proposalSubmissionId" });
            DropTable("dbo.ProposalReviewerComments");
        }
    }
}
