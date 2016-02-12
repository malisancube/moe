namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProposalReviewers : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.AssignProposalReviewers", newName: "ProposalReviewers");
            RenameColumn(table: "dbo.Proposals", name: "ReceivedBy_Id", newName: "Receiver_Id");
            RenameIndex(table: "dbo.Proposals", name: "IX_ReceivedBy_Id", newName: "IX_Receiver_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.Proposals", name: "IX_Receiver_Id", newName: "IX_ReceivedBy_Id");
            RenameColumn(table: "dbo.Proposals", name: "Receiver_Id", newName: "ReceivedBy_Id");
            RenameTable(name: "dbo.ProposalReviewers", newName: "AssignProposalReviewers");
        }
    }
}
