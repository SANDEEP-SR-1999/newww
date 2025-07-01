using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class ProcessRepository : Repository<Process>, IProcessRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ProcessRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService
        ) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<Process> UpdateAsync(Process obj)
        {
            try
            {
                var existing = await _db.Process
                    .AsNoTracking()
                    .FirstOrDefaultAsync(f => f.ProcessId == obj.ProcessId);

                if (existing == null)
                    return new Process();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.ProcessName), existing.ProcessName, obj.ProcessName);
                LogIfChanged(nameof(existing.HrlyRate), existing.HrlyRate, obj.HrlyRate);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.Process.FirstOrDefaultAsync(f => f.ProcessId == obj.ProcessId);
                if (tracked != null)
                {
                    tracked.ProcessName = obj.ProcessName;
                    tracked.HrlyRate = obj.HrlyRate;

                    // Keep original creation info if not changed
                    tracked.CreatedBy = obj.CreatedBy ?? tracked.CreatedBy;
                    tracked.CreatedDate = obj.CreatedDate ?? tracked.CreatedDate;

                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Process Master",
                        action: "Process data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ProcessRepository.UpdateAsync");
                return new Process();
            }
        }
    }
}
