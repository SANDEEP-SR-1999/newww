using DocumentFormat.OpenXml.InkML;
using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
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
    public class AssemblyRepository : Repository<AssmblyDef>, IAssemblyRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public AssemblyRepository(
         ApplicationDbContext db,
         ILoggingService loggingService,
         CurrentUserService currentUserService) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<bool> ExistsAsync(int assemblyId, int itemId)
        {
            return await _db.AssmblyDef
                .AnyAsync(x => x.AssmblyID == assemblyId && x.ItemId == itemId);
        }

        public async Task<int> GetNextSlNoAsync(int assemblyId)
        {
            int? maxSlNo = await _db.AssmblyDef
                .Where(x => x.AssmblyID == assemblyId)
                .MaxAsync(x => (int?)x.SlNo);

            return (maxSlNo ?? 0) + 1;
        }


        public override async Task<IEnumerable<AssmblyDef>> GetAllAsync(bool asNoTracking = false)
        {
            return await _db.AssmblyDef
                .AsNoTracking()
                .Include(a => a.AssemblyItem)
                .Include(a => a.PartItem)
                .Include(a => a.Process)
                .ToListAsync();
        }


        public async Task<AssmblyDef?> GetByAssmblyIdAsync(int assmblyId)
        {
            return await _db.AssmblyDef
                .FirstOrDefaultAsync(x => x.AssmblyID == assmblyId);
        }

        public override async Task<AssmblyDef> UpdateAsync(AssmblyDef obj)
        {
            try
            {
                var existing = await _db.AssmblyDef
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (existing == null)
                    return new AssmblyDef();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.AssmblyID), existing.AssmblyID, obj.AssmblyID);
                LogIfChanged(nameof(existing.ItemId), existing.ItemId, obj.ItemId);
                LogIfChanged(nameof(existing.UtilQty), existing.UtilQty, obj.UtilQty);
                LogIfChanged(nameof(existing.SlNo), existing.SlNo, obj.SlNo);
                LogIfChanged(nameof(existing.CostCentreID), existing.CostCentreID, obj.CostCentreID);
                LogIfChanged(nameof(existing.BalQty), existing.BalQty, obj.BalQty);
                LogIfChanged(nameof(existing.Cancel), existing.Cancel, obj.Cancel);
                LogIfChanged(nameof(existing.ProcessId), existing.ProcessId, obj.ProcessId);
                LogIfChanged(nameof(existing.Stock), existing.Stock, obj.Stock);
                LogIfChanged(nameof(existing.PR), existing.PR, obj.PR);
                LogIfChanged(nameof(existing.SubConPR), existing.SubConPR, obj.SubConPR);
                LogIfChanged(nameof(existing.Completed), existing.Completed, obj.Completed);

                if (changes.Length == 0)
                    return existing; // No changes

                var tracked = await _db.AssmblyDef
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (tracked != null)
                {
                    tracked.AssmblyID = obj.AssmblyID;
                    tracked.ItemId = obj.ItemId;
                    tracked.UtilQty = obj.UtilQty;
                    tracked.SlNo = obj.SlNo;
                    tracked.CostCentreID = obj.CostCentreID;
                    tracked.BalQty = obj.BalQty;
                    tracked.Cancel = obj.Cancel;
                    tracked.ProcessId = obj.ProcessId;
                    tracked.Stock = obj.Stock;
                    tracked.PR = obj.PR;
                    tracked.SubConPR = obj.SubConPR;
                    tracked.Completed = obj.Completed;
                    tracked.ModifiedDate = DateTime.Now;
                    tracked.ModifiedBy = await _currentUserService.GetUsernameAsync();

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: tracked.ModifiedBy,
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "BOM Master",
                        action: "BOM data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return new AssmblyDef();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in {nameof(UpdateAsync)} (BOM)");
                return new AssmblyDef();
            }
        }

    }
}