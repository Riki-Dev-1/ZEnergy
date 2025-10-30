using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZEnergyDAL.EF.Contexts;
using ZEnergyDAL.EF.Interfaces;
using ZEnergyDAL.EF.Models;

namespace ZEnergyDAL.EF.Services
{
    public class StationDAL : IStationDAL
    {
        private readonly EnergyContext _energyContext;

        public StationDAL(EnergyContext energyContext)
        {
            _energyContext = energyContext;
        }

        public async Task<List<Station>> GetAll()
        {
            return await _energyContext.Stations
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Station?> GetById(string id)
        {
            int stationId = Convert.ToInt32(id);
            return await _energyContext.Stations
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StationId == stationId);
        }

        public async Task Create(Station station)
        {
            bool exists = await _energyContext.Stations
                .AnyAsync(s => s.Latitude == station.Latitude && s.Longitude == station.Longitude);

            if (exists)
                throw new InvalidOperationException(
                    $"A station already exists at coordinates ({station.Latitude}, {station.Longitude}).");

            await _energyContext.Stations.AddAsync(station);
            await _energyContext.SaveChangesAsync();
        }

        public async Task Update(Station station)
        {
            var existing = await _energyContext.Stations
                .FirstOrDefaultAsync(s => s.StationId == station.StationId);

            if (existing == null)
                throw new InvalidOperationException($"Station with ID {station.StationId} not found.");

            bool duplicate = await _energyContext.Stations
                .AnyAsync(s => s.StationId != station.StationId &&
                               s.Latitude == station.Latitude &&
                               s.Longitude == station.Longitude);

            if (duplicate)
                throw new InvalidOperationException(
                    $"Another station already exists at coordinates ({station.Latitude}, {station.Longitude}).");

            _energyContext.Entry(existing).CurrentValues.SetValues(station);
            await _energyContext.SaveChangesAsync();
        }

        public async Task Delete(string id)
        {
            int stationId = Convert.ToInt32(id);
            var existing = await _energyContext.Stations
                .FindAsync(stationId);

            if (existing == null)
                throw new InvalidOperationException($"Station with ID {id} not found.");

            _energyContext.Stations.Remove(existing);
            await _energyContext.SaveChangesAsync();
        }

        public async Task<List<Station>> GetAllByAddress(string address)
        {
            return await _energyContext.Stations
                .AsNoTracking()
                .Where(s => s.Address == address)
                .ToListAsync();
        }

        public async Task<(decimal Latitude, decimal Longitude)?> GetCoordinates(string id)
        {
            int stationId = Convert.ToInt32(id);

            var result = await _energyContext.Stations
                .AsNoTracking()
                .Where(s => s.StationId == stationId)
                .Select(s => new { s.Latitude, s.Longitude })
                .FirstOrDefaultAsync();

            if (result == null)
                return null;

            return (result.Latitude ?? -1, result.Longitude ?? -1);
        }

    }
}
