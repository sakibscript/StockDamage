using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class SubItemCodeDTO
    {
        public int SubItemId { get; set; }

        [Required(ErrorMessage = "Item code is required.")]
        [StringLength(50, ErrorMessage = "Item no. must be at most 50 characters long.")]
        public string SubItemCodeNo { get; set; }

        [Required(ErrorMessage = "Item name is required.")]
        [StringLength(100, ErrorMessage = "Item name must be at most 100 characters long.")]
        public string SubItemName { get; set; }

        [Required(ErrorMessage = "Unit is required.")]
        [StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters.")]
        public string Unit { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Weight must be positive.")]
        public decimal Weight { get; set; }
    }
}
