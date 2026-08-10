namespace Postgresql_EF_KitapTakipSistemi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTeslimTarihiToOdunc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Ödünc", "TeslimTarihi", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Ödünc", "TeslimTarihi");
        }
    }
}
