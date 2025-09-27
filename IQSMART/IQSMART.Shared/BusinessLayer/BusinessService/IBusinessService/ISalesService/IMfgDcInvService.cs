using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesDcndInvoice;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufscturingDcInvVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService
{
    public interface IMfgDcInvService
    {
        // 🔹 Customer + Item data reused from Common Service
        Task<MfgDcInvVM?> GetDcAsync(int DcInvId);
        Task<List<CustomerVM>> GetCustomersAsync(int? custId = null);
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);

        Task<List<TermsAndConditions>> GetTermsAsync();
        Task<List<Currency>> GetCurrenciesAsync();
        Task<Currency?> GetCurrencyByIdAsync(int currId);

        Task<decimal?> GetLatestCurrencyValueAsync(int currId);

        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId);
        Task<List<Store>> GetAllIssueStoresAsync();

        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<int> GetDecimalPlacesAsync();



        // 🔹 Quotation-specific logic

        Task<IEnumerable<MfgDcInvVM>> GetAllDcAsync();
        Task<MfgDcInv?> GetLastDcAsync(int custId);
        Task<bool> IsDuplicateDcAsync(string? dcNo, int dcId);
        Task<MfgDcInvVM> UpsertDcAsync(MfgDcInvVM dc);
        Task DeleteAndResequenceAsync(MfgDcInvSubVM subitem, MfgDcInvVM dc);
        Task<List<MfgDcInvSubVM>> GetDcSubByDcIdAsync(int dcinvId);
        Task<Companydetails> get_Companydetails();
        Task<List<ItemVM>> ToGetItemDetails();
        Task<List<Dictionary<string, object>>> GetEnquiryDetailsByCustId(int custId);
        Task<List<Dictionary<string, object>>> GetMfgDcDetailsByCustId(int custId);
        Task<string> GetPrefixFromDb();
        Task<string> GetDcNumberAsync(string suffix);
        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int custId);
    }
}
