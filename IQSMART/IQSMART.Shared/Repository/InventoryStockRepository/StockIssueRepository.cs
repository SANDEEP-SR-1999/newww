using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Inventory_Stock_;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.InventoryStockRepository
{
    public class StockIssueRepository : Repository<StockIssue>, IStockIssueRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;

        public StockIssueRepository(ApplicationDbContext db, ILoggingService loggingService)
            : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
        }
    }
}
