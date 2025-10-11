using AutoMapper;
using DocumentFormat.OpenXml.Vml.Office;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Inventory_Stock_.StoreTransferNote;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel.SCNGenViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.InventoryService
{
    public class SCNGenService : ISCNGenService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public SCNGenService(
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


        // 🔹 Store Transfer Note Operations operations
        public async Task<SCNGenVM?> GetSCNBySCNGenIdAsync(int scnGenId)
        {
            try
            {
                var entity = await _unitOfWork.SCNGens.GetQueryable()
                    .Include(q => q.Item)
                    .Include(q => q.Store)
                    .Include(q => q.SCNGenSubs).ThenInclude(s => s.Item)
                    .Include(q => q.SCNGenSubs).ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.SCNGenId == scnGenId);

                return _mapper.Map<SCNGenVM?>(entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetSCNBySCNGenIdAsync({scnGenId})");
                return null;
            }
        }

        public async Task<string> GetSCNGenNumberAsync(string suffix)
        {
            try
            {
                var lastSCN = await _unitOfWork.SCNGens
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.SCNGenNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastSCN != null)
                {
                    var parts = lastSCN.SCNGenNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating SCN number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate SCN number.");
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

                    rate = await (from ss in _unitOfWork.SCNGenSubs.GetQueryable()
                                  where ss.ItemId == itemId
                                  orderby ss.SCNGenId descending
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

        public async Task<SCNGenSubVM?> GetSCNGenSubItemDetailBySCNGenSubIdAsync(int scnGenSubId)
        {
            try
            {
                return await _unitOfWork.SCNGenSubs
                    .GetQueryable()
                    .Where(q => q.SCNGenSubId == scnGenSubId)
                    .Select(q => new SCNGenSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching scn sub item detail for SCNGenSubId: {scnGenSubId}");
                throw new InvalidOperationException("Failed to retrieve SCNGen sub-item details.");
            }
        }

        public async Task DeleteAndResequenceAsync(SCNGenSubVM subitem, SCNGenVM scnGenVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.SCNGenSubId > 0) // persisted subitem
                {
                    var entity = await _unitOfWork.SCNGenSubs.GetAsync(subitem.SCNGenSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Delete from DB
                    await _unitOfWork.SCNGenSubs.DeleteAsync(entity.SCNGenSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "SCN Gen",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"SCN No: {scnGenVM?.SCNGenNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    scnGenVM.SCNGenSubVMs.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.SCNGenSubs
                    .GetQueryable()
                    .Where(x => x.SCNGenId == scnGenVM.SCNGenId)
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

        public async Task<List<SCNGenSubVM>> GetSCNSubBySCNGenIdAsync(int scnGenId)
        {
            try
            {
                var subs = await _unitOfWork.SCNGenSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Include(s => s.CostCenter)
                    .Where(s => s.SCNGenId == scnGenId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<SCNGenSubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching SCNGen items for SCNGenId: {scnGenId}");
                throw new InvalidOperationException("Failed to retrieveSCNGen sub-items. Please try again.");
            }
        }

        public async Task<SCNGenVM> UpsertSCNAsync(SCNGenVM scnGenVM)
        {
            if (scnGenVM == null)
                throw new ArgumentNullException(nameof(scnGenVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                SCNGen entity;

                if (scnGenVM.SCNGenId == 0)
                {
                    entity = _mapper.Map<SCNGen>(scnGenVM);
                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.SCNGenSubs = scnGenVM.SCNGenSubVMs.Select(s => _mapper.Map<SCNGenSub>(s)).ToList();

                    await _unitOfWork.SCNGens.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var subVM in entity.SCNGenSubs)
                    {
                        await SaveStoreAddAsync(subVM.ItemId.Value, entity.StoreId, subVM.Qty,
                            subVM.UnitPrice, subVM.BatchNo,"Stock-Add", subVM.SCNGenSubId, entity.SCNGenNo,entity.SCNGenDate);
                    }



                    changes.AppendLine("SCN General Created.");
                }
                else
                {
                    entity = await _unitOfWork.SCNGens.GetQueryable()
                        .Include(q => q.SCNGenSubs)
                        .FirstOrDefaultAsync(q => q.SCNGenId == scnGenVM.SCNGenId)
                        ?? throw new InvalidOperationException("SCN Gen not found.");

                    var parentChanges = GetPropertyChanges(entity, scnGenVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(scnGenVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, scnGenVM.SCNGenSubVMs, changes);

                    changes.AppendLine("SCN General Updated.");
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await LogChangesAsync(changes, scnGenVM.SCNGenId == 0 ? "SCN Gen Created" : "SCN Gen Updated");

                var savedEntity = await _unitOfWork.SCNGens.GetQueryable()
                    .Include(q => q.SCNGenSubs).ThenInclude(s => s.Item)
                    .Include(q => q.SCNGenSubs).ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.SCNGenId == entity.SCNGenId);

                return _mapper.Map<SCNGenVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert SCN Gen: {scnGenVM.SCNGenNo}");
                throw new InvalidOperationException("Failed to save SCN Gen. Please try again.");
            }
        }

        private async Task HandleChildUpdatesAsync(SCNGen existingScn, List<SCNGenSubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingScn.SCNGenSubs.Select(s => s.SCNGenSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.SCNGenSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingScn.SCNGenSubs.Where(s => !incomingSubIds.Contains(s.SCNGenSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - SCNGenSubId: {sub.SCNGenSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.SCNGenSubs.DeleteAsync(sub.SCNGenSubId);
                await _unitOfWork.SaveAsync();
            }

            // ADD or UPDATE children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.SCNGenSubId == 0)
                {
                    var newSub = _mapper.Map<SCNGenSub>(subVM);
                    newSub.SCNGenId = existingScn.SCNGenId;
                    await _unitOfWork.SCNGenSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");

                    await SaveStoreAddAsync(subVM.ItemId.Value, existingScn.StoreId, subVM.Qty.GetValueOrDefault(),
                            subVM.UnitPrice.GetValueOrDefault(), subVM.BatchNo, "Stock-Add", subVM.SCNGenSubId, existingScn.SCNGenNo, existingScn.SCNGenDate);

                }
                else
                {
                    var existingSub = existingScn.SCNGenSubs.FirstOrDefault(s => s.SCNGenSubId == subVM.SCNGenSubId);
                    if (existingSub != null)
                    {

                        await SaveStoreAddAsync(subVM.ItemId.Value, existingScn.StoreId, subVM.Qty.GetValueOrDefault(),
                           subVM.UnitPrice.GetValueOrDefault(), subVM.BatchNo, "Stock-Add", subVM.SCNGenSubId, existingScn.SCNGenNo, existingScn.SCNGenDate);

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }

        public async Task<List<SCNGenSubVM>> GetAssemblyRelatedItemsAsync(int assyId, decimal ReqQty)
        {
            var assemblyItems = await _unitOfWork.AssmblyDefs.GetQueryable()
                .Include(ad => ad.PartItem)
                .Where(ad => ad.AssmblyID == assyId)
                .ToListAsync();

            return assemblyItems
                .Where(ad => ad.PartItem != null)
                .Select(ad => new SCNGenSubVM
                {
                    ItemId = ad.PartItem?.ItemId,
                    ItemCode = ad.PartItem?.ItemCode,
                    ItemName = ad.PartItem?.ItemName,
                    UOM = ad.PartItem?.MeasureUnit,
                    UtlQty = ad.UtilQty,
                    Qty = ad.UtilQty * ReqQty,
                    UnitPrice = ad.PartItem?.Rate,
                    BatchNo = null,
                    RackNo = ad.PartItem?.RackNo,
                    Make = ad.PartItem?.Make,
                    Remark = null
                })
                .ToList();
        }

        public async Task SaveStoreAddAsync(int ItemId, int StoreId, decimal Qty,
                                    decimal UnitPrice, string BatchNo,
                                    string ScreenName, int SCNGenSubId,
                                    string SCNGenNo, DateTime SCNGenDate)
        {
            try
            {
                // 1️⃣ Get Screen Code
                var screen = await _unitOfWork.Screens.GetAsync(s => s.ScreenName == ScreenName);
                if (screen == null)
                    throw new Exception($"Screen '{ScreenName}' not found.");

                // 2️⃣ Check for existing record (Tracked)
                var existing = await _unitOfWork.StockAdds
                    .GetQueryable()
                    .FirstOrDefaultAsync(sa =>
                        sa.ItemId == ItemId &&
                        sa.StoreId == StoreId &&
                        sa.SubItemRefID == SCNGenSubId &&
                        sa.ScreenCode == screen.ScreenCode);

                if (existing != null)
                {
                    // 3️⃣ Update existing fields (Tracked entity will auto-save)
                    existing.AddQty = Qty;
                    existing.BalQty = existing.AddQty - existing.BalQty;
                    existing.UnitPrice = UnitPrice;
                    existing.BatchNo = BatchNo;
                    existing.RefNo = SCNGenNo;
                    existing.RefDate = SCNGenDate;
                    existing.AddDate = DateTime.Now;

                    // No need to call UpdateAsync() since EF is already tracking it
                    await _unitOfWork.StockAdds.UpdateAsync(existing);
                }
                else
                {
                    // 4️⃣ Create new entity
                    var storeAdd = new StockAdd
                    {
                        AddDate = DateTime.Now,
                        ItemId = ItemId,
                        StoreId = StoreId,
                        AddQty = Qty,
                        BalQty = Qty,
                        UnitPrice = UnitPrice,
                        BatchNo = BatchNo,
                        ScreenCode = screen.ScreenCode,
                        SubItemRefID = SCNGenSubId,
                        RefNo = SCNGenNo,
                        RefDate = SCNGenDate
                    };

                    await _unitOfWork.StockAdds.CreateAsync(storeAdd);
                }

                // 5️⃣ Save
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in SaveStoreAddAsync");
                throw;
            }
        }




        public async Task<IEnumerable<SCNGenVM>> GetAllSCNGenDetailsAsync()
        {
            try
            {
                var entities = await _unitOfWork.SCNGens.GetAllWithIncludeAsync(q => true,
                    q => q.Store,
                    q => q.Item,
                    q => q.SCNGenSubs );
                return _mapper.Map<IEnumerable<SCNGenVM>>(entities);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllSCNGenDetailsAsync");
                return Enumerable.Empty<SCNGenVM>();
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteSCNGenAsync(int scnGenId)
        {
            try
            {
                var scnGenSubIds = await _unitOfWork.SCNGenSubs
                    .GetQueryable()
                    .Where(s => s.SCNGenId == scnGenId)
                    .Select(s => s.SCNGenSubId)
                    .ToListAsync();

                if (!scnGenSubIds.Any())
                    return (true, "Store Transfer Note can be safely deleted.");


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


                return (true, "Store Transfer Note can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteSCNGenAsync for SCNGenId: {scnGenId}");
                throw new Exception("Error checking Store credit Note delete eligibility", ex);
            }
        }

        public async Task<bool> DeleteSCNGenBySCNGenIdAsync(int scnGenId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var scnGen = await _unitOfWork.SCNGens
                    .GetQueryable()
                    .Include(e => e.SCNGenSubs)
                    .FirstOrDefaultAsync(e => e.SCNGenId == scnGenId);

                if (scnGen == null)
                    return false;

                var changes = new StringBuilder();

                var deleted = await _unitOfWork.SCNGens.DeleteAsync(scnGenId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Store Transfer Note (Addition)",
                    action: $"Deleted SCNGen no: {scnGen.SCNGenNo}",
                    additionalInfo: $"SCNGen Id: {scnGen.SCNGenId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete SCNGen: {scnGenId}");
                throw;
            }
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
