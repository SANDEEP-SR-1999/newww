using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesDC;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesDCVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService
{
    public interface IMfgDcService
    {
        // 🔹 Customer + Item data reused from Common Service
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<int> GetDecimalPlacesAsync();
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId);
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<Companydetails?> GetCompanyDetailsAsync();
        Task<List<Store>> GetAllIssueStoresAsync();
        Task<IEnumerable<Store>> GetAllActiveStoresAsync();


        // 🔹 DC-specific logic
        Task<List<MfgDcSubVM>> GetDistinctRefPoByDcIdAsync(int dcId);
        Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName);
        Task<IEnumerable<MfgDcVM>> GetAllDcDetailsAsync();
        Task<bool> DeleteMfgDcByDcIdAsync(int dcId);
        Task<MfgDcVM?> GetMfgDcByDcIdAsync(int dcId);
        Task<int> GetPendingPoCountAsync(int custId);
        Task<decimal> GetPoItemBalQtyFromPoSubId(int poSubId);
        Task<MfgDcSubVM?> GetDcSubItemDetailByDcSubIdAsync(int dcSubId);
        Task UpdateItemCancelAsync(MfgDcSubVM subItem);
        Task<List<MfgDcSubVM>> GetDcSubByDcIdAsync(int dcId);
        Task<MfgDcVM> UpsertDCAsync(MfgDcVM mfgDcVM);
        Task DeleteAndResequenceAsync(MfgDcSubVM subitem, MfgDcVM dcVM);
        Task<List<Dictionary<string, object>>> GetPoDetailsByCustId(int custId);
        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int custId);
        Task<bool> IsOpenPoAsync(int poSubId);
    }
}
