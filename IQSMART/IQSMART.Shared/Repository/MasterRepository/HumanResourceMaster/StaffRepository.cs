using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.HumanResourceMaster
{
    public class StaffRepository : Repository<Staff>, IStaffRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public StaffRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
           : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<Staff?> GetFullAsync(int id)
        {
            return await _db.Staff
                .Include(s => s.EducationHistory)
                .Include(s => s.FamilyMembers)
                .Include(s => s.EmergencyContacts)
                .FirstOrDefaultAsync(s => s.StaffID == id);
        }

        public async Task<IEnumerable<Staff>> GetAllIncludingAsync(params Expression<Func<Staff, object>>[] includes)
        {
            IQueryable<Staff> query = _db.Staff;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.ToListAsync();
        }
        public async Task<Staff> SaveAsync(Staff obj)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var existing = await _db.Staff
                    .Include(s => s.EducationHistory)
                    .Include(s => s.FamilyMembers)
                    .Include(s => s.EmergencyContacts)
                    .FirstOrDefaultAsync(s => s.StaffID == obj.StaffID);

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                if (existing == null)
                {
                    foreach (var edu in obj.EducationHistory ?? []) edu.Slno = 0;
                    foreach (var fam in obj.FamilyMembers ?? []) fam.Slno = 0;
                    foreach (var em in obj.EmergencyContacts ?? []) em.SlNo = 0;

                    await _db.Staff.AddAsync(obj);
                    await _db.SaveChangesAsync();
                    await transaction.CommitAsync();

                    // Log new creation
                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Staff",
                        action: $"New staff created: {obj.StaffName}",
                        additionalInfo: $"StaffID: {obj.StaffID}, Name: {obj.StaffName}"
                    );

                    return obj;
                }
                else
                {
                    LogIfChanged(nameof(existing.StaffID), existing.StaffID, obj.StaffID);
                    LogIfChanged(nameof(existing.BioMetricId), existing.BioMetricId, obj.BioMetricId);
                    LogIfChanged(nameof(existing.StaffName), existing.StaffName, obj.StaffName);
                    LogIfChanged(nameof(existing.PhoneNo), existing.PhoneNo, obj.PhoneNo);
                    LogIfChanged(nameof(existing.Email), existing.Email, obj.Email);
                    LogIfChanged(nameof(existing.Gender), existing.Gender, obj.Gender);
                    LogIfChanged(nameof(existing.Department), existing.Department, obj.Department);
                    LogIfChanged(nameof(existing.Designation), existing.Designation, obj.Designation);
                    LogIfChanged(nameof(existing.Status), existing.Status, obj.Status);
                    LogIfChanged(nameof(existing.BloodGroup), existing.BloodGroup, obj.BloodGroup);
                    LogIfChanged(nameof(existing.DOJ), existing.DOJ, obj.DOJ);
                    LogIfChanged(nameof(existing.DOB), existing.DOB, obj.DOB);
                    LogIfChanged(nameof(existing.PermanentAddress), existing.PermanentAddress, obj.PermanentAddress);
                    LogIfChanged(nameof(existing.PresentAddress), existing.PresentAddress, obj.PresentAddress);
                    LogIfChanged(nameof(existing.Reporting), existing.Reporting, obj.Reporting);
                    LogIfChanged(nameof(existing.Critieria), existing.Critieria, obj.Critieria);
                    LogIfChanged(nameof(existing.TotalExp), existing.TotalExp, obj.TotalExp);
                    LogIfChanged(nameof(existing.ReleventExp), existing.ReleventExp, obj.ReleventExp);
                    LogIfChanged(nameof(existing.BankName), existing.BankName, obj.BankName);
                    LogIfChanged(nameof(existing.BankAddress), existing.BankAddress, obj.BankAddress);
                    LogIfChanged(nameof(existing.IFSC), existing.IFSC, obj.IFSC);
                    LogIfChanged(nameof(existing.BankState), existing.BankState, obj.BankState);
                    LogIfChanged(nameof(existing.OtCount), existing.OtCount, obj.OtCount);
                    LogIfChanged(nameof(existing.OtherDetails), existing.OtherDetails, obj.OtherDetails);
                    LogIfChanged(nameof(existing.PAN), existing.PAN, obj.PAN);
                    LogIfChanged(nameof(existing.Aadhaar), existing.Aadhaar, obj.Aadhaar);
                    LogIfChanged(nameof(existing.ESICodeNo), existing.ESICodeNo, obj.ESICodeNo);
                    LogIfChanged(nameof(existing.PFCodeNo), existing.PFCodeNo, obj.PFCodeNo);
                    LogIfChanged(nameof(existing.UANNo), existing.UANNo, obj.UANNo);
                    LogIfChanged(nameof(existing.WorkingHrs), existing.WorkingHrs, obj.WorkingHrs);
                    LogIfChanged(nameof(existing.GraceHrs), existing.GraceHrs, obj.GraceHrs);
                    LogIfChanged(nameof(existing.CreatedBy), existing.CreatedBy, obj.CreatedBy);
                    LogIfChanged(nameof(existing.CreatedDate), existing.CreatedDate, obj.CreatedDate);
                    LogIfChanged(nameof(existing.ModifiedBy), existing.ModifiedBy, obj.ModifiedBy);
                    LogIfChanged(nameof(existing.ModifiedDate), existing.ModifiedDate, obj.ModifiedDate);

                    _db.Entry(existing).CurrentValues.SetValues(obj);

                    var existingEdu = existing.EducationHistory.ToList();
                    var incomingEdu = obj.EducationHistory ?? [];

                    var eduToDelete = existingEdu.Where(e => !incomingEdu.Any(i => i.Slno == e.Slno)).ToList();
                    _db.StaffEducation.RemoveRange(eduToDelete);

                    foreach (var edu in incomingEdu)
                    {
                        edu.StaffID = existing.StaffID;
                        var match = existingEdu.FirstOrDefault(e => e.Slno == edu.Slno);
                        if (match != null)
                            _db.Entry(match).CurrentValues.SetValues(edu);
                        else
                        {
                            edu.Slno = 0;
                            _db.StaffEducation.Add(edu);
                        }
                    }

                    // ===== Family Members =====
                    var existingFam = existing.FamilyMembers.ToList();
                    var incomingFam = obj.FamilyMembers ?? [];

                    var famToDelete = existingFam.Where(e => !incomingFam.Any(i => i.Slno == e.Slno)).ToList();
                    _db.StaffFamilyDetails.RemoveRange(famToDelete);

                    foreach (var fam in incomingFam)
                    {
                        fam.StaffID = existing.StaffID;
                        var match = existingFam.FirstOrDefault(e => e.Slno == fam.Slno);
                        if (match != null)
                            _db.Entry(match).CurrentValues.SetValues(fam);
                        else
                        {
                            fam.Slno = 0;
                            _db.StaffFamilyDetails.Add(fam);
                        }
                    }

                    // ===== Emergency Contacts =====
                    var existingEmg = existing.EmergencyContacts.ToList();
                    var incomingEmg = obj.EmergencyContacts ?? [];

                    var emgToDelete = existingEmg.Where(e => !incomingEmg.Any(i => i.SlNo == e.SlNo)).ToList();
                    _db.StaffEmergency.RemoveRange(emgToDelete);

                    foreach (var em in incomingEmg)
                    {
                        em.StaffID = existing.StaffID;
                        var match = existingEmg.FirstOrDefault(e => e.SlNo == em.SlNo);
                        if (match != null)
                            _db.Entry(match).CurrentValues.SetValues(em);
                        else
                        {
                            em.SlNo = 0;
                            _db.StaffEmergency.Add(em);
                        }
                    }

                    await _db.SaveChangesAsync();
                    await transaction.CommitAsync();

                    if (changes.Length > 0)
                    {
                        await _loggingService.LogUserAction(
                            UserName: await _currentUserService.GetUsernameAsync(),
                            Machine: _currentUserService.MachineName,
                            IP_Address: _currentUserService.IpAddress,
                            screen: "Staff",
                            action: $"Staff updated: {obj.StaffName}",
                            additionalInfo: changes.ToString()
                        );
                    }

                    return obj;
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "Error in StaffRepository.SaveAsync");
                return new Staff();
            }
        }

    }
}
