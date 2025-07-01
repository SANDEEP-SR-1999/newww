using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class GroupingRepository : Repository<Grouping>, IGroupingRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public GroupingRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService
        ) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<(string Prefix, string FRCNo)> GetInitialPrefixAndFRCNoAsync()
        {
            var lastRecord = await _db.Grouping
                .OrderByDescending(g => g.ID)
                .FirstOrDefaultAsync();

            if (lastRecord != null)
            {
                if (int.TryParse(lastRecord.FRCNo, out int currentNo))
                {
                    return (lastRecord.Prefix, (currentNo + 1).ToString("D3"));
                }
                else
                {
                    return (lastRecord.Prefix, "001");
                }
            }
            return ("F-RC", "001");
        }

        public override async Task<Grouping> UpdateAsync(Grouping obj)
        {
            try
            {
                var existing = await _db.Grouping
                    .AsNoTracking()
                    .FirstOrDefaultAsync(g => g.ID == obj.ID);

                if (existing == null)
                    return new Grouping();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string name, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{name}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.FRCNo), existing.FRCNo, obj.FRCNo);
                LogIfChanged(nameof(existing.Prefix), existing.Prefix, obj.Prefix);
                LogIfChanged(nameof(existing.LeadTime), existing.LeadTime, obj.LeadTime);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.Grouping.FirstOrDefaultAsync(g => g.ID == obj.ID);
                if (tracked != null)
                {
                    tracked.FRCNo = obj.FRCNo;
                    tracked.Prefix = obj.Prefix;
                    tracked.LeadTime = obj.LeadTime;

                    // Preserve created values
                    tracked.CreatedBy = obj.CreatedBy ?? tracked.CreatedBy;
                    tracked.CreatedDate = obj.CreatedDate ?? tracked.CreatedDate;

                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Grouping Master",
                        action: "Grouping data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GroupingRepository.UpdateAsync");
                return new Grouping();
            }
        }
    }
}
