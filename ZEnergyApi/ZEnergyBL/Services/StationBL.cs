using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZEnergyBL.Interfaces;
using ZEnergyDAL.EF.Interfaces;
using ZEnergyDAL.EF.Models;
using ZEnergyEntities;

namespace ZEnergyBL.Services
{
    public class StationBL : IStationBL
    {
        private readonly IStationDAL _stationDAL;
        private readonly IMapper _mapper;
        private readonly ILogger<StationBL> _logger;

        public StationBL(IStationDAL stationDAL, IMapper mapper, ILogger<StationBL> logger)
        {
            _stationDAL = stationDAL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<StationDTO>> GetAll()
        {
            _logger.LogInformation("Fetching all stations from database...");
            var stations = await _stationDAL.GetAll();

            if (stations == null || stations.Count == 0)
            {
                _logger.LogWarning("No stations found in database.");
                return new List<StationDTO>();
            }

            _logger.LogInformation("{Count} stations retrieved successfully.", stations.Count);
            return _mapper.Map<List<StationDTO>>(stations);
        }

        public async Task<StationDTO?> GetById(string id)
        {
            _logger.LogInformation("Fetching station by ID: {Id}", id);
            var station = await _stationDAL.GetById(id);

            if (station == null)
            {
                _logger.LogWarning("Station ID {Id} not found.", id);
                return null;
            }

            _logger.LogInformation("Station ID {Id} retrieved successfully.", id);
            return _mapper.Map<StationDTO>(station);
        }

        public async Task<List<StationDTO>> GetAllByAddress(string address)
        {
            _logger.LogInformation("Fetching all stations with address: {Address}", address);
            var stations = await _stationDAL.GetAllByAddress(address);

            if (stations == null || stations.Count == 0)
            {
                _logger.LogWarning("No stations found for address: {Address}", address);
                return new List<StationDTO>();
            }

            _logger.LogInformation("{Count} stations found for address: {Address}", stations.Count, address);
            return _mapper.Map<List<StationDTO>>(stations);
        }


        public async Task<(decimal Latitude, decimal Longitude)?> GetCoordinates(string id)
        {
            _logger.LogInformation("Fetching coordinates for station ID: {Id}", id);
            var coords = await _stationDAL.GetCoordinates(id);

            if (coords == null)
            {
                _logger.LogWarning("Coordinates not found for station ID {Id}.", id);
                return null;
            }

            _logger.LogInformation("Coordinates for station ID {Id}: ({Lat}, {Lon})", id, coords.Value.Latitude, coords.Value.Longitude);
            return coords;
        }

        public async Task Create(StationDTO stationDTO)
        {
            _logger.LogInformation("Creating new station: {Name}", stationDTO.Name);
            var station = _mapper.Map<Station>(stationDTO);

            await _stationDAL.Create(station);
            _logger.LogInformation("Station {Name} created successfully.", stationDTO.Name);
        }

        public async Task Update(StationDTO stationDTO)
        {
            _logger.LogInformation("Updating station ID: {Id}", stationDTO.StationId);
            var existing = await _stationDAL.GetById(stationDTO.StationId.ToString()!);

            if (existing == null)
            {
                _logger.LogWarning("Station ID {Id} not found for update.", stationDTO.StationId);
                throw new InvalidOperationException($"Station ID {stationDTO.StationId} not found.");
            }

            var station = _mapper.Map<Station>(stationDTO);
            await _stationDAL.Update(station);
            _logger.LogInformation("Station ID {Id} updated successfully.", stationDTO.StationId);
        }

        public async Task Delete(string id)
        {
            _logger.LogInformation("Attempting to delete station ID: {Id}", id);
            var existing = await _stationDAL.GetById(id);

            if (existing == null)
            {
                _logger.LogWarning("Station ID {Id} not found for deletion.", id);
                throw new InvalidOperationException($"Station ID {id} not found.");
            }

            await _stationDAL.Delete(id);
            _logger.LogInformation("Station ID {Id} deleted successfully.", id);
        }
    }
}

