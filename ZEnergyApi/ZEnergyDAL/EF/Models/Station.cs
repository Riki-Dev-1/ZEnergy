using System;
using System.Collections.Generic;

namespace ZEnergyDAL.EF.Models;

public partial class Station
{
    public int StationId { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public virtual ICollection<ChargingPoint> ChargingPoints { get; set; } = new List<ChargingPoint>();
}
