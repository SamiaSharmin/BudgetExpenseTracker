using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepository<T>
    {
        T Get(int id);
        bool Create(T d);
        bool Update(T d);
        bool Delete(int id);
        List<T> GetAll();

    }
}
