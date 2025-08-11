using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public override async Task<LeaveApplication> UpdateAsync(LeaveApplication obj)
        {
            var existing = await _db.LeaveApplication.FirstOrDefaultAsync(a => a.LeaveAppID == obj.LeaveAppID);
            if (existing != null)
            {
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
