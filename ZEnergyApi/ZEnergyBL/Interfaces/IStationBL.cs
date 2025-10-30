using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZEnergyEntities;

namespace ZEnergyBL.Interfaces
{
    public interface IStationBL
    {
        Task<List<StationDTO>> GetAll();
        Task<StationDTO?> GetById(string id);
        Task<List<StationDTO>> GetAllByAddress(string address);
        Task<(decimal Latitude, decimal Longitude)?> GetCoordinates(string id);
        Task Create(StationDTO stationDTO);
        Task Update(StationDTO stationDTO);
        Task Delete(string id);
    }
}
