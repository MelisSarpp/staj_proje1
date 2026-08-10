namespace Postgresql_EF_KitapTakipSistemi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UyeTCDuzeltildi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Ödünc", "UyeTC", c => c.Int(nullable: false));
            DropColumn("dbo.Ödünc", "UyeT");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Ödünc", "UyeT", c => c.Int(nullable: false));
            DropColumn("dbo.Ödünc", "UyeTC");
        }
    }
}
