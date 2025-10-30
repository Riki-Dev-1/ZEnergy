using System;
using System.Collections.Generic;

namespace ZEnergyDAL.EF.Models;

public partial class ChargingPoint
{
    public int PointId { get; set; }

    public int StationId { get; set; }

    public string? Name { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<ChargingSession> ChargingSessions { get; set; } = new List<ChargingSession>();

    public virtual Station Station { get; set; } = null!;
}
