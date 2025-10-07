using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Inventory_Stock_.StoreTransferNote;
using IQSMART.Shared.Repository.IRepository.IInventory_Stock_Repository.IStockAddRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.Inventory_Stock_Repository.StockAddRepository
{
    public class SCNGenSubRepository : Repository<SCNGenSub>, ISCNGenSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;

        public SCNGenSubRepository(ApplicationDbContext db, ILoggingService loggingService)
            : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
        }

    }
}
