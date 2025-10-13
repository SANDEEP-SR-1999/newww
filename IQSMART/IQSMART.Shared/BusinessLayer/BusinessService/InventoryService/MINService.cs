using AutoMapper;
using DocumentFormat.OpenXml.Vml.Office;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.Data.Inventory_Stock_;
using IQSMART.Shared.Data.Inventory_Stock_.MaterialIssueNote;
using IQSMART.Shared.Data.Inventory_Stock_.StoreTransferNote;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.InventoryStockRepository;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel.MaterialIssueNoteVM;
using IQSMART.Shared.ViewModels.InventoryViewModel.SCNGenViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.InventoryService
{
    public class MINService : IMINService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly IStockManagerService _stockManagerService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public MINService(
            IUnitOfWork unitOfWork,
            IStockManagerService stockManagerService,
            ICommonService commonService,
            CurrentUserService userService,
            ILoggingService logs,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _stockManagerService = stockManagerService;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
        }

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        // 🔹 Correspondence Attachments Count
        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);
        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);

        // 🔹 Stores
        public async Task<IEnumerable<Store>> GetAllActiveStoresAsync()
           => await _commonService.GetAllActiveStoresAsync();

        public async Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName)
            => await _commonService.GetMappedStoreForFormAsync(formName);

        // 🔹 Assembly/ Sub assembly Related
        public async Task<List<ItemVM>> GetAllAssembliesAsync()
            => await _commonService.GetAllAssembliesAsync();

        public async Task<List<ItemVM>> GetAllSubAssembliesAsync()
            => await _commonService.GetAllSubAssembliesAsync();

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        //Stock
        public async Task<Dictionary<int, decimal>> GetStockForItemsAsync(IEnumerable<int> itemIds, int storeId)
        {
            return await _stockManagerService.GetStockForItemsAsync(itemIds, storeId);
        }



        // 🔹 Customers

        public async Task<bool> GetLineIdByCustomerAsync(int custId)
        {
            return await _commonService.GetLineIdByCustomerAsync(custId);
        }
        public async Task<List<CustomerVM>> GetCustomersAsync(int? custId = null)
        {
            if (custId.HasValue && custId.Value > 0)
            {
                var customer = await _commonService.GetCustomerByIdAsync(custId.Value);
                return customer != null ? new List<CustomerVM> { customer } : new List<CustomerVM>();
            }
            return await _commonService.GetAllActiveCustomersAsync();
        }
        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }
        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);


        // 🔹 Terms
        public async Task<List<TermsAndConditions>> GetTermsAsync()
            => await _commonService.GetAllActiveTermsAsync();
        // 🔹 Currency
        public async Task<List<Currency>> GetCurrenciesAsync()
            => (await _commonService.GetCurrenciesAsync()).ToList();
        public async Task<Currency?> GetCurrencyByIdAsync(int currId)
            => (await _commonService.GetCurrencyByIdAsync(currId));
        // 🔹 Get latest currency rate (from CurrencyToday Service)
        public async Task<decimal?> GetLatestCurrencyValueAsync(int currId)
            => await _commonService.GetLatestCurrencyValueAsync(currId);


        // 🔹 Contacts
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);

        // 🔹 Consignee addresses
        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
            => await _commonService.GetConsigneeAddressesAsync(custId);

        // CostCeneter
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        public async Task<List<CostCenterVM>> GetAllCostCenterDetails()
           => await _commonService.GetAllCostCenterDetails();


        public async Task<Companydetails?> GetCompanyDetailsAsync()
            => await _commonService.GetCompanyDetailsAsync();
        public async Task<bool> CheckAssemblyExistsAsync(int itemId)
        {
            try
            {
                if (itemId <= 0)
                    throw new ArgumentException("Invalid ItemId. Must be greater than zero.", nameof(itemId));

                return await _unitOfWork.AssmblyDefs
                    .AnyAsync(a => a.AssmblyID == itemId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error checking Assembly existence for ItemId: {itemId}");
                throw;
            }
        }



        // 🔹 Material Issue Note Operations operations

        public async Task<List<string>> GetAllExistingUserNamesinMINAsync()
        {
            var result = await _unitOfWork.MINs.GetQueryable()
                         .Select(m => m.ToWhom)
                         .Distinct()
                         .ToListAsync();
            return result;
        }

        public async Task<IEnumerable<MaterialIssNoteVM>> GetAllMINDetailsAsync()
        {
            try
            {
                var entities = await _unitOfWork.MINs.GetAllWithIncludeAsync(q => true,
                    q => q.Store,
                    q => q.AssyItem,
                    q => q.SubAssyItem,
                    q => q.MaterialIssNoteSubs);
                return _mapper.Map<IEnumerable<MaterialIssNoteVM>>(entities);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllMINDetailsAsync");
                return Enumerable.Empty<MaterialIssNoteVM>();
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteMINAsync(int minId)
        {
            try
            {
                var minSubIds = await _unitOfWork.MINSubs
                    .GetQueryable()
                    .Where(s => s.MINId == minId)
                    .Select(s => s.MINSubId)
                    .ToListAsync();

                if (!minSubIds.Any())
                    return (true, "Material Issue Note can be safely deleted.");


                //// Check Performa Invoice
                //bool hasPerformaInv = await _unitOfWork.PerformaInvSubs
                //    .GetQueryable()
                //    .AnyAsync(qs => qs.RefPoSubId.HasValue && poSubIds.Contains(qs.RefPoSubId.Value));
                //if (hasPerformaInv)
                //    return (false, "Cannot delete this Purchase Order as a Performa Invoice transaction exists.");


                //// Check Sales DC
                //bool hasDcTrans = await _unitOfWork.MfgDcSubs
                //    .GetQueryable()
                //    .AnyAsync(qs => qs.RefPoSubId.HasValue && poSubIds.Contains(qs.RefPoSubId.Value));
                //if (hasDcTrans)
                //    return (false, "Cannot delete this Purchase Order as a Sales DC transaction exists.");


                return (true, "Material Issue Note can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteMINAsync for MINId: {minId}");
                throw new Exception("Error checking Material Issue Note delete eligibility", ex);
            }
        }

        public async Task<bool> DeleteMINByMINIdAsync(int minId, int screenCode)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var min = await _unitOfWork.MINs
                    .GetQueryable()
                    .Include(e => e.MaterialIssNoteSubs)
                    .FirstOrDefaultAsync(e => e.MINId == minId);

                if (min == null)
                    return false;

                var changes = new StringBuilder();

                if (min.MaterialIssNoteSubs != null && min.MaterialIssNoteSubs.Any())
                {
                    foreach (var sub in min.MaterialIssNoteSubs.ToList())
                    {
                        await DeleteStockIssueAndTrackAsync(sub.MINSubId, sub.ItemId.Value, screenCode);

                        await _unitOfWork.MINSubs.DeleteAsync(sub);
                        changes.AppendLine($"Deleted Sub Item: {sub.ItemId}, Qty: {sub.IssueQty}");
                    }
                }

                await _unitOfWork.MINs.DeleteAsync(min);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Material Issue Note (Reduction)",
                    action: $"Deleted MIN No: {min.IssueNo}",
                    additionalInfo: $"MIN Id: {min.MINId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete MIN: {minId}");
                throw;
            }
        }

        public async Task<MaterialIssNoteVM?> GetMINByMINIdAsync(int minId)
        {
            try
            {
                // 1️⃣ Load MIN with sub-items
                var existingMIN = await _unitOfWork.MINs.GetQueryable()
                    .Where(m => m.MINId == minId)
                    .Select(m => new MaterialIssNoteVM
                    {
                        MINId = m.MINId,
                        IssueNo = m.IssueNo,
                        Suffix = m.Suffix,
                        IssueDate = m.IssueDate,
                        StoreIssId = m.StoreIssId,
                        IsWithBom = m.IsWithBom,
                        StoreIssName = m.Store != null ? m.Store.StoreName : null,
                        AssyId = m.AssyId,
                        AssyItemCode = m.AssyItem != null ? m.AssyItem.ItemCode : null,
                        AssyItemName = m.AssyItem != null ? m.AssyItem.ItemName : null,
                        SubAssyId = m.SubAssyId,
                        SubAssyItemCode = m.SubAssyItem != null ? m.SubAssyItem.ItemCode : null,
                        SubAssyItemName = m.SubAssyItem != null ? m.SubAssyItem.ItemName : null,
                        ReqQty = m.ReqQty,
                        ToWhom = m.ToWhom,
                        MainRemark = m.MainRemark,
                        CreatedBy = m.CreatedBy,
                        CreatedDate = m.CreatedDate,
                        ModifiedBy = m.ModifiedBy,
                        ModifiedDate = m.ModifiedDate,
                        MaterialIssNoteSubVMs = m.MaterialIssNoteSubs.Select(s => new MaterialIssNoteSubVM
                        {
                            MINSubId = s.MINSubId,
                            MINId = s.MINId,
                            SlNo = s.SlNo,
                            ItemId = s.ItemId,
                            ItemCode = s.Item != null ? s.Item.ItemCode : null,
                            ItemName = s.Item != null ? s.Item.ItemName : null,
                            UOM = s.Item != null ? s.Item.MeasureUnit : null,
                            IssueQty = s.IssueQty,
                            UnitPrice = s.UnitPrice,
                            StockQty = 0m,
                            Remark = s.Remark,
                            BatchNo = s.BatchNo,
                            Make = s.Make,
                            RackNo = s.RackNo,
                            CostId = s.CostId,
                            ProjectNo = s.CostCenter != null ? s.CostCenter.ProjectNo : null,
                            IsEditable = false
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (existingMIN == null)
                    return null;

                var itemIds = existingMIN.MaterialIssNoteSubVMs
                    .Where(s => s.ItemId.HasValue)
                    .Select(s => s.ItemId!.Value)
                    .Distinct()
                    .ToList();

                if (itemIds.Any() && existingMIN.StoreIssId.HasValue)
                {
                    var stockDict = await _stockManagerService.GetStockForItemsAsync(itemIds, existingMIN.StoreIssId.Value);

                    foreach (var sub in existingMIN.MaterialIssNoteSubVMs)
                    {
                        if (sub.ItemId.HasValue && stockDict.TryGetValue(sub.ItemId.Value, out var qty))
                            sub.StockQty = qty;
                        else
                            sub.StockQty = 0m;
                    }
                }

                return existingMIN;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetMINByMINIdAsync({minId}) failed.");
                return null;
            }
        }

        public async Task<string> GetMINIssueNumberAsync(string suffix)
        {
            try
            {
                var lastSCN = await _unitOfWork.MINs
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.IssueNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastSCN != null)
                {
                    var parts = lastSCN.IssueNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating MIN number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate MIN number.");
            }
        }

        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    rate = await (from ss in _unitOfWork.MINSubs.GetQueryable()
                                  where ss.ItemId == itemId
                                  orderby ss.MINSubId descending
                                  select ss.UnitPrice)
                                    .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId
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
                await _logs.LogDeveloperError(ex, $"Error fetching bulk last unit prices for ItemId: {itemIds}");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }
        public async Task<List<MaterialIssNoteSubVM>> GetAssemblyRelatedItemsAsync(int assyId, decimal ReqQty, int storeId)
        {
            // Get all assembly items with related PartItem
            var assemblyItems = await _unitOfWork.AssmblyDefs.GetQueryable()
                .Include(ad => ad.PartItem)
                .Where(ad => ad.AssmblyID == assyId)
                .ToListAsync();

            var itemIds = assemblyItems
                          .Where(ad => ad.PartItem != null)
                          .Select(ad => ad.PartItem.ItemId)
                          .Distinct()
                          .ToList();

            var stockDict = await _stockManagerService.GetStockForItemsAsync(itemIds, storeId);

            return assemblyItems
               .Where(ad => ad.PartItem != null)
               .Select(ad => new MaterialIssNoteSubVM
               {
                   ItemId = ad.PartItem?.ItemId,
                   ItemCode = ad.PartItem?.ItemCode,
                   ItemName = ad.PartItem?.ItemName,
                   UOM = ad.PartItem?.MeasureUnit,
                   UtlQty = ad.UtilQty,
                   IssueQty = ad.UtilQty * ReqQty,
                   UnitPrice = ad.PartItem?.Rate,
                   BatchNo = null,
                   RackNo = ad.PartItem?.RackNo,
                   Make = ad.PartItem?.Make,
                   Remark = null,
                   StockQty = stockDict.TryGetValue(ad.PartItem.ItemId, out var stockQty) ? stockQty : 0m
               })
               .ToList();
        }


        public async Task<MaterialIssNoteSubVM?> GetMINSubItemDetailByMINSubIdAsync(int minSubId)
        {
            try
            {
                return await _unitOfWork.MINSubs
                    .GetQueryable()
                    .Where(q => q.MINSubId == minSubId)
                    .Select(q => new MaterialIssNoteSubVM
                    {
                        IssueQty = q.IssueQty,
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching scn sub item detail for MinSubid: {minSubId}");
                throw new InvalidOperationException("Failed to retrieve Min sub-item details.");
            }
        }

        public async Task DeleteAndResequenceAsync(MaterialIssNoteSubVM subitem, MaterialIssNoteVM minVM, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.MINSubId > 0) // persisted subitem
                {
                    var existingMINSubItem = await _unitOfWork.MINSubs.GetAsync(subitem.MINSubId);
                    if (existingMINSubItem == null)
                        throw new InvalidOperationException("Sub item not found.");

                    //Delete StockIssue AndTrack And BalUpdate
                    await DeleteStockIssueAndTrackAsync(existingMINSubItem.MINSubId, existingMINSubItem.ItemId.Value, screenCode);

                    // Delete from DB
                    await _unitOfWork.MINSubs.DeleteAsync(existingMINSubItem);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Material Issue Note",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"MIN No: {minVM?.IssueNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    minVM.MaterialIssNoteSubVMs.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.MINSubs
                    .GetQueryable()
                    .Where(x => x.MINId == minVM.MINId)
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

        private async Task DeleteStockIssueAndTrackAsync(int minSubId, int itemId, int screenCode)
        {
            var issueId = await _unitOfWork.StockIssues
                .GetQueryable()
                .Where(s => s.SubItemRefID == minSubId && s.ItemId == itemId && s.ScreenCode == screenCode)
                .Select(s => s.IssueId)
                .FirstOrDefaultAsync();

            if (issueId > 0)
                await _stockManagerService.DeleteStockIssueAsync(issueId);

            await _unitOfWork.SaveAsync();
        }

        public async Task<List<MaterialIssNoteSubVM>> GetMINSubByMINIdAsync(int minId, int storeId)
        {
            try
            {
                var subs = await _unitOfWork.MINSubs.GetQueryable()
                    .Where(s => s.MINId == minId)
                    .Select(s => new MaterialIssNoteSubVM
                    {
                        MINSubId = s.MINSubId,
                        MINId = s.MINId,
                        SlNo = s.SlNo,
                        ItemId = s.ItemId,
                        ItemCode = s.Item != null ? s.Item.ItemCode : null,
                        ItemName = s.Item != null ? s.Item.ItemName : null,
                        UOM = s.Item != null ? s.Item.MeasureUnit : null,
                        UtlQty = s.UtlQty,
                        IssueQty = s.IssueQty,
                        UnitPrice = s.UnitPrice,
                        Remark = s.Remark,
                        BatchNo = s.BatchNo,
                        Make = s.Make,
                        RackNo = s.RackNo,
                        CostId = s.CostId,
                        ProjectNo = s.CostCenter != null ? s.CostCenter.ProjectNo : null,
                        IsEditable = false,
                        StockQty = 0m
                    })
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                if (!subs.Any())
                    return new List<MaterialIssNoteSubVM>();

                var itemIds = subs
                    .Where(s => s.ItemId.HasValue)
                    .Select(s => s.ItemId!.Value)
                    .Distinct()
                    .ToList();

                var stockDict = await _stockManagerService.GetStockForItemsAsync(itemIds, storeId);

                foreach (var sub in subs)
                {
                    if (sub.ItemId.HasValue && stockDict.TryGetValue(sub.ItemId.Value, out var qty))
                        sub.StockQty = qty;
                    else
                        sub.StockQty = 0m;
                }

                return subs;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching MIN items for MinId: {minId}");
                throw new InvalidOperationException("Failed to retrieve MIN sub-items. Please try again.");
            }
        }


        public async Task<MaterialIssNoteVM> UpsertMINAsync(MaterialIssNoteVM minVM, int screenCode)
        {
            if (minVM == null)
                throw new ArgumentNullException(nameof(minVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                MaterialIssNote entity;

                if (minVM.MINId == 0)
                {
                    entity = _mapper.Map<MaterialIssNote>(minVM);
                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.MaterialIssNoteSubs = minVM.MaterialIssNoteSubVMs.Select(s => _mapper.Map<MaterialIssNoteSub>(s)).ToList();

                    await _unitOfWork.MINs.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var subVM in entity.MaterialIssNoteSubs)
                    {
                        await _stockManagerService.IssueStockAsync(subVM.ItemId.Value, entity.StoreIssId.Value, subVM.IssueQty,
                            subVM.UnitPrice, subVM.BatchNo, screenCode, subVM.MINSubId, entity.IssueNo, entity.IssueDate);
                    }

                    changes.AppendLine("MIN Created.");
                }
                else
                {
                    entity = await _unitOfWork.MINs.GetQueryable()
                        .Include(q => q.MaterialIssNoteSubs)
                        .FirstOrDefaultAsync(q => q.MINId == minVM.MINId)
                        ?? throw new InvalidOperationException("MIN not found.");

                    var parentChanges = GetPropertyChanges(entity, minVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(minVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, minVM.MaterialIssNoteSubVMs, changes, screenCode);

                    changes.AppendLine("MIN Updated.");
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await LogChangesAsync(changes, minVM.MINId == 0 ? "MIN Created" : "MIN Updated");

                var savedEntity = await _unitOfWork.MINs.GetQueryable()
                    .Include(q => q.MaterialIssNoteSubs).ThenInclude(s => s.Item)
                    .Include(q => q.MaterialIssNoteSubs).ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.MINId == entity.MINId);

                return _mapper.Map<MaterialIssNoteVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert MIN: {minVM.IssueNo}");
                throw new InvalidOperationException("Failed to save MIN. Please try again.");
            }
        }

        private async Task HandleChildUpdatesAsync(MaterialIssNote existingMin, List<MaterialIssNoteSubVM> incomingSubVMs, StringBuilder changes, int screenCode)
        {
            var existingSubIds = existingMin.MaterialIssNoteSubs.Select(s => s.MINSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.MINSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingMin.MaterialIssNoteSubs.Where(s => !incomingSubIds.Contains(s.MINSubId)).ToList())
            {
                await DeleteStockIssueAndTrackAsync(sub.MINSubId, sub.ItemId.Value, screenCode);

                changes.AppendLine($"Child Deleted - MINSubId: {sub.MINSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.MINSubs.DeleteAsync(sub.MINSubId);
                await _unitOfWork.SaveAsync();
            }

            // ADD or UPDATE children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.MINSubId == 0)
                {
                    var newSub = _mapper.Map<MaterialIssNoteSub>(subVM);
                    newSub.MINId = existingMin.MINId;
                    await _unitOfWork.MINSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode},Issue Qty: {subVM.IssueQty}");

                    await _stockManagerService.IssueStockAsync(subVM.ItemId.Value, existingMin.StoreIssId.Value, subVM.IssueQty.GetValueOrDefault(),
                        subVM.UnitPrice.GetValueOrDefault(), subVM.BatchNo, screenCode, subVM.MINSubId, existingMin.IssueNo, existingMin.IssueDate);

                }
                else
                {
                    var existingSub = existingMin.MaterialIssNoteSubs.FirstOrDefault(s => s.MINSubId == subVM.MINSubId);
                    if (existingSub != null)
                    {
                        await _stockManagerService.IssueStockAsync(subVM.ItemId.Value, existingMin.StoreIssId.Value, subVM.IssueQty.GetValueOrDefault(),
                        subVM.UnitPrice.GetValueOrDefault(), subVM.BatchNo, screenCode, subVM.MINSubId, existingMin.IssueNo, existingMin.IssueDate);

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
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

















        public async Task<int> GetPendingQuoteCountAsync(int custId)
        {
            return await _unitOfWork.MfgQuotes
                .GetQueryable()
                .Where(e => e.CustId == custId && e.QuotationTally == false)
                .CountAsync();
        }

        public async Task<bool> GetAutoGenerateSalesOrderFlagAsync()
        {
            try
            {
                var screenSetting = await _unitOfWork.ScreenManagements.GetQueryable()
                    .Where(s => s.ScreenName == "SalesOrder" && s.Display == "Auto Generate SalesOrder No.")
                    .Select(s => s.Required)
                    .FirstOrDefaultAsync();

                return screenSetting;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAutoGenerateSalesOrderFlagAsync");
                return false;
            }
        }

        public async Task<List<PoType>> GetAllPoTypesAsync()
        {
            try
            {
                return await _unitOfWork.PoTypes.GetQueryable()
                    .GroupBy(e => e.TypeName)
                    .Select(g => g.First())
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllPoTypesAsync");
                return new List<PoType>();
            }
        }

        public async Task<string> GenerateNextWoNoAsync(IEnumerable<MfgPoSubVM> existingSubItems)
        {
            var previousItem = existingSubItems.LastOrDefault();
            if (previousItem != null && !string.IsNullOrEmpty(previousItem.WoNO))
            {
                return GenerateNextWoNo(previousItem.WoNO);
            }

            var lastWoNoFromDb = await GetLastWoNoAsync();
            if (!string.IsNullOrEmpty(lastWoNoFromDb))
            {
                return GenerateNextWoNo(lastWoNoFromDb);
            }

            return "";
        }

        public async Task<string?> GetLastWoNoAsync()
        {
            return await _unitOfWork.MfgPoSubs.GetQueryable()
                .Where(s => !string.IsNullOrEmpty(s.WoNO))
                .OrderByDescending(s => s.PoSubId)
                .Select(s => s.WoNO)
                .FirstOrDefaultAsync();
        }

        public string GenerateNextWoNo(string lastWoNo)
        {
            if (!string.IsNullOrEmpty(lastWoNo))
            {
                int i = lastWoNo.Length - 1;
                while (i >= 0 && char.IsDigit(lastWoNo[i]))
                    i--;

                string prefix = lastWoNo.Substring(0, i + 1);
                string numericPart = lastWoNo.Substring(i + 1);

                if (int.TryParse(numericPart, out int number))
                {
                    int length = numericPart.Length;
                    return prefix + (number + 1).ToString("D" + length);
                }
            }

            return "";
        }

        public async Task<MfgPo?> GetLastPoAsync(int custId)
        {
            try
            {
                return await _unitOfWork.MfgPos.GetLatestAsync(
                    q => q.CustId == custId,
                    q => q.PoId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in GetLastPoAsync for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve last MfgPo. Please try again.");
            }
        }

        public async Task<decimal> GetQuoteItemBalQtyFromQuoteSubId(int quoteSubId)
        {
            try
            {
                return await _unitOfWork.MfgQuoteSubs.GetQueryable()
                    .Where(e => e.QuoteSubId == quoteSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for MfgQuoteSubId: {quoteSubId}");
                throw new InvalidOperationException("Failed to retrieve Quotation balance quantity.");
            }
        }
        public async Task<MfgPoSubVM?> GetPoSubItemDetailByPoSubIdAsync(int PoSubId)
        {
            try
            {
                return await _unitOfWork.MfgPoSubs
                    .GetQueryable()
                    .Where(q => q.PoSubId == PoSubId)
                    .Select(q => new MfgPoSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Po sub item detail for PoSubId: {PoSubId}");
                throw new InvalidOperationException("Failed to retrieve Po sub-item details.");
            }
        }

        public async Task<bool> IsDuplicatePoAsync(string poNo, string suffix, int? currentPoId = null, int? custId = null)
        {
            if (string.IsNullOrWhiteSpace(poNo))
                return false;

            try
            {
                return await _unitOfWork.MfgPos
                    .GetQueryable()
                    .AnyAsync(x => x.PONo == poNo
                                && x.Suffix == suffix
                                && x.CustId == custId
                                && (currentPoId == null || x.PoId != currentPoId));
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in IsDuplicatePoAsync for PoNO: {poNo}");
                throw new InvalidOperationException("Failed to check duplicate PO.");
            }
        }

       


        public async Task<List<Dictionary<string, object>>> GetQuoteDetailsByCustId(int custId)
        {
            try
            {
                var result = await (from q in _unitOfWork.MfgQuotes.GetQueryable()
                                    join qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                                        on q.QuoteId equals qs.QuoteId
                                    where q.CustId == custId && !q.QuotationTally && !q.IsCancel && qs.BalQty > 0
                                    select new
                                    {
                                        qs.QuoteSubId,
                                        q.QuoteNo,
                                        q.Suffix,
                                        q.QuoteDate,
                                        qs.ItemId,
                                        qs.Item.ItemCode,
                                        qs.Item.ItemName,
                                        qs.Item.MeasureUnit,
                                        qs.Item.HSNCode,
                                        qs.Qty,
                                        qs.BalQty,
                                        qs.UnitPrice,
                                        CostCenterId = qs.CostId == 0 ? (int?)null : qs.CostId,
                                        qs.CostCenter.ProjectNo
                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["QuoteSubId"] = r.QuoteSubId,
                    ["QuoteNo"] = r.QuoteNo,
                    ["Suffix"] = r.Suffix,
                    ["QuoteDate"] = r.QuoteDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.MeasureUnit ?? string.Empty,
                    ["HSNCode"] = r.HSNCode ?? string.Empty,
                    ["Qty"] = r.Qty,
                    ["BalQty"] = r.BalQty,
                    ["UnitPrice"] = r.UnitPrice,
                    ["CostCenterId"] = r.CostCenterId ?? (int?)null,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Quotation details for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve Quotation details. Please try again.");
            }
        }

        public async Task<List<MfgQuoteSubVM>> GetDistinctRefEnquiriesByQuoteIdAsync(int quoteId)
        {
            return await _unitOfWork.MfgQuoteSubs
                .GetQueryable()
                .Where(s => s.QuoteId == quoteId)
                .GroupBy(s => new { s.RefEnqNo, s.RefEnqDate })
                .Select(g => new MfgQuoteSubVM
                {
                    RefEnqNo = g.Key.RefEnqNo,
                    RefEnqDate = g.Key.RefEnqDate
                })
                .ToListAsync();
        }

        public async Task<string> GetNextSaleOrderNoAsync(int poTypeId)
        {
            try
            {
                var query = _unitOfWork.MfgPos.GetQueryable().Where(x => x.PoTypeId == poTypeId);

                if (await query.AnyAsync())
                {
                    var lastOrderNo = await query
                        .OrderByDescending(x => x.PoId)
                        .Select(x => x.SaleOrderNo)
                        .FirstOrDefaultAsync();

                    if (!string.IsNullOrEmpty(lastOrderNo))
                    {
                        var match = System.Text.RegularExpressions.Regex.Match(lastOrderNo, @"(\d+)$");
                        if (match.Success)
                        {
                            int lastNumber = int.Parse(match.Value);
                            int nextNumber = lastNumber + 1;

                            string prefix = lastOrderNo.Substring(0, match.Index);
                            return $"{prefix}{nextNumber.ToString(new string('0', match.Value.Length))}";
                        }
                    }

                    return await GetSeriesNoAsync(poTypeId) ?? "SO-0001";
                }
                else
                {
                    return await GetSeriesNoAsync(poTypeId) ?? "SO-0001";
                }
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating SaleOrderNo for PoTypeId {poTypeId}");
                return "SO-0001";
            }
        }

        private async Task<string?> GetSeriesNoAsync(int poTypeId)
        {
            return await _unitOfWork.PoTypes
                .GetQueryable()
                .Where(p => p.Id == poTypeId)
                .Select(p => p.SeriesNo)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateItemCancelAsync(MfgPoSubVM subItem)
        {
            if (subItem == null)
                throw new ArgumentNullException(nameof(subItem), "Subitem cannot be null.");

            if (subItem.PoSubId == 0)
                throw new ArgumentException("Cannot update unsaved subitem.");

            try
            {
                var entity = await _unitOfWork.MfgPoSubs
                    .FirstOrDefaultAsync(x => x.PoSubId == subItem.PoSubId);

                if (entity == null)
                    throw new KeyNotFoundException($"Subitem with PoSubId {subItem.PoSubId} not found.");

                entity.ItemCancel = subItem.ItemCancel;

                await _unitOfWork.MfgPoSubs.UpdateAsync(entity);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in UpdateItemCancelAsync for ItemCode {subItem.ItemCode}");
                throw;
            }
        }

        public async Task<string> GetNextOANumberAsync(string suffix)
        {
            try
            {
                var lastPo = await _unitOfWork.MfgPos
                    .GetQueryable()
                    .Where(q => !string.IsNullOrEmpty(q.OANo) && q.Suffix == suffix)
                    .OrderByDescending(q => q.PoId)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;

                if (lastPo != null)
                {
                    var parts = lastPo.OANo.Split('/');
                    if (parts.Length > 0 && int.TryParse(parts[0], out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                return $"{nextNumber}{suffix}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating OA number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Order Acceptance number.");
            }
        }

        public async Task<string> GetLastOATermsAsync()
        {
            try
            {
                var lastTerms = await _unitOfWork.MfgPos
                    .GetQueryable()
                    .Where(p => !string.IsNullOrEmpty(p.OATerms))
                    .OrderByDescending(p => p.PoId)
                    .Select(p => p.OATerms)
                    .FirstOrDefaultAsync();

                return lastTerms ?? string.Empty;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching last OA Terms");
                return string.Empty;
            }
        }

        public async Task<List<MfgPoSubVM>> GetDistinctRefQuoteByPoIdAsync(int poId)
        {
            return await _unitOfWork.MfgPoSubs
                .GetQueryable()
                .Where(s => s.PoId == poId)
                .GroupBy(s => new { s.RefQuoteNo, s.RefQuoteDate })
                .Select(g => new MfgPoSubVM
                {
                    RefQuoteNo = g.Key.RefQuoteNo,
                    RefQuoteDate = g.Key.RefQuoteDate
                })
                .ToListAsync();
        }

    }
}
