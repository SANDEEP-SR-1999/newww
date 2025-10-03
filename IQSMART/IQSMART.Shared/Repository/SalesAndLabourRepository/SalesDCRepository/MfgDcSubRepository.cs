using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.SalesDC;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesDCRepoditory;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesPoRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.SalesDCRepository
{
    public class MfgDcSubRepository : Repository<MfgDcSub>, IMfgDcSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public MfgDcSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }


        public async Task<List<MfgDcSub>> GetMfgSubDataByDcId(int dcId)
        {
            return await _db.MfgDcSub
                .Where(s => s.DcId == dcId)
                .ToListAsync();
        }
    }
}
