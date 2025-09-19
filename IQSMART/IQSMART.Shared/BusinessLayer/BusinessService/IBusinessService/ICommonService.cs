using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Admin_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService
{
    public interface ICommonService
    {

        Task<int> GetDecimalPlacesAsync();

        //User Authority ByUserId

        Task<UserAuthority> GetUserAuthorityAsync(string userName);

        //State related methods
        Task<IEnumerable<State>> GetStatesAsync();


        //Currency related methods
        Task<IEnumerable<Currency>> GetCurrenciesAsync();

        Task<Currency?> GetCurrencyByIdAsync(int currId);

        Task<decimal?> GetLatestCurrencyValueAsync(int currId);


        //Customer related methods
        Task<List<CustomerVM>> GetAllActiveCustomersAsync();
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);


        //Item related methods
        Task<List<ItemVM>> GetAllActiveItemsAsync();
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);

        //Terms related methods
        Task<List<TermsAndConditions>> GetAllActiveTermsAsync();


        //Contact Person related methods
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);


        //Consignee related methods
        Task<CustomerIndirect?> GetConsigneeByAltCustIdAsync(int altCustId);
        Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId);


        //company details
        Task<Companydetails> get_Companydetails();

        //Cost Center related methods
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds);


        //Correspondance And Attachmenet related methods

        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
    }
}
