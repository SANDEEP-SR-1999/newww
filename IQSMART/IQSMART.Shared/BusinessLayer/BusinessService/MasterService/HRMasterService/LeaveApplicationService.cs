using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IHRMasterservice;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService.HRMasterService
{
    public class LeaveApplicationService : ILeaveApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public LeaveApplicationService(IUnitOfWork unitOfWork, ILoggingService loggingService, CurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<LeaveApplication> GetLeaveApplicationWithDetailsAsync(int leaveAppID)
        {
            return await _unitOfWork.LeaveApplications.GetWithIncludeAsync(
                l => l.LeaveAppID == leaveAppID,
                l => l.DailyLeaveRecords
            );
        }

        public async Task<(IEnumerable<Staff> Staffs, IEnumerable<LeaveType> LeaveTypes, IEnumerable<EmployeeLeaveBalance> EmployeeLeaveBalances, string LeaveApplicationNo)> GetFormDataAsync()
        {
            var staffs = await _unitOfWork.Staffs.GetAllAsync();
            var leaveTypes = await _unitOfWork.LeaveTypes.GetAllAsync();
            var leaveBalances = await _unitOfWork.EmployeeLeaveBalances.GetAllAsync();
            var appNo = await _unitOfWork.LeaveApplications.GenerateLeaveApplicationNoAsync();

            return (staffs, leaveTypes, leaveBalances, appNo);
        }

        public async Task<string> CreateOrUpdateLeaveApplicationAsync(LeaveApplication leaveApplication)
        {
            if (leaveApplication.FromDate > leaveApplication.ToDate)
            {
                return "To Date cannot be before From Date.";
            }

            RecalculateTotalDays(leaveApplication);

            try
            {
                if (leaveApplication.LeaveAppID == 0)
                {
                    // Create
                    leaveApplication.LeaveStatus = "Applied";
                    leaveApplication.CreatedBy = await _currentUserService.GetUsernameAsync();
                    leaveApplication.CreatedDate = DateTime.Now;
                    await _unitOfWork.LeaveApplications.CreateAsync(leaveApplication);

                    await _unitOfWork.SaveAsync();


                    await _loggingService.LogUserAction(
                        UserName: leaveApplication.CreatedBy,
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "LeaveApplication",
                        action: "User Created a new Leave Application",
                        additionalInfo: $"LeaveApplicationNo: {leaveApplication.LeaveApplicationNo}"
                    );
                    return "Leave Application Created Successfully";
                }
                else
                {
                    // Update
                    leaveApplication.ModifiedBy = await _currentUserService.GetUsernameAsync();
                    leaveApplication.ModifiedDate = DateTime.Now;

                    var existingRecords = await _unitOfWork.DailyLeaveRecords.GetAllAsync(r => r.LeaveApplicationID == leaveApplication.LeaveAppID);
                    await _unitOfWork.DailyLeaveRecords.DeleteRangeAsync(existingRecords);

                    foreach (var record in leaveApplication.DailyLeaveRecords)
                    {
                        record.LeaveApplicationID = leaveApplication.LeaveAppID;
                        record.DailyLeaveRecordID = 0;
                    }

                    await _unitOfWork.LeaveApplications.UpdateAsync(leaveApplication);
                    await _unitOfWork.SaveAsync();

                    await _loggingService.LogUserAction(
                        UserName: leaveApplication.ModifiedBy,
                         Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "LeaveApplication",
                        action: "User Updated a Leave Application",
                        additionalInfo: $"LeaveAppID: {leaveApplication.LeaveAppID}"
                    );
                    return "Leave Application Updated Successfully";
                }
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "UpsertLeaveApplications error");
                return "An error occurred. Please try again.";
            }
        }

        public async Task<string> AuthorizeLeaveApplicationAsync(int leaveAppId, string status)
        {
            try
            {
                var leaveApplication = await _unitOfWork.LeaveApplications.GetAsync(l => l.LeaveAppID == leaveAppId);
                if (leaveApplication == null)
                {
                    return "Leave Application not found.";
                }

                leaveApplication.LeaveStatus = status;
                leaveApplication.ApprovedBy = await _currentUserService.GetUsernameAsync();
                leaveApplication.ApprovalDate = DateTime.Now;

                await _unitOfWork.LeaveApplications.UpdateAsync(leaveApplication);
                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(
                    UserName: leaveApplication.ApprovedBy,
                     Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "LeaveApplication",
                    action: $"User {status} Leave Application ID: {leaveApplication.LeaveAppID}",
                    additionalInfo: $"LeaveAppID: {leaveApplication.LeaveAppID}"
                );

                return $"Leave Application {status} Successfully.";
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error while authorizing Leave Application.");
                return $"An error occurred while processing the authorization.";
            }
        }

        // Moved from component
        public void RecalculateTotalDays(LeaveApplication leaveApplication)
        {
            double totalDays = leaveApplication.DailyLeaveRecords
                .Where(r => !r.IsWeekend)
                .Sum(r => r.DayType == "Full Day" ? 1.0 : r.DayType == "Half Day" ? 0.5 : 0);

            leaveApplication.TotalDays = (decimal)totalDays;
        }
    }
}
