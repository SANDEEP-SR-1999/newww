using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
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

            public CommonService(IUnitOfWork unitOfWork, CurrentUserService userService, ILoggingService loggingService)
            {
                _unitOfWork = unitOfWork;
                _userService = userService;
                _loggingService = loggingService;
            }


        public async Task<IEnumerable<State>> GetStatesAsync()
        {
            return await _unitOfWork.States.GetAllAsync();
        }

        public async Task<IEnumerable<Currency>> GetCurrenciesAsync()
        {
            return await _unitOfWork.Currencyis.GetAllAsync();
        }

        public async Task<CustomerVM> GetCustomerByIdAsync(int custId)
        {
            if (custId <= 0) return null;

            var cust = await _unitOfWork.Customers.GetAsync(custId);
            if (cust == null) return null;

            return new CustomerVM
            {
                CustId = cust.CustId,
                CustName = cust.CustName,
                CustAddress = cust.CustAddr,
                CustContact = cust.ContactNo,
                CustGstin = cust.GSTNo,
                BusiType = cust.BusiType,
                TaxValidate = cust.TaxValidate,
                CurrId = cust.CurrId
            };
        }
        public async Task<List<CustomerVM>> GetAllActiveCustomersAsync()
        {
 

            var customers = (await _unitOfWork.Customers.FindAllProjectedAsync(
                c => !c.Inactive,
                c => new CustomerVM
                {
                    CustId = c.CustId,
                    CustName = c.CustName,
                    CustAddress = c.CustAddr,
                    CustContact = c.ContactNo,
                    CustGstin = c.GSTNo,
                    BusiType = c.BusiType,
                    TaxValidate = c.TaxValidate,
                    CurrId = c.CurrId
                })).ToList();

            return customers;
        }

        public async Task<List<ItemVM>> GetAllActiveItemsAsync()
        {
            var items = (await _unitOfWork.ItemRepositories.FindAllProjectedAsync(
                c => !c.Hide,
                c => new ItemVM
                {
                    ItemId = c.ItemId,
                    ItemCode = c.ItemCode,
                    ItemName = c.ItemName,
                    Rate = c.Rate,
                    measureUnit = c.MeasureUnit,
                    HsnCode = c.HSNCode,
                    GstRate = c.CGST + c.IGST,
                    IGstRate = c.IGST
                }))
                .ToList();

            return items;
        }

        public async Task<List<TermsAndConditions>> GetAllActiveTermsAsync()
        {
            var terms = await _unitOfWork.TermsAndConditions.GetAllAsync(c => c.IsActive);
            return terms.ToList();
        }


        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
        {
            var persons = await _unitOfWork.ContactPersons.FindAsync(cp => cp.CustId == custId);

            return persons
                .GroupBy(cp => cp.Id)
                .Select(g => g.First())
                .OrderBy(cp => cp.ContactPersonName)
                .ToList();
        }

        public async Task<CustomerIndirect?> GetConsigneeByAltCustIdAsync(int altCustId)
        {
            return await _unitOfWork.CustomerIndirects.GetAsync(c => c.AltCustId == altCustId);
        }

        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
        {
            return (await _unitOfWork.CustomerIndirects
                    .GetAllAsync(c => c.CustId == custId))
                    .DistinctBy(c => c.AltCustId) // avoid duplicates
                    .ToList();
        }

    }
}
