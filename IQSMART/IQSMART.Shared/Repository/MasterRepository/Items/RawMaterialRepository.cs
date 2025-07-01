using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class RawMaterialRepository : Repository<RawMaterial>, IRawMaterialRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public RawMaterialRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<RawMaterial> UpdateAsync(RawMaterial obj)
        {
            try
            {
                var existing = await _db.RawMaterial
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.RMId == obj.RMId);

                if (existing == null)
                    return new RawMaterial();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.Materials), existing.Materials, obj.Materials);
                LogIfChanged(nameof(existing.Grade), existing.Grade, obj.Grade);
                LogIfChanged(nameof(existing.Specification), existing.Specification, obj.Specification);
                LogIfChanged(nameof(existing.Density), existing.Density, obj.Density);

                if (changes.Length > 0)
                {
                    var trackedEntity = await _db.RawMaterial.FirstOrDefaultAsync(c => c.RMId == obj.RMId);

                    if (trackedEntity != null)
                    {
                        trackedEntity.Materials = obj.Materials;
                        trackedEntity.Grade = obj.Grade;
                        trackedEntity.Specification = obj.Specification;
                        trackedEntity.Density = obj.Density;

                        trackedEntity.ModifiedBy = obj.ModifiedBy;
                        trackedEntity.ModifiedDate = DateTime.Now;

                        await _db.SaveChangesAsync();

                        await _loggingService.LogUserAction(
                            UserName: await _currentUserService.GetUsernameAsync(),
                            Machine: _currentUserService.MachineName,
                            IP_Address: _currentUserService.IpAddress,
                            screen: "Raw Material Master",
                            action: "RawMaterial data modified",
                            additionalInfo: changes.ToString()
                        );

                        return trackedEntity;
                    }
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in UpdateAsync(RawMaterial obj)");
                return new RawMaterial();
            }
        }
    }
}
