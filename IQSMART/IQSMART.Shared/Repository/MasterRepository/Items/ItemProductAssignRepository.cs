using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class ItemProductAssignRepository : Repository<ItemProductAssign>, IItemProductAssignRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ItemProductAssignRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<ItemProductAssign> UpdateAsync(ItemProductAssign obj)
        {
            try
            {
                var existing = await _db.ItemProductAssign
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (existing == null)
                    return new ItemProductAssign();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.ItemId), existing.ItemId, obj.ItemId);
                LogIfChanged(nameof(existing.ProuctName), existing.ProuctName, obj.ProuctName);
                LogIfChanged(nameof(existing.CustId), existing.CustId, obj.CustId);
                LogIfChanged(nameof(existing.Description), existing.Description, obj.Description);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.ItemProductAssign.FirstOrDefaultAsync(c => c.Id == obj.Id);
                if (tracked != null)
                {
                    tracked.ItemId = obj.ItemId;
                    tracked.ProuctName = obj.ProuctName;
                    tracked.CustId = obj.CustId;
                    tracked.Description = obj.Description;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Item Product Assign",
                        action: "Updated",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemProductAssignRepository.UpdateAsync");
                return new ItemProductAssign();
            }
        }
    }
}
