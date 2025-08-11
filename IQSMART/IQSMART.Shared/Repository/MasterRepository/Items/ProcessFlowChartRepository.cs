using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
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
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
        public override async Task<ProcessFlowChart> UpdateAsync(ProcessFlowChart obj)
        {
            try
            {
                var tracked = await _db.ProcessFlowChart
                    .Include(c => c.Item)
                    .Include(c => c.Process)
                    .Include(c => c.RawMaterial)
                    .Include(c => c.Machine)
                    .Include(c => c.Vendor)
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (tracked == null)
                    return new ProcessFlowChart();

                var originalValues = _db.Entry(tracked).OriginalValues.Clone();
                var changes = new StringBuilder();

                // Track navigation property values before update
                var oldProcessName = tracked.Process?.ProcessName ?? "N/A";
                var oldRawMaterial = tracked.RawMaterial?.Materials ?? "N/A";
                var oldMachineName = tracked.Machine?.MachineName ?? "N/A";
                var oldVendorName = tracked.Vendor?.VendorName ?? "N/A";

                // Apply new values
                _db.Entry(tracked).CurrentValues.SetValues(obj);

                // Compare scalar properties
                foreach (var prop in _db.Entry(tracked).Properties)
                {
                    var oldVal = originalValues[prop.Metadata.Name]?.ToString() ?? "null";
                    var newVal = prop.CurrentValue?.ToString() ?? "null";

                    if (oldVal != newVal)
                        changes.AppendLine($"{prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                }

                var newProcess = await _db.Process.FirstOrDefaultAsync(p => p.ProcessId == obj.ProcId);

                RawMaterial? newRawMaterial = null;
                if (obj.ScrapEndBit.HasValue)
                {
                    newRawMaterial = await _db.RawMaterial
                        .FirstOrDefaultAsync(r => r.RMId == obj.ScrapEndBit.Value);
                }

                var newMachine = await _db.Machine.FirstOrDefaultAsync(m => m.MachineId == obj.MachId);
                var newVendor = await _db.Vendor.FirstOrDefaultAsync(v => v.VendorCode == obj.VendorCode);

                // Extract names safely
                var newProcessName = newProcess?.ProcessName ?? "N/A";
                var newRawMaterialName = newRawMaterial?.Materials ?? "N/A";
                var newMachineName = newMachine?.MachineName ?? "N/A";
                var newVendorName = newVendor?.VendorName ?? "N/A";

                // Log related name changes
                if (oldProcessName != newProcessName)
                    changes.AppendLine($"ProcessName: '{oldProcessName}' → '{newProcessName}'");

                if (oldRawMaterial != newRawMaterialName)
                    changes.AppendLine($"RawMaterial: '{oldRawMaterial}' → '{newRawMaterialName}'");

                if (oldMachineName != newMachineName)
                    changes.AppendLine($"MachineName: '{oldMachineName}' → '{newMachineName}'");

                if (oldVendorName != newVendorName)
                    changes.AppendLine($"VendorName: '{oldVendorName}' → '{newVendorName}'");

                if (changes.Length == 0)
                    return tracked; // No changes detected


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
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in {nameof(UpdateAsync)} (ProcessFlowChart)");
                return new ProcessFlowChart();
            }
        }

    }
}
