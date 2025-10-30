using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZEnergyEntities
{
    public class ChargingSessionDTO
    {
        public int SessionId { get; set; }

        public int PointId { get; set; }

        public int? CarId { get; set; }

        public int? UserId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int? BilledMinutes { get; set; }

        public decimal? PricePerMinuteAtStart { get; set; }

        public decimal? EnergyPerMinuteUsed { get; set; }

        public decimal? EnergyDeliveredKwh { get; set; }

        public decimal? TotalPrice { get; set; }

        public string? PaymentStatus { get; set; }

        public string SessionStatus { get; set; } = null!;
    }
}
