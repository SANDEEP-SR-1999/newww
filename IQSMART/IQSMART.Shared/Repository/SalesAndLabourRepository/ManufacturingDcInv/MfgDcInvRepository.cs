using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.SalesDcndInvoice;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IManufacturingDcInv;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesPoRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.ManufacturingDcInv
{
    public class MfgDcInvRepository : Repository<MfgDcInv>, IMfgDcInvRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public MfgDcInvRepository(ApplicationDbContext db, ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<string> GetLastDcNoAsync(string prefix)
        {
            var lastNumberStr = await _db.MfgDcInv
                .FromSqlRaw(@"
                SELECT TOP 1 * 
                FROM MfgDc WITH (UPDLOCK, ROWLOCK) 
                WHERE Prefix = {0} 
                ORDER BY TRY_CAST(DcNo AS INT) DESC", prefix)
                .Select(d => d.DcNo)
                .FirstOrDefaultAsync();

            return lastNumberStr ?? "0";
        }


        public async Task<IEnumerable<MfgDcInv>> GetAllWithItemsAsync()
        {
            try
            {
                return await _db.MfgDcInv
                        .Include(d => d.Customer)
                        .Include(d => d.MfgDcSub)
                        .ToListAsync();

            }
            catch (Exception Ex)
            {

                throw;
            }

        }

    }
}
