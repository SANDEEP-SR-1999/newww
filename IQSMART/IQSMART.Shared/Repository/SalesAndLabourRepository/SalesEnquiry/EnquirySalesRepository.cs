using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesEnquiry;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.SalesEnquiry
{
    public class EnquirySalesRepository : Repository<EnquirySales>, IEnquirySalesRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public EnquirySalesRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

    }

}
