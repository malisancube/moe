namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProposalTableModified : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Proposals", "closed", c => c.Boolean(nullable: false));
            AddColumn("dbo.ProposalSubmissions", "comments", c => c.String());
            AddColumn("dbo.ProposalSubmissions", "personId", c => c.Guid());
            CreateIndex("dbo.ProposalSubmissions", "personId");
            AddForeignKey("dbo.ProposalSubmissions", "personId", "dbo.People", "personId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProposalSubmissions", "personId", "dbo.People");
            DropIndex("dbo.ProposalSubmissions", new[] { "personId" });
            DropColumn("dbo.ProposalSubmissions", "personId");
            DropColumn("dbo.ProposalSubmissions", "comments");
            DropColumn("dbo.Proposals", "closed");
        }
    }
}
