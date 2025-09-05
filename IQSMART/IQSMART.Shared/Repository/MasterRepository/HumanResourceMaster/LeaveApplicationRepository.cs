using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace IQSMART.Shared.Repository.MasterRepository.HumanResourceMaster
{
    public class LeaveApplicationRepository : Repository<LeaveApplication>, ILeaveApplicationRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public LeaveApplicationRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
                  : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<IEnumerable<LeaveApplication>> GetAllAsync(bool AsNoTracking = false)
        {
            return await _db.LeaveApplication
                .AsNoTracking()
                .Include(i => i.Staff)
                .Include(i => i.LeaveType)
                .ToListAsync();
        }

        public async Task<List<LeaveApplication>> GetPendingAsync()
        {
            return await _db.LeaveApplication
                 .Include(l => l.Staff)
                 .Include(l => l.LeaveType)
                 .Where(l => l.LeaveStatus == "Pending" && !l.Authorized)
                 .ToListAsync();

        }

        public async Task<string> GenerateLeaveApplicationNoAsync()
        {
            var today = DateTime.Now;
            int startYear = today.Month >= 4 ? today.Year : today.Year - 1;
            string financialYear = $"{startYear % 100:D2}-{(startYear + 1) % 100:D2}";

            var lastRecord = await _db.LeaveApplication
                .Where(l => l.LeaveApplicationNo.EndsWith(financialYear))
                .OrderByDescending(l => l.LeaveAppID)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastRecord != null)
            {
                var numberPart = lastRecord.LeaveApplicationNo?.Split('/')[0];
                if (int.TryParse(numberPart, out int num))
                {
                    nextNumber = num + 1;
                }
            }

            return $"{nextNumber}/{financialYear}";
        }


        public override async Task<LeaveApplication> UpdateAsync(LeaveApplication obj)
        {
            var existing = await _db.LeaveApplication.FirstOrDefaultAsync(a => a.LeaveAppID == obj.LeaveAppID);
            if (existing != null)
            {
                existing.LeaveApplicationNo = obj.LeaveApplicationNo;
                existing.LeaveAppID = obj.LeaveAppID;
                existing.EmployeeID = obj.EmployeeID;
                existing.LeaveTypeId = obj.LeaveTypeId;
                existing.FromDate = obj.FromDate;
                existing.ToDate = obj.ToDate;
                existing.TotalDays = obj.TotalDays;
                existing.Reason = obj.Reason;
                // existing.Status = obj.Status;
                existing.AppliedDate = obj.AppliedDate;
                existing.ApprovedBy = obj.ApprovedBy;
                existing.ApprovalDate = obj.ApprovalDate;
                existing.CreatedBy = obj.CreatedBy;
                existing.CreatedDate = obj.CreatedDate;
                existing.ModifiedBy = obj.ModifiedBy;
                existing.ModifiedDate = obj.ModifiedDate;

                return existing;
            }
            return new LeaveApplication();
        }
    }

}
