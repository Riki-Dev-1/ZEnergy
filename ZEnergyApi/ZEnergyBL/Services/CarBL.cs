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
    public class CarBL : ICarBL
    {
        private readonly ICarDAL _carDAL;
        private readonly IMapper _mapper;
        private readonly ILogger<CarBL> _logger;

        public CarBL(ICarDAL carDAL, IMapper mapper, ILogger<CarBL> logger)
        {
            _carDAL = carDAL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<CarDTO>> GetAll()
        {
            _logger.LogInformation("Fetching all cars from database");
            var cars = await _carDAL.GetAll();

            if (cars == null || cars.Count == 0)
            {
                _logger.LogWarning("No cars found in database.");
                return new List<CarDTO>();
            }

            _logger.LogInformation("{Count} cars retrieved successfully", cars.Count);
            return _mapper.Map<List<CarDTO>>(cars);
        }

        public async Task<CarDTO?> GetById(string id)
        {
            _logger.LogInformation("Fetching car by ID: {Id}", id);
            var car = await _carDAL.GetById(id);

            if (car == null)
            {
                _logger.LogWarning("Car with ID {Id} not found", id);
                return null;
            }

            _logger.LogInformation("Car {Id} found successfully", id);
            return _mapper.Map<CarDTO>(car);
        }

        public async Task<CarDTO?> GetByPlateNumber(string plate)
        {
            _logger.LogInformation("Fetching car by plate: {Plate}", plate);
            var car = await _carDAL.GetByPlateNumber(plate);

            if (car == null)
            {
                _logger.LogWarning("Car with plate {Plate} not found", plate);
                return null;
            }

            _logger.LogInformation("Car with plate {Plate} retrieved successfully", plate);
            return _mapper.Map<CarDTO>(car);
        }

        public async Task Create(CarDTO carDTO)
        {
            _logger.LogInformation("Creating new car with plate: {Plate}", carDTO.Plate);
            var car = _mapper.Map<Car>(carDTO);

            await _carDAL.Create(car);
            _logger.LogInformation("Car {Plate} created successfully", carDTO.Plate);
        }

        public async Task Update(CarDTO carDTO)
        {
            if (carDTO.CarId == null)
                throw new ArgumentException("CarId is required for update");

            var car = await _carDAL.GetById(carDTO.CarId.ToString());
            if (car == null)
                throw new InvalidOperationException($"Car with ID {carDTO.CarId} not found");

            _mapper.Map(carDTO, car);
            await _carDAL.Update(car);
        }

        public async Task Delete(string id)
        {
            _logger.LogInformation("Attempting to delete car ID: {Id}", id);
            var existing = await _carDAL.GetById(id);

            if (existing == null)
            {
                _logger.LogWarning("Car ID {Id} not found for deletion", id);
                throw new InvalidOperationException($"Car ID {id} not found");
            }

            await _carDAL.Delete(id);
            _logger.LogInformation("Car ID {Id} deleted successfully", id);
        }
    }
}

