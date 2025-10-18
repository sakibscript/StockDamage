using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class SubItemCode
    {
        [Key]
        public int SubItemId { get; set; }

        [Required, StringLength(50)]
        public string SubItemCodeNo { get; set; }

        [Required, StringLength(100)]
        public string SubItemName { get; set; }

        [Required, StringLength(20)]
        public string Unit { get; set; }

        public decimal Weight { get; set; }

        public virtual List<Stock> Stocks { get; set; }
        public virtual List<StockDamage> StockDamages { get; set; }
    }

}
