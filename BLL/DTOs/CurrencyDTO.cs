using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class CurrencyDTO
    {
        public int CurrencyId { get; set; }

        [Required(ErrorMessage = "Currency name is required.")]
        [StringLength(20, ErrorMessage = "Currency name cannot be exceed 20 characters.")]
        public string CurrencyName { get; set; }

        [Required(ErrorMessage = "Exchange rate is required.")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Exchange rate must be greater than zero.")]
        public decimal ExchangeRate { get; set; }
    }
}
