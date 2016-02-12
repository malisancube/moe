namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedProposalReviewerForeignKey : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProposalReviewers", new[] { "AssignedBy_Id" });
            DropColumn("dbo.ProposalReviewers", "assigner");
            RenameColumn(table: "dbo.ProposalReviewers", name: "AssignedBy_Id", newName: "assigner");
            AlterColumn("dbo.ProposalReviewers", "assigner", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProposalReviewers", "assigner");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ProposalReviewers", new[] { "assigner" });
            AlterColumn("dbo.ProposalReviewers", "assigner", c => c.Guid());
            RenameColumn(table: "dbo.ProposalReviewers", name: "assigner", newName: "AssignedBy_Id");
            AddColumn("dbo.ProposalReviewers", "assigner", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProposalReviewers", "AssignedBy_Id");
        }
    }
}
