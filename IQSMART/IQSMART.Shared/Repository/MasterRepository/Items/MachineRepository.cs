using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class MachineRepository : Repository<Machine>, IMachineRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public MachineRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService
        ) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<Machine> UpdateAsync(Machine obj)
        {
            try
            {
                var existing = await _db.Machine
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.MachineId == obj.MachineId);

                if (existing == null)
                    return new Machine();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propertyName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.MachineName), existing.MachineName, obj.MachineName);
                LogIfChanged(nameof(existing.MachineCapacity), existing.MachineCapacity, obj.MachineCapacity);
                LogIfChanged(nameof(existing.MachineModel), existing.MachineModel, obj.MachineModel);
                LogIfChanged(nameof(existing.MachineAccuracy), existing.MachineAccuracy, obj.MachineAccuracy);
                LogIfChanged(nameof(existing.OtherDetails), existing.OtherDetails, obj.OtherDetails);
                LogIfChanged(nameof(existing.MachineHrRate), existing.MachineHrRate, obj.MachineHrRate);
                LogIfChanged(nameof(existing.SerialNo), existing.SerialNo, obj.SerialNo);
                LogIfChanged(nameof(existing.Identification), existing.Identification, obj.Identification);
                LogIfChanged(nameof(existing.Location), existing.Location, obj.Location);
                LogIfChanged(nameof(existing.Make), existing.Make, obj.Make);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.Machine.FirstOrDefaultAsync(m => m.MachineId == obj.MachineId);
                if (tracked != null)
                {
                    tracked.MachineName = obj.MachineName;
                    tracked.MachineCapacity = obj.MachineCapacity;
                    tracked.MachineModel = obj.MachineModel;
                    tracked.MachineAccuracy = obj.MachineAccuracy;
                    tracked.OtherDetails = obj.OtherDetails;
                    tracked.MachineHrRate = obj.MachineHrRate;
                    tracked.SerialNo = obj.SerialNo;
                    tracked.Identification = obj.Identification;
                    tracked.Location = obj.Location;
                    tracked.Make = obj.Make;

                    // Preserve creation info
                    tracked.CreatedBy = obj.CreatedBy ?? tracked.CreatedBy;
                    tracked.CreatedDate = obj.CreatedDate ?? tracked.CreatedDate;

                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Machine Master",
                        action: "Machine data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in MachineRepository.UpdateAsync");
                return new Machine();
            }
        }
    }
}
