using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZEnergyEntities
{
    public class ChargingPointDTO
    {
        public int PointId { get; set; }

        public int StationId { get; set; }

        public string? Name { get; set; }

        public string Status { get; set; } = null!;

    }
}
