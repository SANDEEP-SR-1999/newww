using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccountsRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings;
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

        IUserRightsRepository UserRights { get; }
        ICategoryRepository Categories { get; }
        IUOMRepository UOMs { get; }
        IStateRepository States { get; }
        ICurrencyRepository Currencyis { get; }
        IScreenRepository Screens { get; }
        IStoreRepository Stores { get; }
        IRawMaterialRepository RawMaterial { get; }
        IFactorRepository Factors { get; }
        IProcessRepository Processes { get; }
        IMachineRepository Machines { get; }
        IGroupingRepository Groupings { get; }
        IGroupingSubRepository GroupingSubs { get; }
        IItemRepository ItemRepositories { get; }
        IHSNMasterRepository HSNMasters { get; }
        ICustomerRepository Customers { get; }
        ICustomerIndirectRepository CustomerIndirects { get; }
        IContactPersonRepository ContactPersons { get; }
        IItemProductAssignRepository ItemProductAssigns { get; }
        IScreenManagementRepository ScreenManagements { get; }
        IExpenseRepository Expenses { get; }
        IVendorRepository Vendors { get; }
        Task<int> SaveAsync();
    }


}
