using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.EF.Tables;


namespace DAL.EF
{
    public class SDContext : DbContext
    {
        public SDContext() : base("name=SDContext") { }
        public DbSet<Godown> Godowns { get; set; }
        public DbSet<SubItemCode> SubItemCodes { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<StockDamage> StockDamages { get; set; }

    }
}
