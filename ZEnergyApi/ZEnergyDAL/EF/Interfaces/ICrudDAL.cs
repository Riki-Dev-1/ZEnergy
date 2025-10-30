using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZEnergyDAL.EF.Interfaces
{
    public interface ICrudDAL<T>
    {
        Task<List<T>> GetAll();
        Task<T?> GetById(string id);
        Task Create(T entity);
        Task Update(T entity);
        Task Delete(string id);
    }
}
