using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IHRMasterservice
{
    public interface ILeaveApplicationService
    {
        Task<LeaveApplication> GetLeaveApplicationWithDetailsAsync(int leaveAppID);
        Task<(IEnumerable<Staff> Staffs, IEnumerable<LeaveType> LeaveTypes, IEnumerable<EmployeeLeaveBalance> EmployeeLeaveBalances, string LeaveApplicationNo)> GetFormDataAsync();
        Task<string> CreateOrUpdateLeaveApplicationAsync(LeaveApplication leaveApplication);
        Task<string> AuthorizeLeaveApplicationAsync(int leaveAppId, string status);
        void RecalculateTotalDays(LeaveApplication leaveApplication);
    }
}
