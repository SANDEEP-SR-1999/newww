using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccountsRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.ICompany;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.Company
{
    public class CompanyRepository : Repository<Companydetails>, ICompanyRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public CompanyRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<Companydetails> UpdateAsync(Companydetails obj)
        {
            try
            {
                var existing = await _db.Company.AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CompanyId == obj.CompanyId);

                if (existing == null)
                    return new Companydetails();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                // Log changes
                LogIfChanged(nameof(existing.CompanyName), existing.CompanyName, obj.CompanyName);
                LogIfChanged(nameof(existing.CompanyCode), existing.CompanyCode, obj.CompanyCode);
                LogIfChanged(nameof(existing.BusinessType), existing.BusinessType, obj.BusinessType);
                LogIfChanged(nameof(existing.IndustryType), existing.IndustryType, obj.IndustryType);
                LogIfChanged(nameof(existing.RegisteredAddress), existing.RegisteredAddress, obj.RegisteredAddress);
                LogIfChanged(nameof(existing.BillingAddress), existing.BillingAddress, obj.BillingAddress);
                LogIfChanged(nameof(existing.ShippingAddress), existing.ShippingAddress, obj.ShippingAddress);
                LogIfChanged(nameof(existing.City), existing.City, obj.City);
                LogIfChanged(nameof(existing.State), existing.State, obj.State);
                LogIfChanged(nameof(existing.StateCode), existing.StateCode, obj.StateCode);
                LogIfChanged(nameof(existing.Country), existing.Country, obj.Country);
                LogIfChanged(nameof(existing.ZipCode), existing.ZipCode, obj.ZipCode);
                LogIfChanged(nameof(existing.PhoneNumber), existing.PhoneNumber, obj.PhoneNumber);
                LogIfChanged(nameof(existing.MobileNumber), existing.MobileNumber, obj.MobileNumber);
                LogIfChanged(nameof(existing.EmailId), existing.EmailId, obj.EmailId);
                LogIfChanged(nameof(existing.Website), existing.Website, obj.Website);
                LogIfChanged(nameof(existing.GSTIN), existing.GSTIN, obj.GSTIN);
                LogIfChanged(nameof(existing.PAN), existing.PAN, obj.PAN);
                LogIfChanged(nameof(existing.IECNumber), existing.IECNumber, obj.IECNumber);
                LogIfChanged(nameof(existing.IsEOURegistered), existing.IsEOURegistered, obj.IsEOURegistered);
                LogIfChanged(nameof(existing.EOUType), existing.EOUType, obj.EOUType);
                LogIfChanged(nameof(existing.LUTNumber), existing.LUTNumber, obj.LUTNumber);
                LogIfChanged(nameof(existing.BankAuthorizedDealerCode), existing.BankAuthorizedDealerCode, obj.BankAuthorizedDealerCode);
                LogIfChanged(nameof(existing.EOURegistrationNo), existing.EOURegistrationNo, obj.EOURegistrationNo);
                LogIfChanged(nameof(existing.EOURegistrationDate), existing.EOURegistrationDate, obj.EOURegistrationDate);
                LogIfChanged(nameof(existing.EOUStatus), existing.EOUStatus, obj.EOUStatus);
                LogIfChanged(nameof(existing.EOUValidityTill), existing.EOUValidityTill, obj.EOUValidityTill);
                LogIfChanged(nameof(existing.FinancialYearType), existing.FinancialYearType, obj.FinancialYearType);
                LogIfChanged(nameof(existing.OpeningBalance), existing.OpeningBalance, obj.OpeningBalance);
                LogIfChanged(nameof(existing.OpeningBalanceDate), existing.OpeningBalanceDate, obj.OpeningBalanceDate);
                LogIfChanged(nameof(existing.LogoUrl), existing.LogoUrl, obj.LogoUrl);
                LogIfChanged(nameof(existing.CurrencyCode), existing.CurrencyCode, obj.CurrencyCode);
                LogIfChanged(nameof(existing.TimeZone), existing.TimeZone, obj.TimeZone);
                LogIfChanged(nameof(existing.CIN), existing.CIN, obj.CIN);
                LogIfChanged(nameof(existing.TIN), existing.TIN, obj.TIN);
                LogIfChanged(nameof(existing.IsActive), existing.IsActive, obj.IsActive);

                if (changes.Length == 0)
                    return existing; // no changes to update

                // Update entity
                obj.ModifiedDate = DateTime.UtcNow;
                obj.ModifiedBy = await _currentUserService.GetUsernameAsync();

                _db.Company.Update(obj);
                await _db.SaveChangesAsync();

                await _loggingService.LogUserAction(
                    UserName: obj.ModifiedBy,
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Company Master",
                    action: "Company data modified",
                    additionalInfo: changes.ToString()
                );

                return obj;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in CompanyRepository.UpdateAsync");
                return new Companydetails(); // Return default fallback
            }
        }

    }
}
