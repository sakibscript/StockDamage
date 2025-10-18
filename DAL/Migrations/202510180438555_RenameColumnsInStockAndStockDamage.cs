namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameColumnsInStockAndStockDamage : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.StockDamages", "GodownId", "dbo.Godowns");
            RenameColumn(table: "dbo.StockDamages", name: "SubItemCodeId", newName: "SubItemId");
            RenameColumn(table: "dbo.Stocks", name: "SubItemCodeId", newName: "SubItemId");
            RenameIndex(table: "dbo.StockDamages", name: "IX_SubItemCodeId", newName: "IX_SubItemId");
            RenameIndex(table: "dbo.Stocks", name: "IX_SubItemCodeId", newName: "IX_SubItemId");
            RenameColumn(table: "dbo.Godowns", name: "GowdownId", newName: "GodownId");

        }

        public override void Down()
        {
            AddColumn("dbo.Godowns", "GowdownId", c => c.Int(nullable: false, identity: true));
            DropForeignKey("dbo.StockDamages", "GodownId", "dbo.Godowns");
            DropPrimaryKey("dbo.Godowns");
            DropColumn("dbo.Godowns", "GodownId");
            AddPrimaryKey("dbo.Godowns", "GowdownId");
            RenameIndex(table: "dbo.Stocks", name: "IX_SubItemId", newName: "IX_SubItemCodeId");
            RenameIndex(table: "dbo.StockDamages", name: "IX_SubItemId", newName: "IX_SubItemCodeId");
            RenameColumn(table: "dbo.Stocks", name: "SubItemId", newName: "SubItemCodeId");
            RenameColumn(table: "dbo.StockDamages", name: "SubItemId", newName: "SubItemCodeId");
            AddForeignKey("dbo.StockDamages", "GodownId", "dbo.Godowns", "GowdownId", cascadeDelete: true);
        }
    }
}
