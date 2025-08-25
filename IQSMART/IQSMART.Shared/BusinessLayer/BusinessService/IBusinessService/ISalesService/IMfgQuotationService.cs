using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService
{
    public interface IMfgQuotationService
    {
        // Customer + Item data reused from Common Service
        Task<List<CustomerVM>> GetCustomersAsync(int? custId = null);
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<List<ItemVM>> GetItemsAsync();
        Task<List<TermsAndConditions>> GetTermsAsync();
        Task<List<Currency>> GetCurrenciesAsync();
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId);
        Task<CustomerIndirect?> GetConsigneeByAltCustIdAsync(int altCustId);


        // Quotation-specific logic
        Task<MfgQuote?> GetQuotationAsync(int quoteId);
        Task<MfgQuote?> GetLastQuoteAsync(int custId);
        Task<bool> IsDuplicateQuoteAsync(string? quoteNo, int quoteId);
        Task<MfgQuote> UpsertQuoteAsync(MfgQuote quote, string currentUser);
    }
}
