using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaMizza.Service
{
    public interface IService<T> where T : class
    {
        T Create(T entity);
        T GetById(int id);
        List<T> GetAll();

        void Delete(int id);

    }
}
