using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZEnergyEntities;

namespace ZEnergyBL.Interfaces
{
    public interface ICarBL
    {
        Task<List<CarDTO>> GetAll();
        Task<CarDTO?> GetById(string id);
        Task<CarDTO?> GetByPlateNumber(string plate);
        Task Create(CarDTO carDTO);
        Task Update(CarDTO carDTO);
        Task Delete(string id);
    }
}
