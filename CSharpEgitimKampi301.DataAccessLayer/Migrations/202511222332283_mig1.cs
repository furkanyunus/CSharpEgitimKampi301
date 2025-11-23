namespace CSharpEgitimKampi301.DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mig1 : DbMigration
    {
        public override void Up()//update işlemi yapınca veritabanında yapılacak değişiklikler
        {
            AddColumn("dbo.Customers", "CustomerStatus", c => c.Boolean(nullable: false));
        }
        
        public override void Down()//veritabanında yapılan değişiklikleri geri alır
        {
            DropColumn("dbo.Customers", "CustomerStatus");
        }
    }
}
