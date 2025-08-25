using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.SalesService
{
    public class MfgQuotationService : IMfgQuotationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;

        public MfgQuotationService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            CurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
        }

        // 🔹 Customers
        public async Task<List<CustomerVM>> GetCustomersAsync(int? custId = null)
        {
            if (custId.HasValue && custId.Value > 0)
            {
                var customer = await _commonService.GetCustomerByIdAsync(custId.Value);
                return customer != null ? new List<CustomerVM> { customer } : new List<CustomerVM>();
            }
            return await _commonService.GetAllActiveCustomersAsync();
        }

        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);

        // 🔹 Items
        public async Task<List<ItemVM>> GetItemsAsync()
            => await _commonService.GetAllActiveItemsAsync();

        // 🔹 Terms
        public async Task<List<TermsAndConditions>> GetTermsAsync()
            => await _commonService.GetAllActiveTermsAsync();

        // 🔹 Currency
        public async Task<List<Currency>> GetCurrenciesAsync()
            => (await _commonService.GetCurrenciesAsync()).ToList();

        // 🔹 Contacts
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);

        // 🔹 Consignee addresses
        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
            => await _commonService.GetConsigneeAddressesAsync(custId);

        public async Task<CustomerIndirect?> GetConsigneeByAltCustIdAsync(int altCustId)
            => await _commonService.GetConsigneeByAltCustIdAsync(altCustId);

        // 🔹 Quotation operations
        public async Task<MfgQuote?> GetQuotationAsync(int quoteId)
        {
            return await _unitOfWork.MfgQuotes.GetWithIncludeAsync(
                q => q.QuoteId == quoteId,
                q => q.MfgQuoteSub);
        }

        public async Task<MfgQuote?> GetLastQuoteAsync(int custId)
        {
            return await _unitOfWork.MfgQuotes.GetLatestAsync(
                q => q.CustId == custId,
                q => q.QuoteId);
        }

        public async Task<bool> IsDuplicateQuoteAsync(string? quoteNo, int quoteId)
        {
            if (string.IsNullOrWhiteSpace(quoteNo)) return false;

            return await _unitOfWork.Categories.ExistsByNameAsync(
                "QuoteNo", quoteNo.Trim(),
                "MfgQuote", quoteId == 0 ? null : quoteId);
        }

        public async Task<MfgQuote> UpsertQuoteAsync(MfgQuote quote, string currentUser)
        {
            var now = DateTime.Now;

            if (quote.QuoteId == 0)
            {
                quote.CreatedBy = currentUser;
                quote.CreatedDate = now;
                await _unitOfWork.MfgQuotes.CreateAsync(quote);
            }
            else
            {
                quote.ModifiedBy = currentUser;
                quote.ModifiedDate = now;
                await _unitOfWork.MfgQuotes.UpdateAsync(quote);
            }

            await _unitOfWork.SaveAsync();
            return quote;
        }
    }
}
