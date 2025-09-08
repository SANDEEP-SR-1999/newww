using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class LeaveApplicationRepository : Repository<LeaveApplication>, ILeaveApplicationRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public LeaveApplicationRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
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
            try
            {
                var tracked = await _db.LeaveApplication
                    .FirstOrDefaultAsync(l => l.LeaveAppID == obj.LeaveAppID);

                if (tracked == null)
                    return new LeaveApplication();

                var entry = _db.Entry(tracked);
                var originalValues = entry.OriginalValues.Clone();

                // Apply new values from incoming object
                entry.CurrentValues.SetValues(obj);

                var changes = new StringBuilder();
                foreach (var prop in entry.Properties)
                {
                    if (prop.IsModified)
                    {
                        var oldVal = originalValues[prop.Metadata.Name]?.ToString() ?? "null";
                        var newVal = prop.CurrentValue?.ToString() ?? "null";

                        if (oldVal != newVal)
                            changes.AppendLine($"{prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                    }
                }

                if (changes.Length == 0)
                    return tracked; // No changes detected

                tracked.ModifiedDate = DateTime.UtcNow;
                tracked.ModifiedBy = await _currentUserService.GetUsernameAsync();

                await _loggingService.LogUserAction(
                    UserName: tracked.ModifiedBy,
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Leave Application",
                    action: "Leave Application modified",
                    additionalInfo: changes.ToString()
                );

                return tracked;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in {nameof(UpdateAsync)} (LeaveApplication)");
                return new LeaveApplication();
            }
        }
    }

}
