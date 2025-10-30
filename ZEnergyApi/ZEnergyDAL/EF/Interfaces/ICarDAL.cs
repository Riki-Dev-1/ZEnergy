using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZEnergyDAL.EF.Models;

namespace ZEnergyDAL.EF.Interfaces
{
    public interface ICarDAL: ICrudDAL<Car>
    {
        Task<Car?> GetByPlateNumber(string plate);
    }
}
