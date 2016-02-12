namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AssignedPropsoals : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.ProposalReviewers", name: "Assigner_Id", newName: "AssignedBy_Id");
            RenameIndex(table: "dbo.ProposalReviewers", name: "IX_Assigner_Id", newName: "IX_AssignedBy_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.ProposalReviewers", name: "IX_AssignedBy_Id", newName: "IX_Assigner_Id");
            RenameColumn(table: "dbo.ProposalReviewers", name: "AssignedBy_Id", newName: "Assigner_Id");
        }
    }
}
