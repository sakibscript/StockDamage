namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialDatabaseCreation : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Currencies",
                c => new
                    {
                        CurrencyId = c.Int(nullable: false, identity: true),
                        CurrencyName = c.String(nullable: false, maxLength: 50),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.CurrencyId);
            
            CreateTable(
                "dbo.StockDamages",
                c => new
                    {
                        StockDamageId = c.Int(nullable: false, identity: true),
                        GodownId = c.Int(nullable: false),
                        SubItemCodeId = c.Int(nullable: false),
                        CurrencyId = c.Int(nullable: false),
                        EmployeeId = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Rate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AmountIn = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DrACHead = c.String(maxLength: 100),
                        Comments = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.StockDamageId)
                .ForeignKey("dbo.Currencies", t => t.CurrencyId, cascadeDelete: true)
                .ForeignKey("dbo.Employees", t => t.EmployeeId, cascadeDelete: true)
                .ForeignKey("dbo.Godowns", t => t.GodownId, cascadeDelete: true)
                .ForeignKey("dbo.SubItemCodes", t => t.SubItemCodeId, cascadeDelete: true)
                .Index(t => t.GodownId)
                .Index(t => t.SubItemCodeId)
                .Index(t => t.CurrencyId)
                .Index(t => t.EmployeeId);
            
            CreateTable(
                "dbo.Employees",
                c => new
                    {
                        EmployeeId = c.Int(nullable: false, identity: true),
                        EmployeeName = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.EmployeeId);
            
            CreateTable(
                "dbo.Godowns",
                c => new
                    {
                        GowdownId = c.Int(nullable: false, identity: true),
                        GodownNo = c.String(nullable: false, maxLength: 50),
                        GodownName = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.GowdownId);
            
            CreateTable(
                "dbo.SubItemCodes",
                c => new
                    {
                        SubItemId = c.Int(nullable: false, identity: true),
                        SubItemCodeNo = c.String(nullable: false, maxLength: 50),
                        SubItemName = c.String(nullable: false, maxLength: 100),
                        Unit = c.String(nullable: false, maxLength: 20),
                        Weight = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.SubItemId);
            
            CreateTable(
                "dbo.Stocks",
                c => new
                    {
                        StockId = c.Int(nullable: false, identity: true),
                        SubItemCodeId = c.Int(nullable: false),
                        StockQuantity = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.StockId)
                .ForeignKey("dbo.SubItemCodes", t => t.SubItemCodeId, cascadeDelete: true)
                .Index(t => t.SubItemCodeId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.StockDamages", "SubItemCodeId", "dbo.SubItemCodes");
            DropForeignKey("dbo.Stocks", "SubItemCodeId", "dbo.SubItemCodes");
            DropForeignKey("dbo.StockDamages", "GodownId", "dbo.Godowns");
            DropForeignKey("dbo.StockDamages", "EmployeeId", "dbo.Employees");
            DropForeignKey("dbo.StockDamages", "CurrencyId", "dbo.Currencies");
            DropIndex("dbo.Stocks", new[] { "SubItemCodeId" });
            DropIndex("dbo.StockDamages", new[] { "EmployeeId" });
            DropIndex("dbo.StockDamages", new[] { "CurrencyId" });
            DropIndex("dbo.StockDamages", new[] { "SubItemCodeId" });
            DropIndex("dbo.StockDamages", new[] { "GodownId" });
            DropTable("dbo.Stocks");
            DropTable("dbo.SubItemCodes");
            DropTable("dbo.Godowns");
            DropTable("dbo.Employees");
            DropTable("dbo.StockDamages");
            DropTable("dbo.Currencies");
        }
    }
}
