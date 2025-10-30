using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZEnergyEntities
{
    public class CarDTO
    {
        public int? CarId { get; set; }

        public int? UserId { get; set; }

        [Required]
        [StringLength(15)]
        public string Plate { get; set; } = string.Empty;

        public string? Model { get; set; }

        [Required]
        public double BatteryKwh { get; set; } = 0;
    }
}
