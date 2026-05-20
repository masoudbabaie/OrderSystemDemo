using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderSystemDemo.Data.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task AddAsync(T entity);

        Task<List<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        Task DeleteAsync(T entity);
    }
}
