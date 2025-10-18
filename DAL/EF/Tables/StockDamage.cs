using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class StockDamage
    {
        [Key]
        public int StockDamageId { get; set; }

        [Required]
        [ForeignKey("Godown")]
        public int GodownId { get; set; }
        public virtual Godown Godown { get; set; }

        [Required]
        [ForeignKey("SubItemCode")]
        public int SubItemId { get; set; }
        public virtual SubItemCode SubItemCode { get; set; }


        [Required]
        [ForeignKey("Currency")]
        public int CurrencyId { get; set; }
        public virtual Currency Currency { get; set; }


        [Required]
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }


        [Required]
        public decimal Quantity { get; set; }

        [Required]
        public decimal Rate { get; set; }

        [Required]
        public decimal AmountIn { get; set; }
        [Required]
        public decimal TotalAmount { get; set; }

        [StringLength(100)]
        public string DrACHead { get; set; } = "Stock Damage";

        [StringLength(500)]
        public string Comments { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Today;

    }
}
