using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Stock
    {
        [Key]
        public int StockId { get; set; }

        [ForeignKey("SubItemCode")]
        public int SubItemId { get; set; }

        [Required]
        public decimal StockQuantity { get; set; }

        public SubItemCode SubItemCode { get; set; }
    }
}
