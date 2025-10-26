using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contracts
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        //get all
        Task<IEnumerable<TEntity>> GetAllAsync();
        //get by id
        Task<TEntity?> GetByIdAsync(TKey id);
        //add
        Task AddAsync(TEntity entity);
        //update
        void Update(TEntity entity);
        //delete
        void Delete(TEntity entity);
    }
}
