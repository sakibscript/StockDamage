using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class GodownDTO
    {
        public int GodownId { get; set; }

        [Required(ErrorMessage = "Godown number is required.")]
        [StringLength(50, ErrorMessage = "Godown number cannot exceed 50 characters.")]
        public string GodownNo { get; set; }

        [Required(ErrorMessage = "Godown name is required.")]
        [StringLength(100, ErrorMessage = "Godown name cannot exceed 100 characters.")]
        public string GodownName { get; set; }
    }
}
