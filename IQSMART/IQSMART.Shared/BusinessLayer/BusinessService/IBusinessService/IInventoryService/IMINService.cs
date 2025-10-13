using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel.MaterialIssueNoteVM;
using IQSMART.Shared.ViewModels.InventoryViewModel.SCNGenViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService
{
    public interface IMINService
    {
        // 🔹 Customer + Item data reused from Common Service
        Task<int> GetDecimalPlacesAsync();
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<IEnumerable<Store>> GetAllActiveStoresAsync();
        Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName);
        Task<List<ItemVM>> GetAllAssembliesAsync();
        Task<List<ItemVM>> GetAllSubAssembliesAsync();
        Task<List<CostCenterVM>> GetAllCostCenterDetails();
        Task<int> GetScreenCodeByScreenNameAsync(string screenName);
        Task<Dictionary<int, decimal>> GetStockForItemsAsync(IEnumerable<int> itemIds, int storeId);




        Task<bool> GetLineIdByCustomerAsync(int custId);
        Task<List<CustomerVM>> GetCustomersAsync(int? custId = null);
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<List<TermsAndConditions>> GetTermsAsync();
        Task<List<Currency>> GetCurrenciesAsync();
        Task<Currency?> GetCurrencyByIdAsync(int currId);
        Task<decimal?> GetLatestCurrencyValueAsync(int currId);
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId);
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds);
        Task<Companydetails?> GetCompanyDetailsAsync();
        Task<bool> CheckAssemblyExistsAsync(int itemId);




        // 🔹 Store Transfer Note specific logic
        Task<List<string>> GetAllExistingUserNamesinMINAsync();
        Task<IEnumerable<MaterialIssNoteVM>> GetAllMINDetailsAsync();
        Task<(bool CanDelete, string Message)> CanDeleteMINAsync(int minId);
        Task<bool> DeleteMINByMINIdAsync(int minId, int screenCode);
        Task<MaterialIssNoteVM?> GetMINByMINIdAsync(int minId);
        Task<string> GetMINIssueNumberAsync(string suffix);
        Task<List<MaterialIssNoteSubVM>> GetAssemblyRelatedItemsAsync(int assyId, decimal ReqQty, int storeId);
        Task<MaterialIssNoteSubVM?> GetMINSubItemDetailByMINSubIdAsync(int minSubId);
        Task DeleteAndResequenceAsync(MaterialIssNoteSubVM subitem, MaterialIssNoteVM minVM, int screenCode);
        Task<List<MaterialIssNoteSubVM>> GetMINSubByMINIdAsync(int minId, int storeId);
        Task<MaterialIssNoteVM> UpsertMINAsync(MaterialIssNoteVM minVM, int screenCode);







        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds);
        Task<int> GetPendingQuoteCountAsync(int custId);
        Task<bool> IsDuplicatePoAsync(string poNo, string suffix, int? currentPoId = null, int? custId = null);
        Task<bool> GetAutoGenerateSalesOrderFlagAsync();
        Task<string> GenerateNextWoNoAsync(IEnumerable<MfgPoSubVM> existingSubItems);
        Task<List<PoType>> GetAllPoTypesAsync();
        Task<MfgPo?> GetLastPoAsync(int custId);
        Task<decimal> GetQuoteItemBalQtyFromQuoteSubId(int quoteSubId);
        Task<MfgPoSubVM?> GetPoSubItemDetailByPoSubIdAsync(int PoSubId);
        Task<List<Dictionary<string, object>>> GetQuoteDetailsByCustId(int custId);
        Task<List<MfgQuoteSubVM>> GetDistinctRefEnquiriesByQuoteIdAsync(int quoteId);
        Task<string> GetNextSaleOrderNoAsync(int poTypeId);
        Task UpdateItemCancelAsync(MfgPoSubVM subItem);
        Task<string> GetNextOANumberAsync(string suffix);
        Task<string> GetLastOATermsAsync();
        Task<List<MfgPoSubVM>> GetDistinctRefQuoteByPoIdAsync(int poId);
    }

}
