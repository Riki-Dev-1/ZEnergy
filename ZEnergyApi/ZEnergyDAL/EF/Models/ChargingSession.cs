using System;
using System.Collections.Generic;

namespace ZEnergyDAL.EF.Models;

public partial class ChargingSession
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

    public virtual Car? Car { get; set; }

    public virtual ChargingPoint Point { get; set; } = null!;

    public virtual User? User { get; set; }
}
