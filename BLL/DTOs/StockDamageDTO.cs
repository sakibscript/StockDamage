using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class StockDamageDTO
    {
        [Required(ErrorMessage = "Please select a Godown.")]
        public int GodownId { get; set; }

        [Required(ErrorMessage = "Please select an Item.")]
        public int SubItemId { get; set; }

        [Required(ErrorMessage = "Please select a Currency.")]
        public int CurrencyId { get; set; }

        [Required(ErrorMessage = "Please select an Employee.")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Rate is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Rate must be greater than zero.")]
        public decimal Rate { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal AmountIn { get; set; }

        public decimal TotalAmount { get; set; }

        [StringLength(100, ErrorMessage = "Dr A/C Head cannot exceed 100 characters.")]
        public string DrAcHead { get; set; } = "Stock Damage";

        [StringLength(500, ErrorMessage = "Comments should not exceed 500 characters.")]
        public string Comments { get; set; }

        [Required(ErrorMessage = "Please select a date.")]
        public DateTime CreatedAt { get; set; } = DateTime.Today;
    }
}
