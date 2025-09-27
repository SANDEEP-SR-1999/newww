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
    internal class MfgDcInvSubRepository : Repository<MfgDcInvSub>, IMfgDcInvSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public MfgDcInvSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }


        public async Task<List<MfgDcInvSub>> GetMfgSubDataByDcId(int dcinvId)
        {
            return await _db.MfgDcInvSub
                .Where(s => s.DcInvId == dcinvId)
                .ToListAsync();
        }
    }
}
