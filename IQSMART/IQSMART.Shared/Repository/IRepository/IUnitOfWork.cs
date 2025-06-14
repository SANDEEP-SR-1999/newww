using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        ICategoryRepository Categories { get; }
        IUOMRepository UOMs { get; }
        IStateRepository States { get; }
        ICurrencyRepository Currencyis { get; }
        Task<int> SaveAsync();
    }


}
