namespace Postgresql_EF_KitapTakipSistemi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class deneme1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Kitaps",
                c => new
                    {
                        KitapId = c.Int(nullable: false, identity: true),
                        KitapAdi = c.String(),
                        YazarAdi = c.String(),
                        StokAdedi = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.KitapId);
            
            CreateTable(
                "dbo.Ödünc",
                c => new
                    {
                        OduncId = c.Int(nullable: false, identity: true),
                        KitapId = c.Int(nullable: false),
                        UyeT = c.Int(nullable: false),
                        OduncTarihi = c.DateTime(nullable: false),
                        IadeTarihi = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.OduncId);
            
            CreateTable(
                "dbo.Üye",
                c => new
                    {
                        UyeTC = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(),
                        Email = c.String(),
                    })
                .PrimaryKey(t => t.UyeTC);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Üye");
            DropTable("dbo.Ödünc");
            DropTable("dbo.Kitaps");
        }
    }
}
