using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService
{
    public interface ICustomerService
    {
        Task<CustomerVM> GetCustomerByIdAsync(int custId);
        Task<List<CustomerVM>> GetAllActiveCustomersAsync();
    }

}
