using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Godown
    {
        [Key]
        public int GodownId { get; set; }

        [Required, StringLength(50)]
        public string GodownNo { get; set; }

        [Required, StringLength(100)]
        public string GodownName { get; set; }

        public virtual List<StockDamage> StockDamages { get; set; }
    }
}
