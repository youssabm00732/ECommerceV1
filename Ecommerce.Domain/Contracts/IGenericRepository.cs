using Ecommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Contracts
{
    public interface IGenericRepository<TEntity , Tkey> where TEntity : BaseEntity<Tkey>
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<TEntity?> GetByIdAsync(Tkey id, CancellationToken ct=default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct =default); // ht3rd list of Proudcts aw ay 7aga tany ll end-user
    }
}
