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
    public class StockIssueTrackRepository :Repository<StockIssueTrack>, IStockIssueTrackRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;


        public StockIssueTrackRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }



    }
}
