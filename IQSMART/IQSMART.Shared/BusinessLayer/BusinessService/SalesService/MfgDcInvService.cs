using AutoMapper;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesDcndInvoice;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufscturingDcInvVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.SalesService
{
    public class MfgDcInvService : IMfgDcInvService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public MfgDcInvService(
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
            return await _unitOfWork.Customers.SearchCustomersAsync(searchText);
        }

        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
        {
            return await _unitOfWork.ItemRepositories.SearchItemsAsync(searchText);
        }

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

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        // 🔹 Contacts
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);


        // 🔹 Consignee addresses
        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
            => await _commonService.GetConsigneeAddressesAsync(custId);

        // 🔹 Sores
        public async Task<List<Store>> GetAllIssueStoresAsync()
            => (await _commonService.GetAllIssueStoresAsync()).ToList();

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);





        // 🔹 Quotation operations
        public async Task<MfgDcInvVM?> GetDcAsync(int dcInvId)
        {
            var entity = await _unitOfWork.MfgDcInvs
                .GetQueryable()
                .Include(d => d.MfgDcSub)
                    .ThenInclude(s => s.Item)
                .Include(d => d.Customer)
                    .ThenInclude(c => c.CustomerIndirects)       // if Customer has collection of Consinees
                .Include(d => d.Customer)
                .FirstOrDefaultAsync(d => d.DcInvId == dcInvId);

            return _mapper.Map<MfgDcInvVM?>(entity);
        }

        public async Task<Companydetails> get_Companydetails()
        {
            try
            {
                var details = await _unitOfWork.Companies.GetAllAsync();
                var company = details.FirstOrDefault();

                if (company == null)
                    return null;


                var companyDetails = new Companydetails
                {
                    CompanyId = company.CompanyId,
                    CompanyName = company.CompanyName,
                    RegisteredAddress = company.RegisteredAddress,
                    GSTIN = company.GSTIN,
                    LogoUrl = company.LogoUrl

                };

                return companyDetails;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    $"Failed to retrieve enquirySales in to_Get_Customer_EnquiryList method."
                );

                return null;
            }
        }

        public async Task<List<ItemVM>> ToGetItemDetails()
        {
            try
            {
                var items = await _unitOfWork.ItemRepositories.GetAllAsync();
                var activeItems = items
                    .Where(x => x.Hide == false)
                    .Select(x => new ItemVM
                    {
                        ItemId = x.ItemId,
                        ItemCode = x.ItemCode,
                        ItemName = x.ItemName,
                        Rate = x.Rate,
                        measureUnit = x.MeasureUnit,
                        HsnCode = x.HSNCode,
                        SacCode = x.SACCode
                    }).OrderByDescending(x => x.ItemId)
                    .ToList();

                return activeItems;

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    $"Failed to retrieve all items in GetItemDetails method."
                );
                return null;
            }
        }

        public async Task<IEnumerable<MfgDcInvVM>> GetAllDcAsync()
        {
            var entities = await _unitOfWork.MfgDcInvs
                .GetAllWithIncludeAsync(d => true,
                                        d => d.Customer,
                                        d => d.MfgDcSub);

            return _mapper.Map<IEnumerable<MfgDcInvVM>>(entities);
        }

        public async Task<MfgDcInv?> GetLastDcAsync(int custId)
        {
            return await _unitOfWork.MfgDcInvs.GetLatestAsync(
                d => d.CustId == custId,
                d => d.DcInvId);
        }

        public async Task<bool> IsDuplicateDcAsync(string? dcNo, int dcinvId)
        {
            if (string.IsNullOrWhiteSpace(dcNo)) return false;

            return await _unitOfWork.MfgDcInvs.ExistsByNameAsync(
                "DcNo",
                dcNo.Trim(),
                "DcInvId",
                dcinvId == 0 ? null : dcinvId);
        }

        //public async Task<MfgDcVM> UpsertDcAsync(MfgDcVM dcVM)
        //{
        //    var now = DateTime.UtcNow;
        //    var currentUser = await _currentUserService.GetUsernameAsync();

        //    using var transaction = await _unitOfWork.BeginTransactionAsync();
        //    try
        //    {
        //        // Map VM to entity
        //        var entity = _mapper.Map<MfgDc>(dcVM);
        //        bool isNew = entity.DcInvId == 0;

        //            if (isNew)
        //            {
        //                // 🔹 Get last number with locking from repository
        //                var lastNumberStr = await _unitOfWork.MfgDCs.GetLastDcNoAsync(entity.Prefix);

        //                int nextNumber = 1;
        //                if (int.TryParse(lastNumberStr, out int lastNumber))
        //                {
        //                    nextNumber = lastNumber + 1;
        //                }

        //                // 🔹 Assign QuoteNo
        //                entity.DcNo = nextNumber.ToString();
        //                entity.CreatedBy = currentUser;
        //                entity.CreatedDate = now;

        //                // 🔹 Insert
        //                await _unitOfWork.MfgDCs.CreateAsync(entity);

        //                foreach (var sub in entity.MfgDcSub)
        //            {
        //                //if (!sub.RefEnqSubId.HasValue) continue;

        //                //var enquirySub = await _unitOfWork.EnquirySalesSubs.GetAsync(sub.RefEnqSubId.Value);
        //                //if (enquirySub == null) continue;

        //                //if (sub.Qty > enquirySub.BalQty)
        //                //    throw new InvalidOperationException("Quote Qty cannot be greater than BalQty.");

        //                //enquirySub.BalQty -= sub.Qty;
        //                //await _unitOfWork.EnquirySalesSubs.UpdateAsync(enquirySub);
        //                await _unitOfWork.SaveAsync();
        //            }

        //        }
        //        else
        //        {
        //            // 🔹 Update existing Quote
        //            entity.ModifiedBy = currentUser;
        //            entity.ModifiedDate = now;

        //            foreach (var subVM in dcVM.MfgDcSubVM)
        //            {
        //                if (subVM.DcInvSubId == 0)
        //                {
        //                    //// New sub
        //                    //if (!subVM.RefEnqSubId.HasValue) continue;

        //                    //var enquirySub = await _unitOfWork.EnquirySalesSubs.GetAsync(subVM.RefEnqSubId.Value);
        //                    //if (enquirySub == null) continue;

        //                    //if (subVM.Qty > enquirySub.BalQty)
        //                    //    throw new InvalidOperationException("Quote Qty cannot be greater than BalQty.");

        //                    //enquirySub.BalQty -= subVM.Qty.Value;
        //                    //await _unitOfWork.EnquirySalesSubs.UpdateAsync(enquirySub);
        //                    await _unitOfWork.SaveAsync();
        //                }
        //                else
        //                {
        //                    // Update existing sub
        //                    var existingSub = await _unitOfWork.MfgDCSubs.GetAsync(subVM.DcInvSubId);
        //                    if (existingSub == null) continue;

        //                    //if (!subVM.RefEnqSubId.HasValue) continue;

        //                    //var enquirySub = await _unitOfWork.EnquirySalesSubs.GetAsync(subVM.RefEnqSubId.Value);
        //                    //if (enquirySub == null) continue;

        //                    //// Rollback old qty
        //                    //enquirySub.BalQty += existingSub.Qty;
        //                    //await _unitOfWork.EnquirySalesSubs.UpdateAsync(enquirySub);
        //                    await _unitOfWork.SaveAsync();

        //                    //if (subVM.Qty > enquirySub.BalQty)
        //                    //    throw new InvalidOperationException("Quote Qty cannot be greater than BalQty.");

        //                    //// Deduct new qty
        //                    //enquirySub.BalQty -= subVM.Qty.Value;
        //                    //await _unitOfWork.EnquirySalesSubs.UpdateAsync(enquirySub);
        //                    await _unitOfWork.SaveAsync();
        //                }
        //            }

        //            await _unitOfWork.MfgDCs.UpdateAsync(entity);
        //        }

        //        await _unitOfWork.SaveAsync();
        //        await transaction.CommitAsync();

        //        // Reload with navigation properties
        //        var savedEntity = await _unitOfWork.MfgDCs
        //            .GetQueryable()
        //            .Include(d => d.MfgDcSub).ThenInclude(s => s.Item)
        //            .Include(d => d.Customer)
        //            .FirstOrDefaultAsync(d => d.DcInvId == entity.DcInvId);

        //        return _mapper.Map<MfgDcVM>(savedEntity!);
        //    }
        //    catch
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}

        public async Task<MfgDcInvVM> UpsertDcAsync(MfgDcInvVM dcVM)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                MfgDcInv entity;

                if (dcVM.DcInvId == 0)
                {
                    // ================== INSERT ==================
                    entity = _mapper.Map<MfgDcInv>(dcVM);

                    //if (await IsDuplicateEnquiryNoAsync(entity.EnquiryNo, entity.EnquiryId, entity.CustId))
                    //    throw new InvalidOperationException("Enquiry No already exists.");

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.MfgDcSub = dcVM.MfgDcSubVM
                        .Select(s => _mapper.Map<MfgDcInvSub>(s))
                        .ToList();

                    await _unitOfWork.MfgDcInvs.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    //changes.AppendLine($"Enquiry Created by {currentUser}. Enquiry Number: {entity.EnquiryNo}");

                    //foreach (var subvm in vm.EnquirySalesSubVM)
                    //{
                    //    changes.AppendLine($"Child Added - ItemCode: {subvm.ItemCode}, Qty: {subvm.Qty}");
                    //    await UpdateCostCenterAssignmentAsync(subvm.CostCenterId, true, changes);
                    //}
                }
                else
                {
                    // UPDATE
                    entity = await _unitOfWork.MfgDcInvs
                        .GetQueryable()
                        .Include(e => e.MfgDcSub)
                        .FirstOrDefaultAsync(e => e.DcInvId == dcVM.DcInvId)
                        ?? throw new InvalidOperationException("DC not found.");

                    //// Map main fields
                    //_mapper.Map(dcVM, entity);
                    //entity.ModifiedBy = currentUser;
                    //entity.ModifiedDate = now;

                    //// Sync Sub Table
                    //entity.MfgDcSub.Clear();
                    //foreach (var subVM in dcVM.MfgDcSubVM)
                    //{
                    //    var subEntity = _mapper.Map<MfgDcSub>(subVM);
                    //    entity.MfgDcSub.Add(subEntity);
                    //}

                    //_unitOfWork.MfgDCs.Update(entity);
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                return _mapper.Map<MfgDcInvVM>(entity);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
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
                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Enquiry Sales",
                    action: action,
                    additionalInfo: changes.ToString()
                );
            }
        }

        //private async Task AdjustEnqBalQtyAsync(MfgDcSub sub, bool subtract)
        //{
        //    if (sub.RefEnqSubId <= 0) return;

        //    var enqSub = await _unitOfWork.EnquirySalesSubs.GetAsync(sub.RefEnqSubId.Value);
        //    if (enqSub == null) return;

        //    if (subtract)
        //    {
        //        if (sub.Qty > enqSub.BalQty)
        //            throw new InvalidOperationException(
        //                $"Quote quantity {sub.Qty} cannot exceed available balance {enqSub.BalQty}.");

        //        enqSub.BalQty -= sub.Qty;
        //    }
        //    else
        //    {
        //        enqSub.BalQty += sub.Qty;
        //    }

        //    await _unitOfWork.EnquirySalesSubs.UpdateAsync(enqSub);
        //}

        public async Task DeleteAndResequenceAsync(MfgDcInvSubVM subitem, MfgDcInvVM dc)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if (subitem.DcInvSubId > 0) // persisted subitem
                {
                    var entity = await _unitOfWork.MfgDcInvSubs.GetAsync(subitem.DcInvSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Restore balance qty
                    //if (entity.RefEnqSubId > 0)
                    //    await AdjustEnqBalQtyAsync(entity, subtract: false);

                    // Delete from DB
                    await _unitOfWork.MfgDcInvSubs.DeleteAsync(entity.DcInvSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Mfg Dc",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"Dc No: {dc?.DcNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    dc.MfgDcSubVM.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.MfgDcInvSubs
                    .GetQueryable()
                    .Where(x => x.DcInvId == dc.DcInvId)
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

        public async Task<string> GetPrefixFromDb()
        {
            try
            {
                var prefix = await _unitOfWork.MfgDcInvs.GetQueryable()
                            .AsNoTracking()
                            .OrderByDescending(d => d.DcInvId)
                            .Select(d => d.Prefix)
                            .FirstOrDefaultAsync();

                return prefix ?? string.Empty;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in GetPrefixFromDb()");
                return string.Empty;
            }
        }

        public async Task<List<MfgDcInvSubVM>> GetDcSubByDcIdAsync(int dcinvId)
        {
            var subs = await _unitOfWork.MfgDcInvSubs
                .GetQueryable()
                .Include(s => s.Item)
                .Where(s => s.DcInvId == dcinvId)
                .OrderBy(s => s.SlNo)
                .ToListAsync();

            return _mapper.Map<List<MfgDcInvSubVM>>(subs);
        }

        public async Task<List<Dictionary<string, object>>> GetEnquiryDetailsByCustId(int custId)
        {
            var result = await (from e in _unitOfWork.EnquirySaless.GetQueryable()
                                join es in _unitOfWork.EnquirySalesSubs.GetQueryable()
                                    on e.EnquiryId equals es.EnquiryId
                                where e.CustId == custId && e.EnquiryTally == false && e.Cancel == false && es.BalQty > 0
                                select new
                                {
                                    es.EnquirySubId,
                                    e.EnquiryNo,
                                    e.EnquiryDate,
                                    es.ItemId,
                                    es.Item.ItemCode,
                                    es.Item.ItemName,
                                    es.UOM,
                                    es.Qty,
                                    es.BalQty,
                                    es.UnitPrice,
                                    CostCenterId = es.CostCenterId == 0 ? (int?)null : es.CostCenterId,
                                    es.CostCenter.CostCenterName
                                }).ToListAsync();

            var list = result.Select(r => new Dictionary<string, object>
            {
                ["Selected"] = false,
                ["RefEnqSubId"] = r.EnquirySubId,
                ["EnquiryNo"] = r.EnquiryNo,
                ["EnquiryDate"] = r.EnquiryDate,
                ["ItemId"] = r.ItemId,
                ["ItemCode"] = r.ItemCode ?? string.Empty,
                ["ItemName"] = r.ItemName ?? string.Empty,
                ["UOM"] = r.UOM ?? string.Empty,
                ["Qty"] = r.Qty,
                ["BalQty"] = r.BalQty,
                ["Rate"] = r.UnitPrice,
                ["CostCenterId"] = r.CostCenterId ?? (int?)null,
                ["CostCenterName"] = r.CostCenterName ?? string.Empty,
            }).ToList();

            return list;
        }

        public async Task<List<Dictionary<string, object>>> GetMfgDcDetailsByCustId(int custId)
        {
            var result = await (from e in _unitOfWork.MfgDcInvs.GetQueryable()
                                join es in _unitOfWork.MfgDcInvSubs.GetQueryable()
                                    on e.DcInvId equals es.DcInvId
                                where e.CustId == custId
                                select new
                                {
                                    e.Customer.CustName,
                                    e.DcNo,
                                    es.SlNo,
                                    es.DcInvSubId,
                                    es.ItemId,
                                    es.Item.ItemCode,
                                    es.Item.ItemName,
                                    es.Qty
                                    //es.RejQty,
                                    //es.RewQty,
                                    //es.Remark
                                }).ToListAsync();


            var list = result.Select(r => new Dictionary<string, object>
            {
                ["Customer"] = r.CustName,
                ["DcNo"] = r.DcNo,
                ["SlNo"] = r.SlNo,
                ["RefEnqSubId"] = r.DcInvSubId,
                ["ItemId"] = r.ItemId,
                ["ItemCode"] = r.ItemCode ?? string.Empty,
                ["ItemName"] = r.ItemName ?? string.Empty,
                ["Qty"] = r.Qty
                //["RejQty"] = r.rej
                //["BalQty"] = r.RejQty,
                //["Rate"] = r.RewQty,
                //["Remark"]=r.Remark
            }).ToList();

            return list;
        }

        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int custId)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    rate = await (from qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                                  join q in _unitOfWork.MfgQuotes.GetQueryable() on qs.QuoteId equals q.QuoteId
                                  where qs.ItemId == itemId && q.CustId == custId
                                  orderby q.QuoteId descending
                                  select qs.UnitPrice)
                                 .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.QuoteSubId descending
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



        public async Task<string> GetDcNumberAsync(string suffix)
        {
            // Get the max number for the given suffix
            var lastDc = await _unitOfWork.MfgDcInvs
                .GetQueryable()
                .Where(d => d.Suffix == suffix)
                .OrderByDescending(d => d.DcNo)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastDc != null)
            {
                // Extract numeric part safely (assuming QuoteNo format = Number/Suffix)
                var parts = lastDc.DcNo.Split('/');
                if (int.TryParse(parts[0], out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            // Format your QuoteNo
            return $"{nextNumber}";
        }
    }
}
