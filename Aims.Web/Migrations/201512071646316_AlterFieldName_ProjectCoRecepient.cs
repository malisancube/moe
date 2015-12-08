namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AlterFieldName_ProjectCoRecepient : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectCoRecepients", "projectCoRecepientName", c => c.String(nullable: false));
            DropColumn("dbo.ProjectCoRecepients", "projectRecepientTypeName");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectCoRecepients", "projectRecepientTypeName", c => c.String(nullable: false));
            DropColumn("dbo.ProjectCoRecepients", "projectCoRecepientName");
        }
    }
}
