namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProgramProjects_programProposal : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProgramProjects",
                c => new
                    {
                        programProjectId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.programProjectId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.officeProgramId);
            
            CreateTable(
                "dbo.ProgramProposals",
                c => new
                    {
                        programProposalId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.programProposalId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.officeProgramId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProgramProposals", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProgramProposals", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.ProgramProjects", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProgramProjects", "officeProgramId", "dbo.OfficePrograms");
            DropIndex("dbo.ProgramProposals", new[] { "officeProgramId" });
            DropIndex("dbo.ProgramProposals", new[] { "proposalId" });
            DropIndex("dbo.ProgramProjects", new[] { "officeProgramId" });
            DropIndex("dbo.ProgramProjects", new[] { "projectId" });
            DropTable("dbo.ProgramProposals");
            DropTable("dbo.ProgramProjects");
        }
    }
}
