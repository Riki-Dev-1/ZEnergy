using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZEnergyDAL.EF.Models;

namespace ZEnergyDAL.EF.Interfaces
{
    public interface IStationDAL : ICrudDAL<Station>
    {
        Task<(decimal Latitude, decimal Longitude)?> GetCoordinates(string id);

        Task<List<Station>> GetAllByAddress(string address);
    }
}
