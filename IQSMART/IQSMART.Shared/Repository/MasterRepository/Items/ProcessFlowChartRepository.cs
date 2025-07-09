using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.Items
{
    public class ProcessFlowChartRepository : Repository<ProcessFlowChart>, IProcessFlowChartRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ProcessFlowChartRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
        public override async Task<ProcessFlowChart> UpdateAsync(ProcessFlowChart obj)
        {
            try
            {
                var existing = await _db.ProcessFlowChart
                    .AsNoTracking()
                    .Include(c => c.Item)
                    .Include(c => c.Process)
                    .Include(c => c.RawMaterial)
                    .Include(c => c.Machine)
                    .Include(c => c.Vendor)
                    .Include(c => c.Grouping)
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (existing == null)
                    return new ProcessFlowChart();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.SlNo), existing.SlNo, obj.SlNo);
                LogIfChanged("ProcessName", existing.Process?.ProcessName, obj.Process?.ProcessName);
                LogIfChanged(nameof(existing.RmWt), existing.RmWt, obj.RmWt);
                LogIfChanged(nameof(existing.CompWt), existing.CompWt, obj.CompWt);
                LogIfChanged(nameof(existing.ScrapWt), existing.ScrapWt, obj.ScrapWt);
                LogIfChanged("RawMaterial", existing.RawMaterial?.Materials, obj.RawMaterial?.Materials);
                LogIfChanged(nameof(existing.Rate), existing.Rate, obj.Rate);
                LogIfChanged(nameof(existing.Program), existing.Program, obj.Program);
                LogIfChanged(nameof(existing.Remarks), existing.Remarks, obj.Remarks);
                LogIfChanged(nameof(existing.CycleTime), existing.CycleTime, obj.CycleTime);
                LogIfChanged(nameof(existing.SettingTime), existing.SettingTime, obj.SettingTime);
                LogIfChanged(nameof(existing.Inspection), existing.Inspection, obj.Inspection);
                LogIfChanged(nameof(existing.BOM), existing.BOM, obj.BOM);
                LogIfChanged(nameof(existing.ProcessSkip), existing.ProcessSkip, obj.ProcessSkip);
                LogIfChanged("MachineName", existing.Machine?.MachineName, obj.Machine?.MachineName);
                LogIfChanged("VendorName", existing.Vendor?.VendorName, obj.Vendor?.VendorName);
                LogIfChanged(nameof(existing.ScrapEndBit), existing.ScrapEndBit, obj.ScrapEndBit);
                LogIfChanged("FRCNo", existing.Grouping?.FRCNo, obj.Grouping?.FRCNo);


                if (changes.Length == 0)
                    return existing; // No changes, return original

                var tracked = await _db.ProcessFlowChart.FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (tracked != null)
                {
                    tracked.SlNo = obj.SlNo;
                    tracked.ItemId = obj.ItemId;
                    tracked.ProcId = obj.ProcId;
                    tracked.RmWt = obj.RmWt;
                    tracked.CompWt = obj.CompWt;
                    tracked.ScrapWt = obj.ScrapWt;
                    tracked.ScrapEndBit = obj.ScrapEndBit;
                    tracked.MachId = obj.MachId;
                    tracked.VendorCode = obj.VendorCode;
                    tracked.Remarks = obj.Remarks;
                    tracked.Rate = obj.Rate;
                    tracked.Program = obj.Program;
                    tracked.CycleTime = obj.CycleTime;
                    tracked.SettingTime = obj.SettingTime;
                    tracked.BOM = obj.BOM;
                    tracked.Inspection = obj.Inspection;
                    tracked.ProcessSkip = obj.ProcessSkip;
                    tracked.FRCId = obj.FRCId;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Process Flow Chart",
                        action: "Process Flow Chart Updated",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return new ProcessFlowChart();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in {nameof(UpdateAsync)} (ProcessFlowChart)");
                return new ProcessFlowChart();
            }
        }
    }
}
