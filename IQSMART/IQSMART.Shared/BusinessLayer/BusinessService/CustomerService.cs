using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private List<CustomerVM>? _cachedCustomers;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CustomerVM> GetCustomerByIdAsync(int custId)
        {
            if (custId <= 0) return null; // ✅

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
            if (_cachedCustomers != null && _cachedCustomers.Any())
                return _cachedCustomers;

            _cachedCustomers = (await _unitOfWork.Customers.FindAllProjectedAsync(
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

            return _cachedCustomers;
        }
    }


}
