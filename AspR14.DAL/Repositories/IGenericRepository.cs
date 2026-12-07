using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AspR14.DAL.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> CreateAsync(T request);

        Task<List<T>> GetAllAsync(Expression<Func<T ,bool>>? filter= null , string[]? includes = null);
        Task<T> GetOne(Expression<Func<T ,bool>> filter, string[]? includes=null);
        Task<bool> UpdateAsync(T request);
        IQueryable<T> GetQueryable(
        Expression<Func<T, bool>>? filter = null,
        string[]? includes = null);
        void Delete(T request);
    }
}