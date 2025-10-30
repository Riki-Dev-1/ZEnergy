using System;
using System.Collections.Generic;

namespace ZEnergyDAL.EF.Models;

public partial class Car
{
    public int CarId { get; set; }

    public int? UserId { get; set; }

    public string Plate { get; set; } = null!;

    public string? Model { get; set; }

    public double? BatteryKwh { get; set; }

    public virtual ICollection<ChargingSession> ChargingSessions { get; set; } = new List<ChargingSession>();

    public virtual User? User { get; set; }
}
