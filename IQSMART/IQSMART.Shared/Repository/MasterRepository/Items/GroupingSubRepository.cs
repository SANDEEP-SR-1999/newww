using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class GroupingSubRepository : Repository<GroupingSub>, IGroupingSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public GroupingSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService
        ) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<GroupingSub> UpdateAsync(GroupingSub obj)
        {
            try
            {
                var existing = await _db.GroupingSub
                    .Include(g => g.Factor)
                    .Include(g => g.Process)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(g => g.GroupingId == obj.GroupingId);

                if (existing == null)
                    return new GroupingSub();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string prop, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{prop}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.SlNo), existing.SlNo, obj.SlNo);

                LogIfChanged("Factor", existing.Factor?.Factors, obj.Factor?.Factors);
                LogIfChanged("Process", existing.Process?.ProcessName, obj.Process?.ProcessName);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.GroupingSub.FirstOrDefaultAsync(g => g.GroupingId == obj.GroupingId);
                if (tracked != null)
                {
                    tracked.SlNo = obj.SlNo;
                    tracked.Factors = obj.Factors;
                    tracked.Processid = obj.Processid;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Grouping Sub Master",
                        action: "Sub grouping modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GroupingSubRepository.UpdateAsync");
                return new GroupingSub();
            }
        }

        public async Task<List<ProcessFlowChart>> GetProcessFlowChartsByGroupingId(int groupingId)
        {
            var result = await (from gs in _db.GroupingSub
                                join p in _db.Process on gs.Processid equals p.ProcessId
                                where gs.GroupingId == groupingId
                                select new ProcessFlowChart
                                {
                                    ProcId = p.ProcessId,
                                    RmWt = 0,
                                    CompWt = 0,
                                    ScrapWt = 0,
                                    ScrapEndBit = null,
                                    MachId = null,
                                    VendorCode = null,
                                    Rate = 0,
                                    Program = string.Empty,
                                    CycleTime = 0,
                                    SettingTime = 0,
                                    BOM = false,
                                    Inspection = false,
                                    ProcessSkip = false,
                                    Remarks = string.Empty
                                }).ToListAsync();

            for (int i = 0; i < result.Count; i++)
            {
                result[i].SlNo = i + 1;
            }

            return result;
        }


    }
}
