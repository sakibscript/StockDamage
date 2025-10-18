using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Currency
    {
        [Key]
        public int CurrencyId { get; set; }

        [Required, StringLength(50)]
        public string CurrencyName { get; set; }

        [Required]
        public decimal ExchangeRate { get; set; }

        public virtual List<StockDamage> StockDamages { get; set; }
    }
}
