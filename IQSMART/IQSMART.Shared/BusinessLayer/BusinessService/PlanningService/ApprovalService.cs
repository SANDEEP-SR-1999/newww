using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService;
using IQSMART.Shared.Data.Enum;
using IQSMART.Shared.Data.Master.Admin_Module;
using IQSMART.Shared.Data.Planning;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels.PlanningViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IQSMART.Shared.Pages.Planning_Module_Pages.Authorization_Pages.Authorization;

namespace IQSMART.Shared.BusinessLayer.BusinessService.PlanningService
{
    public class ApprovalService : IApprovalService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;

        public ApprovalService(IUnitOfWork unitOfWork, ILoggingService loggingService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
        }

        #region Get Pending
        public async Task<List<ApprovalVM>> GetPendingApprovalsAsync(string type, string level, string userName)
        {
            if (string.IsNullOrWhiteSpace(type))
                return new List<ApprovalVM>();

            int currentLevel = 0;
            if (!string.IsNullOrEmpty(level) && level.StartsWith("Level") && int.TryParse(level.Replace("Level", ""), out int parsedLevel))
            {
                currentLevel = parsedLevel;
            }

            return type.ToLower() switch
            {
                "leave" => await GetPendingLeaveApprovalsAsync(currentLevel),
                //"indent" => await GetPendingIndentApprovalsAsync(currentLevel),
                //"po" => await GetPendingPOApprovalsAsync(currentLevel),
                _ => new List<ApprovalVM>()
            };
        }

        private async Task<List<ApprovalVM>> GetPendingLeaveApprovalsAsync(int level)
        {
            var query = _unitOfWork.LeaveApplications.GetQueryable().Where(l => l.LeaveStatus == "Pending");
            query = level switch
            {
                1 => query.Where(l => !l.Level1),
                2 => query.Where(l => l.Level1 && !l.Level2),
                3 => query.Where(l => l.Level1 && l.Level2 && !l.Level3),
                _ => query
            };
            var list = await query.AsNoTracking().ToListAsync();
            return list.Select(l => new ApprovalVM
            {
                ID = l.LeaveAppID,
                DocNo = l.LeaveApplicationNo,
                Name = l.Staff?.StaffName,
                Department = l.Department,
                Reason = l.Reason,
                RequestedBy = l.CreatedBy,
                Type = "Leave",
                FromDate = l.FromDate,
                ToDate = l.ToDate,
                Status = l.LeaveStatus
            }).ToList();
        }

        //private async Task<List<ApprovalVM>> GetPendingIndentApprovalsAsync(int level)
        //{
        //    var query = _unitOfWork.Indents.GetQueryable().Where(i => i.ApprovalStatus == "Pending");
        //    query = level switch
        //    {
        //        1 => query.Where(i => !i.Level1),
        //        2 => query.Where(i => i.Level1 && !i.Level2),
        //        3 => query.Where(i => i.Level1 && i.Level2 && !i.Level3),
        //        _ => query
        //    };
        //    var list = await query.AsNoTracking().ToListAsync();
        //    return list.Select(i => new ApprovalVM
        //    {
        //        ID = i.IndentID,
        //        DocNo = i.IndentNo,
        //        Name = i.RequestedByStaff?.StaffName,
        //        Department = i.Department,
        //        Reason = i.Reason,
        //        RequestedBy = i.CreatedBy,
        //        Type = "Indent",
        //        FromDate = i.CreatedDate,
        //        ToDate = null,
        //        Status = i.ApprovalStatus
        //    }).ToList();
        //}

        //private async Task<List<ApprovalVM>> GetPendingPOApprovalsAsync(int level)
        //{
        //    var query = _unitOfWork.PurchaseOrders.GetQueryable().Where(po => po.ApprovalStatus == "Pending");
        //    query = level switch
        //    {
        //        1 => query.Where(po => !po.Level1),
        //        2 => query.Where(po => po.Level1 && !po.Level2),
        //        3 => query.Where(po => po.Level1 && po.Level2 && !po.Level3),
        //        _ => query
        //    };
        //    var list = await query.AsNoTracking().ToListAsync();
        //    return list.Select(po => new ApprovalVM
        //    {
        //        ID = po.POID,
        //        DocNo = po.PONo,
        //        Name = po.Supplier?.SupplierName,
        //        Department = po.Department,
        //        Reason = po.Purpose,
        //        RequestedBy = po.CreatedBy,
        //        Type = "PO",
        //        FromDate = po.OrderDate,
        //        ToDate = null,
        //        Status = po.ApprovalStatus
        //    }).ToList();
        //}

        #endregion


        #region Approve
        public async Task<bool> ApproveAsync(ApprovalVM record, string type, string level, string userName, UserAuthority authority)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                if (!int.TryParse(level.Replace("Level", ""), out int currentLevel))
                    return false;

