namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AllIndicatorValuesToString : DbMigration
    {
        public override void Up()
        {
            // Todo: Migration Lookup using this
            //select* from sysobjects o
            //inner join syscolumns c
            //on o.id = c.cdefault
            //inner join sysobjects t
            //on c.id = t.id
            //where o.xtype = 'D'

            Sql("ALTER TABLE [Disaggregators] DROP CONSTRAINT DF__Disaggreg__Actua__2A363CC5");
            AlterColumn("dbo.Disaggregators", "ActualValue", c => c.String());
            AlterColumn("dbo.DepartmentIndicatorValues", "ActualValue", c => c.String());
            AlterColumn("dbo.ProjectIndicatorValues", "ActualValue", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ProjectIndicatorValues", "ActualValue", c => c.Double());
            AlterColumn("dbo.DepartmentIndicatorValues", "ActualValue", c => c.Double());
            AlterColumn("dbo.Disaggregators", "ActualValue", c => c.Double());
        }
    }
}
