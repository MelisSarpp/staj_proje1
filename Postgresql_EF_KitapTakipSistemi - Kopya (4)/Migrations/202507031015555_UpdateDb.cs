namespace Postgresql_EF_KitapTakipSistemi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDb : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Ödünc", "KitapId");
            CreateIndex("dbo.Ödünc", "UyeTC");
            AddForeignKey("dbo.Ödünc", "KitapId", "dbo.Kitaps", "KitapId", cascadeDelete: true);
            AddForeignKey("dbo.Ödünc", "UyeTC", "dbo.Üye", "UyeTC", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ödünc", "UyeTC", "dbo.Üye");
            DropForeignKey("dbo.Ödünc", "KitapId", "dbo.Kitaps");
            DropIndex("dbo.Ödünc", new[] { "UyeTC" });
            DropIndex("dbo.Ödünc", new[] { "KitapId" });
        }
    }
}
