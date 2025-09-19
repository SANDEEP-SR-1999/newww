using AutoMapper;
using AutoMapper.QueryableExtensions;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesEnquiryVM;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MudBlazor.Icons;

namespace IQSMART.Shared.BusinessLayer.BusinessService.SalesService
{
    public class EnquirySalesService : IEnquirySalesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly ICommonService _commonService;

        private readonly IMapper _mapper;


        public EnquirySalesService(IUnitOfWork unitOfWork, ILoggingService loggingService, 
            CurrentUserService currentUserService,ICommonService commonService,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
            _commonService = commonService;
            _mapper = mapper;
        }


        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
          => await _commonService.GetItemByItemIdAsync(itemId);

        public async Task<Companydetails> get_Companydetails()
            =>  await _commonService.get_Companydetails();

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();
        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);

        // 🔹 Contacts
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);

        // 🔹 Cost Center
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int CustId, HashSet<int> usedCostCenterIds)
             => await _commonService.GetCostCenterDetailsByCustId(CustId, usedCostCenterIds);

        // 🔹 Correspondenece Attachments 
        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);






        //Enquiry Related

        public async Task<EnquirySalesVM?> GetEnquiryDetailsByEnqId(int EnquiryId)
        {
            var entity = await _unitOfWork.EnquirySaless
                .GetQueryable()
                .Include(q => q.EnquirySalesSub)
                    .ThenInclude(s => s.Item)
                .Include(q => q.EnquirySalesSub)
                    .ThenInclude(s => s.CostCenter)
                .Include(q => q.Customer)
                    .ThenInclude(c => c.ContactPersons)
                .FirstOrDefaultAsync(q => q.EnquiryId == EnquiryId);

            return _mapper.Map<EnquirySalesVM?>(entity);
        }

        public async Task<string> GetPrefixFromDb()
        {
            try
            {
                var prefix = await _unitOfWork.EnquirySaless.GetQueryable()
                            .AsNoTracking()
                            .OrderByDescending(q => q.EnquiryId)
                            .Select(q => q.Prefix)
                            .FirstOrDefaultAsync();

                return prefix ?? string.Empty;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GetPrefixFromDb()");
                return string.Empty;
            }
        }

        public async Task<EnquirySalesVM> UpsertEnquirySales(EnquirySalesVM vm)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                EnquirySales entity;

                if (vm.EnquiryId == 0)
                {
                    // ================== INSERT ==================
                    entity = _mapper.Map<EnquirySales>(vm);

                    if (await IsDuplicateEnquiryNoAsync(entity.EnquiryNo, entity.EnquiryId, entity.CustId))
                        throw new InvalidOperationException("Enquiry No already exists.");

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.EnquirySalesSub = vm.EnquirySalesSubVM
                        .Select(s => _mapper.Map<EnquirySalesSub>(s))
                        .ToList();

                    await _unitOfWork.EnquirySaless.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Enquiry Created by {currentUser}. Enquiry Number: {entity.EnquiryNo}");

                    foreach (var subvm in vm.EnquirySalesSubVM)
                    {
                        changes.AppendLine($"Child Added - ItemCode: {subvm.ItemCode}, Qty: {subvm.Qty}");
                        await UpdateCostCenterAssignmentAsync(subvm.CostCenterId, true, changes);
                    }
                }
                else
                {
                    // ================== UPDATE ==================
                    var existingEnquiry = await _unitOfWork.EnquirySaless
                        .GetQueryable()
                        .Include(e => e.EnquirySalesSub)
                        .FirstOrDefaultAsync(e => e.EnquiryId == vm.EnquiryId)
                        ?? throw new InvalidOperationException("Enquiry not found.");

                    // --- Parent Changes ---
                    var parentChanges = GetPropertyChanges(existingEnquiry, vm);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(vm, existingEnquiry);
                    existingEnquiry.ModifiedBy = currentUser;
                    existingEnquiry.ModifiedDate = now;

                    var existingSubIds = existingEnquiry.EnquirySalesSub.Select(s => s.EnquirySubId).ToHashSet();
                    var incomingSubIds = vm.EnquirySalesSubVM.Select(s => s.EnquirySubId).ToHashSet();

                    // --- Delete removed children ---
                    foreach (var sub in existingEnquiry.EnquirySalesSub.Where(s => !incomingSubIds.Contains(s.EnquirySubId)).ToList())
                    {
                        changes.AppendLine($"Child Deleted - EnquirySubId: {sub.EnquirySubId}, Item: {sub.Item?.ItemCode}");
                        await _unitOfWork.EnquirySalesSubs.DeleteAsync(sub.EnquirySubId);

                        await UpdateCostCenterAssignmentAsync(sub.CostCenterId, false, changes);
                    }

                    // --- Add or Update children ---
                    foreach (var subVM in vm.EnquirySalesSubVM)
                    {
                        if (subVM.EnquirySubId == 0)
                        {
                            var newSub = _mapper.Map<EnquirySalesSub>(subVM);
                            newSub.EnquiryId = existingEnquiry.EnquiryId;
                            await _unitOfWork.EnquirySalesSubs.CreateAsync(newSub);

                            changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");
                            await UpdateCostCenterAssignmentAsync(subVM.CostCenterId, true, changes);
                        }
                        else
                        {
                            var existingSub = existingEnquiry.EnquirySalesSub.FirstOrDefault(s => s.EnquirySubId == subVM.EnquirySubId);
                            if (existingSub != null)
                            {
                                var subChanges = GetPropertyChanges(existingSub, subVM);
                                if (!string.IsNullOrEmpty(subChanges))
                                    changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                                _mapper.Map(subVM, existingSub);

                                await UpdateCostCenterAssignmentAsync(subVM.CostCenterId, true, changes);
                            }
                        }
                    }

                    entity = existingEnquiry;
                    await _unitOfWork.SaveAsync();
                }

                await transaction.CommitAsync();

                // --- Logging all changes ---
                await LogChangesAsync(changes, vm.EnquiryId == 0 ? "Enquiry Sales Created" : "Enquiry Sales Updated");

                // --- Return saved entity with navigation properties ---
                var savedEntity = await _unitOfWork.EnquirySaless
                    .GetQueryable()
                    .Include(e => e.EnquirySalesSub).ThenInclude(s => s.Item)
                    .Include(e => e.EnquirySalesSub).ThenInclude(s => s.CostCenter)
                    .Include(e => e.Customer)
                    .FirstOrDefaultAsync(e => e.EnquiryId == entity.EnquiryId);

                return _mapper.Map<EnquirySalesVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Error in {nameof(UpsertEnquirySales)}");
                throw;
            }
        }

        private async Task UpdateCostCenterAssignmentAsync(int? costCenterId, bool assign, StringBuilder changes)
        {
            if (!costCenterId.HasValue) return;

            var cost = await _unitOfWork.CostCenters.GetAsync(costCenterId.Value);
            if (cost != null && cost.AssToEnq != assign)
            {
                cost.AssToEnq = assign;
                await _unitOfWork.CostCenters.UpdateAsync(cost);
                await _unitOfWork.SaveAsync();
                changes.AppendLine($"CostCenter Updated - ProjectNo {cost.ProjectNo}: AssToEnq set to '{assign}'");
            }
        }


        // Helper: safely get property changes between Entity and VM
        private string GetPropertyChanges<TSource, TTarget>(TSource entity, TTarget vm)
        {
            var sb = new StringBuilder();
            foreach (var prop in typeof(TSource).GetProperties())
            {
                var vmProp = typeof(TTarget).GetProperty(prop.Name);
                if (vmProp == null) continue;

                var oldVal = prop.GetValue(entity)?.ToString() ?? "null";
                var newVal = vmProp.GetValue(vm)?.ToString() ?? "null";

                if (oldVal != newVal)
                    sb.AppendLine($"{prop.Name}: '{oldVal}' → '{newVal}'");
            }
            return sb.ToString();
        }

        // Logging method
        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            if (changes.Length > 0)
            {
                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Enquiry Sales",
                    action: action,
                    additionalInfo: changes.ToString()
                );
            }
        }


        public async Task<bool> IsDuplicateEnquiryNoAsync(string enquiryNo, int? enquiryId = null, int? custId = null)
        {
            try
            {

                var exists = await _unitOfWork.EnquirySaless
                    .AnyAsync(e =>
                        e.EnquiryNo == enquiryNo &&
                        (!enquiryId.HasValue || e.EnquiryId != enquiryId) &&
                        (!custId.HasValue || e.CustId == custId));

                return exists;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to check duplicate EnquiryNo '{enquiryNo}' in IsDuplicateEnquiryNoAsync for EnquiryId: {enquiryId}, CustId: {custId}"
                );
                throw;
            }
        }

        public async Task DeleteEnqSubItemAndResequenceAsync(EnquirySalesSubVM subitem, EnquirySalesVM enquiry)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if (subitem.EnquirySubId > 0) // persisted subitem
                {
                    var entity = await _unitOfWork.EnquirySalesSubs.GetAsync(subitem.EnquirySubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    if (entity.CostCenterId > 0 || entity.CostCenterId != null)
                    {
                        var  costCenter = await _unitOfWork.CostCenters.GetAsync(entity.CostCenterId.Value);
                        if (costCenter != null)
                        {
                            costCenter.AssToEnq = false;
                            await _unitOfWork.CostCenters.UpdateAsync(costCenter);
                            await _unitOfWork.SaveAsync();
                        }   
                    }

                    // Delete from DB
                    await _unitOfWork.EnquirySalesSubs.DeleteAsync(entity.EnquirySubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _loggingService.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Mfg Quote",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"Quotation No: {enquiry?.EnquiryNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    enquiry.EnquirySalesSubVM.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.EnquirySalesSubs
                    .GetQueryable()
                    .Where(x => x.EnquiryId == enquiry.EnquiryId)
                    .OrderBy(x => x.SlNo)
                    .ToListAsync();

                int slno = 1;
                foreach (var item in remaining)
                {
                    item.SlNo = slno++;
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<EnquirySalesSubVM>> GetEnqSubByEnquiryIdAsync(int enqId)
        {
            var subs = await _unitOfWork.EnquirySalesSubs
                .GetQueryable()
                .Include(s => s.Item)
                .Include(s => s.CostCenter)
                .Where(s => s.EnquiryId == enqId)
                .OrderBy(s => s.SlNo)
                .ToListAsync();

            return _mapper.Map<List<EnquirySalesSubVM>>(subs);
        }

        public async Task<IEnumerable<EnquirySalesVM>> GetAllEnquirySalesAsync()
        {
            return await _unitOfWork.EnquirySaless
                .GetQueryable()
                .Include(e => e.Customer)
                .OrderByDescending(c => c.EnquiryId)
                .ProjectTo<EnquirySalesVM>(_mapper.ConfigurationProvider) // ✅ maps in SQL
                .ToListAsync();
        }

        public async Task<bool> HasAnyQuotationTransactionMadeAsync(int enquiryId)
        {
            var enquirySubIds = await _unitOfWork.EnquirySalesSubs
                .GetQueryable()
                .Where(s => s.EnquiryId == enquiryId)
                .Select(s => s.EnquirySubId)
                .ToListAsync();

            if (!enquirySubIds.Any())
                return false;

            return await _unitOfWork.MfgQuoteSubs
                .GetQueryable()
                .AnyAsync(qs => qs.RefEnqSubId.HasValue
                             && enquirySubIds.Contains(qs.RefEnqSubId.Value));

        }

        public async Task<bool> DeleteEnquiryAsync(int enquiryId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var enquiry = await _unitOfWork.EnquirySaless
                    .FirstOrDefaultAsync(e => e.EnquiryId == enquiryId);

                if (enquiry == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in enquiry.EnquirySalesSub)
                {
                    await UpdateCostCenterAssignmentAsync(sub.CostCenterId, false, changes);
                }

                var deleted = await _unitOfWork.EnquirySaless.DeleteAsync(enquiryId);
                if (!deleted)
                    return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "EnquirySales List",
                    action: $"Deleted EnquirySales: {enquiry.EnquiryNo}",
                    additionalInfo: $"Enquiry Id: {enquiry.EnquiryId}{Environment.NewLine}{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to delete EnquirySales in DeleteEnquiryAsync for EnquiryId: {enquiryId}"
                );
                throw;
            }
        }


        public async Task<EnquirySalesSub> GetEnqSubItemDetailByEnqSubIdAsync(int subEnqId)
        {
            if (subEnqId <= 0)
                return null;
            var entity = await _unitOfWork.EnquirySalesSubs.GetAsync(subEnqId);
            return entity;
        }

    }

}
