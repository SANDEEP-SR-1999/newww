using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.GeneralRepository
{
    public class VendorRepository : Repository<Vendor>, IVendorRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public VendorRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<bool> ExistsByNameAsync(string vendorName, int? excludeId = null)
        {
            return await _db.Vendor.AnyAsync(v => v.VendorName == vendorName && (!excludeId.HasValue || v.VendorCode != excludeId.Value));
        }

        public override async Task<Vendor> UpdateAsync(Vendor obj)
        {
            try
            {
                var existing = await _db.Vendor.FirstOrDefaultAsync(v => v.VendorCode == obj.VendorCode);
                if (existing != null)
                {
                    var changes = new StringBuilder();

                    void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                    {
                        if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                        {
                            changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                        }
                    }

                    // Compare and update fields
                    LogIfChanged(nameof(existing.VendorName), existing.VendorName, obj.VendorName);
                    existing.VendorName = obj.VendorName;

                    LogIfChanged(nameof(existing.VendorAddress), existing.VendorAddress, obj.VendorAddress);
                    existing.VendorAddress = obj.VendorAddress;

                    LogIfChanged(nameof(existing.PANNo), existing.PANNo, obj.PANNo);
                    existing.PANNo = obj.PANNo;

                    LogIfChanged(nameof(existing.ContactNo), existing.ContactNo, obj.ContactNo);
                    existing.ContactNo = obj.ContactNo;

                    LogIfChanged(nameof(existing.Scope), existing.Scope, obj.Scope);
                    existing.Scope = obj.Scope;

                    LogIfChanged(nameof(existing.GSTNo), existing.GSTNo, obj.GSTNo);
                    existing.GSTNo = obj.GSTNo;

                    LogIfChanged(nameof(existing.CustomerCode), existing.CustomerCode, obj.CustomerCode);
                    existing.CustomerCode = obj.CustomerCode;

                    LogIfChanged(nameof(existing.OpenBal), existing.OpenBal, obj.OpenBal);
                    existing.OpenBal = obj.OpenBal;

                    LogIfChanged(nameof(existing.OpenBalPndg), existing.OpenBalPndg, obj.OpenBalPndg);
                    existing.OpenBalPndg = obj.OpenBalPndg;

                    LogIfChanged(nameof(existing.OpenBalDate), existing.OpenBalDate, obj.OpenBalDate);
                    existing.OpenBalDate = obj.OpenBalDate;

                    LogIfChanged(nameof(existing.Email), existing.Email, obj.Email);
                    existing.Email = obj.Email;

                    LogIfChanged(nameof(existing.BusiType), existing.BusiType, obj.BusiType);
                    existing.BusiType = obj.BusiType;

                    LogIfChanged(nameof(existing.Inactive), existing.Inactive, obj.Inactive);
                    existing.Inactive = obj.Inactive;

                    LogIfChanged(nameof(existing.SSI), existing.SSI, obj.SSI);
                    existing.SSI = obj.SSI;

                    LogIfChanged(nameof(existing.BankName), existing.BankName, obj.BankName);
                    existing.BankName = obj.BankName;

                    LogIfChanged(nameof(existing.BankAccountNo), existing.BankAccountNo, obj.BankAccountNo);
                    existing.BankAccountNo = obj.BankAccountNo;

                    LogIfChanged(nameof(existing.BankIFSCCode), existing.BankIFSCCode, obj.BankIFSCCode);
                    existing.BankIFSCCode = obj.BankIFSCCode;

                    LogIfChanged(nameof(existing.BankBranchName), existing.BankBranchName, obj.BankBranchName);
                    existing.BankBranchName = obj.BankBranchName;

                    LogIfChanged(nameof(existing.StateName), existing.StateName, obj.StateName);
                    existing.StateName = obj.StateName;

                    LogIfChanged(nameof(existing.StateCode), existing.StateCode, obj.StateCode);
                    existing.StateCode = obj.StateCode;

                    LogIfChanged(nameof(existing.Location), existing.Location, obj.Location);
                    existing.Location = obj.Location;

                    LogIfChanged(nameof(existing.PinCode), existing.PinCode, obj.PinCode);
                    existing.PinCode = obj.PinCode;

                    LogIfChanged(nameof(existing.TDS), existing.TDS, obj.TDS);
                    existing.TDS = obj.TDS;

                    LogIfChanged(nameof(existing.TDSExmptdAmt), existing.TDSExmptdAmt, obj.TDSExmptdAmt);
                    existing.TDSExmptdAmt = obj.TDSExmptdAmt;

                    LogIfChanged(nameof(existing.TDSBillval), existing.TDSBillval, obj.TDSBillval);
                    existing.TDSBillval = obj.TDSBillval;

                    LogIfChanged(nameof(existing.TDSDeductper), existing.TDSDeductper, obj.TDSDeductper);
                    existing.TDSDeductper = obj.TDSDeductper;

                    LogIfChanged(nameof(existing.TdsDeduct), existing.TdsDeduct, obj.TdsDeduct);
                    existing.TdsDeduct = obj.TdsDeduct;

                    LogIfChanged(nameof(existing.IsitPurch), existing.IsitPurch, obj.IsitPurch);
                    existing.IsitPurch = obj.IsitPurch;

                    LogIfChanged(nameof(existing.IsitSubCon), existing.IsitSubCon, obj.IsitSubCon);
                    existing.IsitSubCon = obj.IsitSubCon;

                    LogIfChanged(nameof(existing.Remarks), existing.Remarks, obj.Remarks);
                    existing.Remarks = obj.Remarks;

                    LogIfChanged(nameof(existing.TANNo), existing.TANNo, obj.TANNo);
                    existing.TANNo = obj.TANNo;

                    LogIfChanged(nameof(existing.CINNo), existing.CINNo, obj.CINNo);
                    existing.CINNo = obj.CINNo;

                    LogIfChanged(nameof(existing.Country), existing.Country, obj.Country);
                    existing.Country = obj.Country;

                    LogIfChanged(nameof(existing.RejectionRetract), existing.RejectionRetract, obj.RejectionRetract);
                    existing.RejectionRetract = obj.RejectionRetract;

                    LogIfChanged(nameof(existing.RejectRetrackSCN), existing.RejectRetrackSCN, obj.RejectRetrackSCN);
                    existing.RejectRetrackSCN = obj.RejectRetrackSCN;

                    LogIfChanged(nameof(existing.Distance), existing.Distance, obj.Distance);
                    existing.Distance = obj.Distance;

                    LogIfChanged(nameof(existing.TaxValidate), existing.TaxValidate, obj.TaxValidate);
                    existing.TaxValidate = obj.TaxValidate;

                    LogIfChanged(nameof(existing.TermsAndCondition), existing.TermsAndCondition, obj.TermsAndCondition);
                    existing.TermsAndCondition = obj.TermsAndCondition;



                    LogIfChanged(nameof(existing.YearOfEstd), existing.YearOfEstd, obj.YearOfEstd);
                    existing.YearOfEstd = obj.YearOfEstd;

                    LogIfChanged(nameof(existing.PreviousYearTurnover), existing.PreviousYearTurnover, obj.PreviousYearTurnover);
                    existing.PreviousYearTurnover = obj.PreviousYearTurnover;

                    LogIfChanged(nameof(existing.NoofEmployee), existing.NoofEmployee, obj.NoofEmployee);
                    existing.NoofEmployee = obj.NoofEmployee;

                    LogIfChanged(nameof(existing.ProdMfg), existing.ProdMfg, obj.ProdMfg);
                    existing.ProdMfg = obj.ProdMfg;

                    LogIfChanged(nameof(existing.MajorCust), existing.MajorCust, obj.MajorCust);
                    existing.MajorCust = obj.MajorCust;

                    LogIfChanged(nameof(existing.MfgFacility), existing.MfgFacility, obj.MfgFacility);
                    existing.MfgFacility = obj.MfgFacility;

                    LogIfChanged(nameof(existing.InspectionFacility), existing.InspectionFacility, obj.InspectionFacility);
                    existing.InspectionFacility = obj.InspectionFacility;

                    LogIfChanged(nameof(existing.AnyQualSysFoll), existing.AnyQualSysFoll, obj.AnyQualSysFoll);
                    existing.AnyQualSysFoll = obj.AnyQualSysFoll;

                    LogIfChanged(nameof(existing.AnyProdApprvl), existing.AnyProdApprvl, obj.AnyProdApprvl);
                    existing.AnyProdApprvl = obj.AnyProdApprvl;

                    LogIfChanged(nameof(existing.CouldMeetQuantityReq), existing.CouldMeetQuantityReq, obj.CouldMeetQuantityReq);
                    existing.CouldMeetQuantityReq = obj.CouldMeetQuantityReq;

                    LogIfChanged(nameof(existing.CompnyType), existing.CompnyType, obj.CompnyType);
                    existing.CompnyType = obj.CompnyType;

                    LogIfChanged(nameof(existing.ManintngDocs), existing.ManintngDocs, obj.ManintngDocs);
                    existing.ManintngDocs = obj.ManintngDocs;

                    LogIfChanged(nameof(existing.FAIMaintained), existing.FAIMaintained, obj.FAIMaintained);
                    existing.FAIMaintained = obj.FAIMaintained;

                    LogIfChanged(nameof(existing.FODMaintained), existing.FODMaintained, obj.FODMaintained);
                    existing.FODMaintained = obj.FODMaintained;



                    // Log user action with previous and new values
                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Vendor Master",
                        action: "User data modified",
                        additionalInfo: changes.ToString()
                    );

                    return existing;
                }

                return new Vendor();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "An error occurred while handling the Vendor UpdateAsync() method.");
                return new Vendor();
            }
        }

    }
}