                int maxAllowedLevel = await GetMaxApprovalLevelAsync(type);
                if (currentLevel > maxAllowedLevel) return false;

                bool success = type.ToLower() switch
                {
                    "leave" => await ApproveLeaveAsync(record.ID, currentLevel, maxAllowedLevel, userName),
                    "indent" => await ApproveIndentAsync(record.ID, currentLevel, maxAllowedLevel, userName),
                    "po" => await ApprovePOAsync(record.ID, currentLevel, maxAllowedLevel, userName),
                    _ => false
                };

                if (success)
                {
                    await AddHistoryAsync(record.ID, type, currentLevel, ApprovalStatus.Approved, userName);
                    await _unitOfWork.SaveAsync();
                    await transaction.CommitAsync();
                    return true;
                }

                await transaction.RollbackAsync();
                return false;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "Error in ApproveAsync");
                return false;
            }
        }

        private async Task<bool> ApproveLeaveAsync(int id, int currentLevel, int maxLevel, string userName)
        {
            var leave = await _unitOfWork.LeaveApplications.FirstOrDefaultAsync(l => l.LeaveAppID == id);
            if (leave == null) return false;

            switch (currentLevel)
            {
                case 1: leave.Level1 = true; leave.Level1_Sign = userName; break;
                case 2: leave.Level2 = true; leave.Level2_sign = userName; break;
                case 3: leave.Level3 = true; leave.Level3_sign = userName; break;
            }

            if (currentLevel == maxLevel)
            {
                leave.LeaveStatus = "Approved";
                leave.ApprovedBy = userName;
                leave.ApprovalDate = DateTime.Now;
                leave.Authorized = true;
            }

            await _unitOfWork.LeaveApplications.UpdateAsync(leave);
            return true;
        }

        private async Task<bool> ApproveIndentAsync(int id, int currentLevel, int maxLevel, string userName)
        {
            //var indent = await _unitOfWork.Indents.FirstOrDefaultAsync(i => i.IndentID == id);
            //if (indent == null) return false;

            //switch (currentLevel)
            //{
            //    case 1: indent.Level1 = true; indent.Level1_Sign = userName; break;
            //    case 2: indent.Level2 = true; indent.Level2_Sign = userName; break;
            //    case 3: indent.Level3 = true; indent.Level3_Sign = userName; break;
            //}

            //if (currentLevel == maxLevel)
            //{
            //    indent.ApprovalStatus = "Approved";
            //    indent.ApprovedBy = userName;
            //    indent.ApprovalDate = DateTime.Now;
            //}

            //await _unitOfWork.Indents.UpdateAsync(indent);
            return true;
        }

        private async Task<bool> ApprovePOAsync(int id, int currentLevel, int maxLevel, string userName)
        {
            //var po = await _unitOfWork.PurchaseOrders.FirstOrDefaultAsync(p => p.POID == id);
            //if (po == null) return false;

            //switch (currentLevel)
            //{
            //    case 1: po.Level1 = true; po.Level1_Sign = userName; break;
            //    case 2: po.Level2 = true; po.Level2_Sign = userName; break;
            //    case 3: po.Level3 = true; po.Level3_Sign = userName; break;
            //}

            //if (currentLevel == maxLevel)
            //{
            //    po.ApprovalStatus = "Approved";
            //    po.ApprovedBy = userName;
            //    po.ApprovalDate = DateTime.Now;
            //}

            //await _unitOfWork.PurchaseOrders.UpdateAsync(po);
            return true;
        }

        #endregion


        #region Reject
        public async Task<bool> RejectAsync(ApprovalVM record, string type, string level, string reason, string userName)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                if (!int.TryParse(level.Replace("Level", ""), out int currentLevel))
                    currentLevel = 1;

                bool success = type.ToLower() switch
                {
                    "leave" => await RejectLeaveAsync(record.ID, reason, userName),
                    "indent" => await RejectIndentAsync(record.ID, reason, userName),
                    "po" => await RejectPOAsync(record.ID, reason, userName),
                    _ => false
                };

                if (success)
                {
                    await AddHistoryAsync(record.ID, type, currentLevel, ApprovalStatus.Rejected, userName, reason);
                    await _unitOfWork.SaveAsync();
                    await transaction.CommitAsync();
                    return true;
                }

                await transaction.RollbackAsync();
                return false;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "Error in RejectAsync");
                return false;
            }
        }

        private async Task<bool> RejectLeaveAsync(int id, string reason, string userName)
        {
            var leave = await _unitOfWork.LeaveApplications.FirstOrDefaultAsync(l => l.LeaveAppID == id);
            if (leave == null) return false;

            // Mark leave as rejected
            leave.LeaveStatus = "Rejected";
            leave.RejectReason = reason;
            leave.ApprovedBy = userName;
            leave.ApprovalDate = DateTime.Now;
            leave.Authorized = false;

            await _unitOfWork.LeaveApplications.UpdateAsync(leave);

            // ✅ Update EmployeeLeaveBalance
            var empBalance = await _unitOfWork.EmployeeLeaveBalances
                .FirstOrDefaultAsync(e => e.EmployeeID == leave.EmployeeID && e.LeaveType == leave.LeaveType  && e.Year == leave.FromDate.Year);

            if (empBalance != null)
            {
                decimal leaveDays = leave.TotalDays;
                empBalance.LeavesTaken = Math.Max(0, empBalance.LeavesTaken - leaveDays);
                empBalance.Balance += leaveDays;

                await _unitOfWork.EmployeeLeaveBalances.UpdateAsync(empBalance);
            }

            return true;
        }

        private async Task<bool> RejectIndentAsync(int id, string reason, string userName)
        {
            //var indent = await _unitOfWork.Indents.FirstOrDefaultAsync(i => i.IndentID == id);
            //if (indent == null) return false;

            //indent.ApprovalStatus = "Rejected";
            //indent.RejectReason = reason;
            //indent.ApprovedBy = userName;
            //indent.ApprovalDate = DateTime.Now;

            //await _unitOfWork.Indents.UpdateAsync(indent);
            return true;
        }

        private async Task<bool> RejectPOAsync(int id, string reason, string userName)
        {
            //var po = await _unitOfWork.PurchaseOrders.FirstOrDefaultAsync(p => p.POID == id);
            //if (po == null) return false;

            //po.ApprovalStatus = "Rejected";
            //po.RejectReason = reason;
            //po.ApprovedBy = userName;
            //po.ApprovalDate = DateTime.Now;

            //await _unitOfWork.PurchaseOrders.UpdateAsync(po);
            return true;
        }
        #endregion


        #region Bulk Operations
        public async Task<bool> BulkApproveAsync(List<ApprovalVM> records, string type, string level, string username)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                foreach (var rec in records)
                {
                    var ok = await ApproveAsync(rec, type, level, username, new UserAuthority());
                    if (!ok) { await transaction.RollbackAsync(); return false; }
                }
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "Error in BulkApproveAsync");
                return false;
            }
        }

        public async Task<bool> BulkRejectAsync(List<ApprovalVM> records, string type, string level, string reason, string username)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                foreach (var rec in records)
                {
                    var ok = await RejectAsync(rec, type, level, reason, username);
                    if (!ok) { await transaction.RollbackAsync(); return false; }
                }
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "Error in BulkRejectAsync");
                return false;
            }
        }
        #endregion


        #region Helpers
        public async Task<int> GetMaxApprovalLevelAsync(string type)
        {
            switch (type.ToLower())
            {
                case "leave":
                    return _unitOfWork.UserAuthorities.GetQueryable()
                        .Where(u => !string.IsNullOrEmpty(u.IsLeaveLevel) && u.IsLeaveLevel.StartsWith("Level"))
                        .AsEnumerable() // Forces client-side evaluation
                        .Select(u => int.Parse(u.IsLeaveLevel.Replace("Level", "")))
                        .DefaultIfEmpty(0)
                        .Max();

                //case "indent":
                //    return _unitOfWork.UserAuthorities.GetQueryable()
                //        .Where(u => !string.IsNullOrEmpty(u.IsIndentLevel) && u.IsIndentLevel.StartsWith("Level"))
                //        .AsEnumerable() // Forces client-side evaluation
                //        .Select(u => int.Parse(u.IsIndentLevel.Replace("Level", "")))
                //        .DefaultIfEmpty(0)
                //        .Max();

                //case "po":
                //    return _unitOfWork.UserAuthorities.GetQueryable()
                //        .Where(u => !string.IsNullOrEmpty(u.IsPOLevel) && u.IsPOLevel.StartsWith("Level"))
                //        .AsEnumerable() // Forces client-side evaluation
                //        .Select(u => int.Parse(u.IsPOLevel.Replace("Level", "")))
                //        .DefaultIfEmpty(0)
                //        .Max();

                default:
                    return 0;
            }
        }




        private async Task AddHistoryAsync(int recordId, string type, int level, ApprovalStatus status, string actionBy, string reason = null)
        {
            if (!Enum.TryParse(type, out ApprovalType approvalType)) return;

            var history = new ApprovalHistory
            {
                RecordId = recordId,
                ApprovalType = approvalType,
                Level = Enum.Parse<ApprovalLevel>($"Level{level}"),
                Status = status,
                ActionBy = actionBy,
                ActionDate = DateTime.Now,
                Reason = reason
            };
            await _unitOfWork.ApprovalHistories.CreateAsync(history);
        }
        #endregion
    }

}
