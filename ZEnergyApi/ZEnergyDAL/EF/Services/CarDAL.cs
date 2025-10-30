using Microsoft.EntityFrameworkCore;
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
    public class CarDAL : ICarDAL
    {
        private readonly EnergyContext _energyContext;

        public CarDAL(EnergyContext energyContext)
        {
            _energyContext = energyContext;
        }

        public async Task<List<Car>> GetAll()
        {
            return await _energyContext.Cars
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Car?> GetById(string id)
        {
            int carId = Convert.ToInt32(id);
            return await _energyContext.Cars
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CarId == carId);
        }

        public async Task Create(Car car)
        {
            bool exists = await _energyContext.Cars
                .AnyAsync(c => c.Plate == car.Plate);

            if (exists)
                throw new InvalidOperationException($"Car with plate {car.Plate} already exists.");

            await _energyContext.Cars.AddAsync(car);
            await _energyContext.SaveChangesAsync();
        }

        public async Task Update(Car car)
        {
            var existing = await _energyContext.Cars
                .FirstOrDefaultAsync(c => c.CarId == car.CarId);

            if (existing == null)
                throw new InvalidOperationException($"Car with ID {car.CarId} not found.");

            _energyContext.Entry(existing).CurrentValues.SetValues(car);
            await _energyContext.SaveChangesAsync();
        }

        public async Task Delete(string id)
        {
            int carId = Convert.ToInt32(id);
            var existing = await _energyContext.Cars
                .FindAsync(carId);

            if (existing == null)
                throw new InvalidOperationException($"Car with ID {id} not found.");

            _energyContext.Cars
                .Remove(existing);
            await _energyContext.SaveChangesAsync();
        }

        public async Task<Car?> GetByPlateNumber(string plate)
        {
            return await _energyContext
                .Cars
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Plate == plate);
        }
    }
}
