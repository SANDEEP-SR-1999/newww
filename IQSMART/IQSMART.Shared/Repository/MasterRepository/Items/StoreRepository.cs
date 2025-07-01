using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class StoreRepository : Repository<Store>, IStoreRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public StoreRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<Store> UpdateAsync(Store obj)
        {
            try
            {
                var existing = await _db.Stores
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StoreId == obj.StoreId);

                if (existing == null)
                    return new Store();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.StoreName), existing.StoreName, obj.StoreName);
                LogIfChanged(nameof(existing.StoreDesc), existing.StoreDesc, obj.StoreDesc);
                LogIfChanged(nameof(existing.CanIssue), existing.CanIssue, obj.CanIssue);
                LogIfChanged(nameof(existing.CanAdd), existing.CanAdd, obj.CanAdd);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.Stores.FirstOrDefaultAsync(s => s.StoreId == obj.StoreId);
                if (tracked != null)
                {
                    tracked.StoreName = obj.StoreName;
                    tracked.StoreDesc = obj.StoreDesc;
                    tracked.CanIssue = obj.CanIssue;
                    tracked.CanAdd = obj.CanAdd;

                    // Retain original creation values if null passed
                    tracked.CreatedBy = obj.CreatedBy ?? tracked.CreatedBy;
                    tracked.CreatedDate = obj.CreatedDate ?? tracked.CreatedDate;

                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Store Master",
                        action: "Store data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in StoreRepository.UpdateAsync");
                return new Store();
            }
        }
    }
}
