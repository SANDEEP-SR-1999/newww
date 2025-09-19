using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Admin_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Data.Utilities;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService
{
    public class CommonService : ICommonService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentUserService _userService;
        private readonly ILoggingService _loggingService;

        // cache values if safe
        private static int? _cachedDecimalPlaces;

        public CommonService(
            IUnitOfWork unitOfWork,
            CurrentUserService userService,
            ILoggingService loggingService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
            _loggingService = loggingService;
        }

        public async Task<int> GetDecimalPlacesAsync()
        {
            if (_cachedDecimalPlaces.HasValue)
                return _cachedDecimalPlaces.Value;

            try
            {
                var decimalPlaces = await _unitOfWork.Companies
                    .GetQueryable()
                    .Select(c => c.DecimalPlaces)
                    .FirstOrDefaultAsync();

                _cachedDecimalPlaces = decimalPlaces != 0 ? decimalPlaces : 2;
                return _cachedDecimalPlaces.Value;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching decimal places");
                return 2; // fallback default
            }
        }

        public async Task<UserAuthority?> GetUserAuthorityAsync(string userName)
        {
            try
            {
                return await _unitOfWork.UserAuthorities
                    .GetQueryable()
                    .FirstOrDefaultAsync(ua => ua.UserName == userName);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching user authority");
                return null;
            }
        }

        public async Task<IEnumerable<State>> GetStatesAsync()
        {
            try
            {
                return await _unitOfWork.States.GetAllAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching states");
                return Enumerable.Empty<State>();
            }
        }

        public async Task<IEnumerable<Currency>> GetCurrenciesAsync()
        {
            try
            {
                return await _unitOfWork.Currencyis.GetAllAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching currencies");
                return Enumerable.Empty<Currency>();
            }
        }

        public async Task<Currency?> GetCurrencyByIdAsync(int currId)
        {
            try
            {
                return await _unitOfWork.Currencyis.GetAsync(currId);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching currency {currId}");
                return null;
            }
        }

        public async Task<decimal?> GetLatestCurrencyValueAsync(int currId)
        {
            try
            {
                var latestCurrency = await _unitOfWork.CurrencyTodays
                    .GetLatestAsync(c => c.CurrId == currId, c => c.Id);

                return latestCurrency?.CurrValueInRs;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching latest currency value");
                return null;
            }
        }

        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
        {
            try
            {
                var cust = await _unitOfWork.Customers.GetAsync(custId);
                if (cust == null) return null;

                return new CustomerVM
                {
                    CustId = cust.CustId,
                    CustName = cust.CustName,
                    CustAddress = cust.CustAddr,
                    ContactNo = cust.ContactNo,
                    GSTNo = cust.GSTNo,
                    BusiType = cust.BusiType,
                    TaxValidate = cust.TaxValidate,
                    CurrId = cust.CurrId
                };
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching customer {custId}");
                return null;
            }
        }

        public async Task<List<CustomerVM>> GetAllActiveCustomersAsync()
        {
            try
            {
                var customers = await _unitOfWork.Customers.FindAllProjectedAsync(
                    c => !c.Inactive,
                    c => new CustomerVM
                    {
                        CustId = c.CustId,
                        CustName = c.CustName,
                        CustAddress = c.CustAddr,
                        ContactNo = c.ContactNo,
                        GSTNo = c.GSTNo,
                        BusiType = c.BusiType,
                        TaxValidate = c.TaxValidate,
                        CurrId = c.CurrId
                    });

                return customers.ToList();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching active customers");
                return new List<CustomerVM>();
            }
        }


        //Items 
        public async Task<List<ItemVM>> GetAllActiveItemsAsync()
        {
            try
            {
                var items = await _unitOfWork.ItemRepositories.FindAllProjectedAsync(
                    c => !c.Hide,
                    c => new ItemVM
                    {
                        ItemId = c.ItemId,
                        ItemCode = c.ItemCode,
                        ItemName = c.ItemName,
                        Rate = c.Rate,
                        measureUnit = c.MeasureUnit,
                        HsnCode = c.HSNCode,
                        SacCode = c.SACCode,
                        CGstRate = c.CGST,
                        SGstRate = c.SGST,
                        IGstRate = c.IGST
                    });

                return items.ToList();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching active items");
                return new List<ItemVM>();
            }
        }

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
        {
            if (itemId == null || itemId <= 0)
                return null;

            var itemVm = await _unitOfWork.ItemRepositories
                .GetQueryable()
                .Where(x => x.ItemId == itemId.Value)
                .Select(x => new ItemVM
                {
                    ItemId = x.ItemId,
                    ItemCode = x.ItemCode,
                    ItemName = x.ItemName,
                    measureUnit = x.MeasureUnit,
                    HsnCode = x.HSNCode,
                    SacCode = x.SACCode

                })
                .FirstOrDefaultAsync();

            return itemVm;
        }

        public async Task<List<TermsAndConditions>> GetAllActiveTermsAsync()
        {
            try
            {
                var terms = await _unitOfWork.TermsAndConditions.GetAllAsync(c => c.IsActive);
                return terms.ToList();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching active terms");
                return new List<TermsAndConditions>();
            }
        }

        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
        {
            try
            {
                var persons = await _unitOfWork.ContactPersons.FindAsync(cp => cp.CustId == custId);

                return persons
                    .GroupBy(cp => cp.Id)
                    .Select(g => g.First())
                    .OrderBy(cp => cp.ContactPersonName)
                    .ToList();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching contact persons for customer {custId}");
                return new List<ContactPerson>();
            }
        }

        public async Task<CustomerIndirect?> GetConsigneeByAltCustIdAsync(int altCustId)
        {
            try
            {
                return await _unitOfWork.CustomerIndirects.GetAsync(c => c.AltCustId == altCustId);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching consignee for AltCustId {altCustId}");
                return null;
            }
        }

        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
        {
            try
            {
                var consignees = await _unitOfWork.CustomerIndirects.GetAllAsync(c => c.CustId == custId);
                return consignees.DistinctBy(c => c.AltCustId).ToList();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching consignee addresses for customer {custId}");
                return new List<CustomerIndirect>();
            }
        }


        public async Task<Companydetails> get_Companydetails()
        {
            try
            {
                var details = await _unitOfWork.Companies.GetAllAsync();
                var company = details.FirstOrDefault();

                if (company == null)
                    return null;


                var companyDetails = new Companydetails
                {
                    CompanyId = company.CompanyId,
                    CompanyName = company.CompanyName,
                    RegisteredAddress = company.RegisteredAddress,
                    GSTIN = company.GSTIN,
                    LogoUrl = company.LogoUrl

                };

                return companyDetails;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to retrieve enquirySales in to_Get_Customer_EnquiryList method."
                );

                return null;
            }
        }


        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
        {
            try
            {
                var result = await _unitOfWork.CostCenters.GetQueryable()
                    .Where(x =>
                        x.CustId == custId &&
                        (
                            // available CostCenters
                            (x.AssToEnq == false &&
                             x.AssToQuote == false &&
                             x.AssToMfgPO == false &&
                             x.IsClosed == false &&
                             x.IsDispatch == false)

                            // OR already used in this screen/context
                            || usedCostCenterIds.Contains(x.Id)
                        )
                    )
                    .Select(x => new CostCenterVM
                    {
                        CostCentreId = x.Id,
                        ProjectNo = x.ProjectNo,
                        CostcenterName = x.CostCenterName
                    })
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to retrieve CostCenters in GetCostCenterDetailsByCustId (CustId={custId})."
                );

                return new List<CostCenterVM>();
            }
        }




        //correspondance and Attachments
        public async Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
        {
            return await _unitOfWork.Correspondances.GetQueryable()
                .Where(c => c.ReferenceId == refId && c.ReferenceType == refType)
                .CountAsync();
        }









    }

}
