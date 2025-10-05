using AutoMapper;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesDC;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesDCVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.SalesService
{
    public class MfgDcService : IMfgDcService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public MfgDcService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            CurrentUserService userService,
            ILoggingService logs,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
        }


        // 🔹 Customers
        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);
        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }

        // 🔹 Contacts
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);

        // 🔹 Consignee addresses
        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
            => await _commonService.GetConsigneeAddressesAsync(custId);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);
        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);
        public async Task<Companydetails?> GetCompanyDetailsAsync()
            => await _commonService.GetCompanyDetailsAsync();

        // 🔹 Sores
        public async Task<List<Store>> GetAllIssueStoresAsync()
            => (await _commonService.GetAllIssueStoresAsync()).ToList();

        public async Task<IEnumerable<Store>> GetAllActiveStoresAsync()
            => await _commonService.GetAllActiveStoresAsync();




        // 🔹 Dc operations

        public async Task<List<MfgDcSubVM>> GetDistinctRefPoByDcIdAsync(int dcId)
        {
            return await _unitOfWork.MfgDcSubs
                .GetQueryable()
                .Where(s => s.DcId == dcId)
                .GroupBy(s => new { s.RefPoNo, s.RefPoDate })
                .Select(g => new MfgDcSubVM
                {
                    RefPoNo = g.Key.RefPoNo,
                    RefPoDate = g.Key.RefPoDate
                })
                .ToListAsync();
        }

        public async Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName)
        {
            var storeMap = await _unitOfWork.StoreMaps
                .GetQueryable()
                .FirstOrDefaultAsync(sm => sm.FormName == formName);

            if (storeMap == null)
                return (0, string.Empty);

            var store = await _unitOfWork.Stores.GetAsync(storeMap.StoreId.Value);

            return (storeMap.StoreId.Value, store?.StoreName ?? string.Empty);
        }

        public async Task<IEnumerable<MfgDcVM>> GetAllDcDetailsAsync()
        {
            try
            {
                var entities = await _unitOfWork.MfgDcs.GetAllWithIncludeAsync(q => true,
                    q => q.Customer,
                    q => q.Consignee,
                    q => q.Store,
                    q => q.MfgDcSubs);
                return _mapper.Map<IEnumerable<MfgDcVM>>(entities);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllDcDetailsAsync");
                return Enumerable.Empty<MfgDcVM>();
            }
        }

        public async Task<bool> DeleteMfgDcByDcIdAsync(int dcId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var dc = await _unitOfWork.MfgDcs
                    .GetQueryable()
                    .Include(e => e.MfgDcSubs)
                    .FirstOrDefaultAsync(e => e.DcId == dcId);

                if (dc == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in dc.MfgDcSubs)
                {
                    if (sub.RefPoSubId > 0)
                    {
                        await AdjustPoSubBalanceAsync(sub.RefPoSubId, sub.Qty, 0, "DC Deletion");
                    }
                    //else
                    //{
                    //    await UpdateCostCenterAsync(sub.CostId, false, changes);
                    //}
                }

                var deleted = await _unitOfWork.MfgDcs.DeleteAsync(dcId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Delivery challan-Outgoing",
                    action: $"Deleted Dc: {dc.DcNo}",
                    additionalInfo: $"Po Id: {dc.DcId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Dc: {dcId}");
                throw;
            }
        }
        public async Task<MfgDcVM?> GetMfgDcByDcIdAsync(int dcId)
        {
            try
            {
                var entity = await _unitOfWork.MfgDcs.GetQueryable()
                    .Include(q => q.MfgDcSubs)
                    .Include(q => q.MfgDcSubs).ThenInclude(s => s.Item)
                    .Include(q => q.Customer).ThenInclude(c => c.CustomerIndirects)
                    .Include(q => q.Store)
                    .FirstOrDefaultAsync(q => q.DcId == dcId);

                return _mapper.Map<MfgDcVM?>(entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetMfgDcByDcIdAsync({dcId})");
                return null;
            }
        }
        public async Task<int> GetPendingPoCountAsync(int custId)
        {
            return await _unitOfWork.MfgPos
                .GetQueryable()
                .Where(e => e.CustId == custId && e.PoTally == false)
                .CountAsync();
        }
        public async Task<decimal> GetPoItemBalQtyFromPoSubId(int poSubId)
        {
            try
            {
                return await _unitOfWork.MfgPoSubs.GetQueryable()
                    .Where(e => e.PoSubId == poSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for MfgPoSubId: {poSubId}");
                throw new InvalidOperationException("Failed to retrieve PO balance quantity.");
            }
        }
        public async Task<MfgDcSubVM?> GetDcSubItemDetailByDcSubIdAsync(int dcSubId)
        {
            try
            {
                return await _unitOfWork.MfgDcSubs
                    .GetQueryable()
                    .Where(q => q.DcSubId == dcSubId)
                    .Select(q => new MfgDcSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Dc sub item detail for DcSubId: {dcSubId}");
                throw new InvalidOperationException("Failed to retrieve DC sub-item details.");
            }
        }
        public async Task UpdateItemCancelAsync(MfgDcSubVM subItem)
        {
            if (subItem == null)
                throw new ArgumentNullException(nameof(subItem), "Subitem cannot be null.");

            if (subItem.DcSubId == 0)
                throw new ArgumentException("Cannot update unsaved subitem.");

            try
            {
                var entity = await _unitOfWork.MfgDcSubs
                    .FirstOrDefaultAsync(x => x.DcSubId == subItem.DcSubId);

                if (entity == null)
                    throw new KeyNotFoundException($"Subitem with DcSubId {subItem.DcSubId} not found.");

                entity.ItemCancel = subItem.ItemCancel;

                await _unitOfWork.MfgDcSubs.UpdateAsync(entity);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in UpdateItemCancelAsync for ItemCode {subItem.ItemCode}");
                throw;
            }
        }
        public async Task<List<MfgDcSubVM>> GetDcSubByDcIdAsync(int dcId)
        {
            try
            {
                var subs = await _unitOfWork.MfgDcSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Include(s => s.CostCenter)
                    .Where(s => s.DcId == dcId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<MfgDcSubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Manufacturing DC items for DcId: {dcId}");
                throw new InvalidOperationException("Failed to retrieve Manufacturing DC sub-items. Please try again.");
            }
        }

        public async Task<MfgDcVM> UpsertDCAsync(MfgDcVM mfgDcVM)
        {
            if (mfgDcVM == null)
                throw new ArgumentNullException(nameof(mfgDcVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                MfgDc entity;

                if (mfgDcVM.DcId == 0)
                {
                    entity = _mapper.Map<MfgDc>(mfgDcVM);
                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.MfgDcSubs = mfgDcVM.MfgDcSubVMs.Select(s => _mapper.Map<MfgDcSub>(s)).ToList();

                    await _unitOfWork.MfgDcs.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var subVM in mfgDcVM.MfgDcSubVMs)
                    {
                        if (subVM.RefPoSubId > 0)
                            await AdjustPoSubBalanceAsync(subVM.RefPoSubId, 0, subVM.Qty ?? 0, "Dc Creation");
                        //else
                        //    await UpdateCostCenterAsync(subVM.CostId, true, changes);
                    }

                    changes.AppendLine("Manufacturing DC Created.");
                }
                else
                {
                    entity = await _unitOfWork.MfgDcs.GetQueryable()
                        .Include(q => q.MfgDcSubs)
                        .FirstOrDefaultAsync(q => q.DcId == mfgDcVM.DcId)
                        ?? throw new InvalidOperationException("DC not found.");

                    var parentChanges = GetPropertyChanges(entity, mfgDcVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(mfgDcVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, mfgDcVM.MfgDcSubVMs, changes);

                    changes.AppendLine("Manufacturing DC Updated.");
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await LogChangesAsync(changes, mfgDcVM.DcId == 0 ? "Manufacturing Dc Created" : "Manufacturing DC  Updated");

                var savedEntity = await _unitOfWork.MfgDcs.GetQueryable()
                    .Include(q => q.MfgDcSubs).ThenInclude(s => s.Item)
                    .Include(q => q.Customer)
                    .Include(q => q.Store)
                    .FirstOrDefaultAsync(q => q.DcId == entity.DcId);

                return _mapper.Map<MfgDcVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert Manufacturing DC: {mfgDcVM.DcNo}");
                throw new InvalidOperationException("Failed to save Manufacturing DC. Please try again.");
            }
        }
        private async Task HandleChildUpdatesAsync(MfgDc existingDc, List<MfgDcSubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingDc.MfgDcSubs.Select(s => s.DcSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.DcSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingDc.MfgDcSubs.Where(s => !incomingSubIds.Contains(s.DcSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - DcSubId: {sub.DcSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.MfgDcSubs.DeleteAsync(sub.DcSubId);
                await _unitOfWork.SaveAsync();

                if (sub.RefPoSubId > 0)
                    await AdjustPoSubBalanceAsync(sub.RefPoSubId, sub.Qty, 0, "Dc Deletion");
                //else
                //    await UpdateCostCenterAsync(sub.CostId, false, changes);
            }

            // ADD or UPDATE children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.DcSubId == 0)
                {
                    var newSub = _mapper.Map<MfgDcSub>(subVM);
                    newSub.DcId = existingDc.DcId;
                    await _unitOfWork.MfgDcSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");

                    if (subVM.RefPoSubId > 0)
                        await AdjustPoSubBalanceAsync(subVM.RefPoSubId, 0, subVM.Qty ?? 0, "Dc Creation");
                    //else
                    //    await UpdateCostCenterAsync(subVM.CostId, true, changes);
                }
                else
                {
                    var existingSub = existingDc.MfgDcSubs.FirstOrDefault(s => s.DcSubId == subVM.DcSubId);
                    if (existingSub != null)
                    {
                        //if ((existingSub.CostId != subVM.CostId) && (existingSub.RefPoSubId == null || existingSub.RefPoSubId == 0))
                        //    await UpdateCostCenterAsync(existingSub.CostId, false, changes);

                        if (subVM.RefPoSubId > 0)
                            await AdjustPoSubBalanceAsync(subVM.RefPoSubId, existingSub.Qty, subVM.Qty ?? 0, "Dc Update");

                        //if ((subVM.CostId > 0) && (subVM.RefPoSubId == null || subVM.RefPoSubId == 0))
                        //    await UpdateCostCenterAsync(subVM.CostId, true, changes);

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }

        private async Task AdjustPoSubBalanceAsync(int? refPoSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refPoSubId.HasValue || refPoSubId == 0) return;

                var isOpenPo = await _unitOfWork.MfgPoSubs
                                .GetQueryable()
                                .Where(s => s.PoSubId == refPoSubId)
                                .Join(_unitOfWork.MfgPos.GetQueryable(),
                                        sub => sub.PoId,
                                        po => po.PoId,
                                        (sub, po) => po.IsOpenPO)
                                .FirstOrDefaultAsync();

                if(!isOpenPo)
                {
                    var poSub = await _unitOfWork.MfgPoSubs.GetAsync(refPoSubId.Value);
                    if (poSub == null) return;

                    if (oldQty > 0)
                        poSub.BalQty += oldQty;

                    if (newQty > poSub.BalQty)
                        throw new InvalidOperationException($"{context}: Qty cannot exceed Quote BalQty.");

                    if (newQty > 0)
                        poSub.BalQty -= newQty;

                    await _unitOfWork.MfgPoSubs.UpdateAsync(poSub);
                    await _unitOfWork.SaveAsync();

                    // ✅ Calculate total BalQty for the parent PO
                    var totalBalQty = await _unitOfWork.MfgPoSubs
                        .GetQueryable()
                        .Where(e => e.PoId == poSub.PoId)
                        .SumAsync(e => e.BalQty);

                    var po = await _unitOfWork.MfgPos.GetAsync(poSub.PoId);
                    if (po != null)
                    {
                        po.PoTally = (totalBalQty == 0); // Tally only if all BalQty consumed
                        await _unitOfWork.MfgPos.UpdateAsync(po);
                        await _unitOfWork.SaveAsync();
                    }
                }

            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustPOBalance] Validation failed in {context}");
                throw; // rethrow so UI/business logic can show proper error
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustPoBalance] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to adjust Po balance. Please contact support.");
            }
        }

        // Get property changes for logging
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

        // Logging
        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            if (changes.Length == 0) return;

            await _logs.LogUserAction(
                UserName: await _currentUserService.GetUsernameAsync(),
                Machine: _currentUserService.MachineName,
                IP_Address: _currentUserService.IpAddress,
                screen: "Enquiry Sales",
                action: action,
                additionalInfo: changes.ToString()
            );
        }
        public async Task DeleteAndResequenceAsync(MfgDcSubVM subitem, MfgDcVM dcVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.DcSubId > 0) // persisted subitem
                {
                    var entity = await _unitOfWork.MfgDcSubs.GetAsync(subitem.DcSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Restore balance qty
                    if (entity.RefPoSubId > 0)
                    {
                        await AdjustPoSubBalanceAsync(subitem.RefPoSubId, entity.Qty, 0, "Dc Deletion");
                    }
                    //else
                    //{
                    //    await UpdateCostCenterAsync(subitem.CostId, false, changes);
                    //}

                    // Delete from DB
                    await _unitOfWork.MfgDcSubs.DeleteAsync(entity.DcSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Mfg Dc",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"PO No: {dcVM?.DcNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    dcVM.MfgDcSubVMs.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.MfgDcSubs
                    .GetQueryable()
                    .Where(x => x.DcId == dcVM.DcId)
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

        public async Task<List<Dictionary<string, object>>> GetPoDetailsByCustId(int custId)
        {
            try
            {
                var result = await (from p in _unitOfWork.MfgPos.GetQueryable()
                                    join ps in _unitOfWork.MfgPoSubs.GetQueryable()
                                        on p.PoId equals ps.PoId
                                    where p.CustId == custId
                                          && !p.PoTally
                                          && !p.PoCancl
                                    select new
                                    {
                                        ps.PoSubId,
                                        p.IsOpenPO,
                                        p.PONo,
                                        p.Suffix,
                                        p.PODate,
                                        ps.LineNo,
                                        ps.ItemId,
                                        ps.Item.ItemCode,
                                        ps.Item.ItemName,
                                        ps.Item.MeasureUnit,
                                        ps.Item.HSNCode,
                                        ps.Qty,
                                        ps.BalQty,
                                        ps.UnitPrice,
                                        ps.DueDate,
                                        CostCenterId = ps.CostId == 0 ? (int?)null : ps.CostId,
                                        ps.CostCenter.ProjectNo,
                                        p.MainRemark
                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["PoSubId"] = r.PoSubId,
                    ["IsOpenPo"] = r.IsOpenPO ? "Yes" : "No",
                    ["PoNo"] = r.PONo,
                    ["Suffix"] = r.Suffix,
                    ["PoDate"] = r.PODate,
                    ["LineId"] = r.LineNo,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.MeasureUnit ?? string.Empty,
                    ["HSNCode"] = r.HSNCode ?? string.Empty,
                    ["Qty"] = r.Qty,
                    ["BalQty"] = r.BalQty,
                    ["UnitPrice"] = r.UnitPrice,
                    ["PoDuedate"] = r.DueDate,
                    ["CostCenterId"] = r.CostCenterId,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                    ["Remark"] = r.MainRemark ?? string.Empty,
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching PO details for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve PO details. Please try again.");
            }
        }

        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int custId)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    rate = await (from qs in _unitOfWork.MfgPoSubs.GetQueryable()
                                  join q in _unitOfWork.MfgPos.GetQueryable() on qs.PoId equals q.PoId
                                  where qs.ItemId == itemId && q.CustId == custId
                                  orderby q.PoId descending
                                  select qs.UnitPrice)
                                    .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.MfgPoSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.PoSubId descending
                                      select qs.UnitPrice)
                                        .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId && isub.CustomerId == custId
                                      select isub.Rate)
                                        .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from i in _unitOfWork.ItemRepositories.GetQueryable()
                                      where i.ItemId == itemId
                                      select i.Rate)
                                        .FirstOrDefaultAsync();
                    }

                    result[itemId] = rate;
                }

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching bulk last unit prices for CustId: {custId}");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }


        public async Task<bool> IsOpenPoAsync(int poSubId)
        {
            return await _unitOfWork.MfgPoSubs
                .GetQueryable()
                .Where(s => s.PoSubId == poSubId)
                .Join(_unitOfWork.MfgPos.GetQueryable(),
                      sub => sub.PoId,
                      po => po.PoId,
                      (sub, po) => po.IsOpenPO)
                .FirstOrDefaultAsync();
        }



    }

}
