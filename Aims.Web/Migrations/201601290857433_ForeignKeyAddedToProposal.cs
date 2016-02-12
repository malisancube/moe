namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ForeignKeyAddedToProposal : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Proposals", new[] { "FinancialYears_Id" });
            DropIndex("dbo.Proposals", new[] { "Persons_Id" });
            DropColumn("dbo.Proposals", "fincancialYearId");
            DropColumn("dbo.Proposals", "personId");
            DropColumn("dbo.Proposals", "receivedBy");
            RenameColumn(table: "dbo.Proposals", name: "FinancialYears_Id", newName: "fincancialYearId");
            RenameColumn(table: "dbo.Proposals", name: "Persons_Id", newName: "personId");
            RenameColumn(table: "dbo.Proposals", name: "Receiver_Id", newName: "receivedBy");
            RenameIndex(table: "dbo.Proposals", name: "IX_Receiver_Id", newName: "IX_receivedBy");
            AlterColumn("dbo.Proposals", "fincancialYearId", c => c.Guid(nullable: false));
            AlterColumn("dbo.Proposals", "personId", c => c.Guid(nullable: false));
            CreateIndex("dbo.Proposals", "personId");
            CreateIndex("dbo.Proposals", "fincancialYearId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Proposals", new[] { "fincancialYearId" });
            DropIndex("dbo.Proposals", new[] { "personId" });
            AlterColumn("dbo.Proposals", "personId", c => c.Guid());
            AlterColumn("dbo.Proposals", "fincancialYearId", c => c.Guid());
            RenameIndex(table: "dbo.Proposals", name: "IX_receivedBy", newName: "IX_Receiver_Id");
            RenameColumn(table: "dbo.Proposals", name: "receivedBy", newName: "Receiver_Id");
            RenameColumn(table: "dbo.Proposals", name: "personId", newName: "Persons_Id");
            RenameColumn(table: "dbo.Proposals", name: "fincancialYearId", newName: "FinancialYears_Id");
            AddColumn("dbo.Proposals", "receivedBy", c => c.Guid());
            AddColumn("dbo.Proposals", "personId", c => c.Guid(nullable: false));
            AddColumn("dbo.Proposals", "fincancialYearId", c => c.Guid(nullable: false));
            CreateIndex("dbo.Proposals", "Persons_Id");
            CreateIndex("dbo.Proposals", "FinancialYears_Id");
        }
    }
}
