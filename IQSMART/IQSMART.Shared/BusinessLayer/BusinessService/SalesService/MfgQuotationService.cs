using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Data.Utilities;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.SalesService
{
    public class MfgQuotationService : IMfgQuotationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public MfgQuotationService(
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
            return await _commonService.SearchCustomersAsync(searchText);
        }

        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);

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
        // CostCeneter
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);





        // 🔹 Quotation operations
        public async Task<MfgQuoteVM?> GetQuotationAsync(int quoteId)
        {
            var entity = await _unitOfWork.MfgQuotes
                .GetQueryable()
                .Include(q => q.MfgQuoteSub)
                    .ThenInclude(s => s.Item)
                .Include(q => q.MfgQuoteSub)
                    .ThenInclude(s => s.CostCenter)
                .Include(q => q.Customer)
                    .ThenInclude(c => c.CustomerIndirects)       // if Customer has collection of Consinees
                .Include(q => q.Customer)
                    .ThenInclude(c => c.ContactPersons) // if Customer has collection of ContactPersons
                .Include(q => q.Currency)
                .FirstOrDefaultAsync(q => q.QuoteId == quoteId);

            return _mapper.Map<MfgQuoteVM?>(entity);
        }


        public async Task<IEnumerable<MfgQuoteVM>> GetAllQuoteAsync()
        {
            var entities = await _unitOfWork.MfgQuotes
                .GetAllWithIncludeAsync(q => true,
                                        q => q.Customer,
                                        q => q.MfgQuoteSub);

            return _mapper.Map<IEnumerable<MfgQuoteVM>>(entities);
        }

        public async Task<MfgQuote?> GetLastQuoteAsync(int custId)
        {
            return await _unitOfWork.MfgQuotes.GetLatestAsync(
                q => q.CustId == custId,
                q => q.QuoteId);
        }

        public async Task<bool> IsDuplicateQuoteAsync(string? quoteNo, int quoteId)
        {
            if (string.IsNullOrWhiteSpace(quoteNo)) return false;

            return await _unitOfWork.MfgQuotes.ExistsByNameAsync(
                "QuoteNo",
                quoteNo.Trim(),
                "QuoteId",
                quoteId == 0 ? null : quoteId);
        }

        public async Task<MfgQuoteVM> UpsertQuoteAsync(MfgQuoteVM quoteVM)
        {
            var now = DateTime.UtcNow;
            var currentUser = await _currentUserService.GetUsernameAsync();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Map VM to entity
                var entity = _mapper.Map<MfgQuote>(quoteVM);
                bool isNew = entity.QuoteId == 0;

                    if (isNew)
                    {
                        // 🔹 Get last number with locking from repository
                        var lastNumberStr = await _unitOfWork.MfgQuotes.GetLastQuoteNoAsync(entity.Suffix);

                        int nextNumber = 1;
                        if (int.TryParse(lastNumberStr, out int lastNumber))
                        {
                            nextNumber = lastNumber + 1;
                        }

                        // 🔹 Assign QuoteNo
                        entity.QuoteNo = nextNumber.ToString();
                        entity.CreatedBy = currentUser;
                        entity.CreatedDate = now;

                        // 🔹 Insert
                        await _unitOfWork.MfgQuotes.CreateAsync(entity);

                        foreach (var sub in entity.MfgQuoteSub)
                    {
                        if (!sub.RefEnqSubId.HasValue) continue;

                        var enquirySub = await _unitOfWork.EnquirySalesSubs.GetAsync(sub.RefEnqSubId.Value);
                        if (enquirySub == null) continue;

                        if (sub.Qty > enquirySub.BalQty)
                            throw new InvalidOperationException("Quote Qty cannot be greater than BalQty.");

                        enquirySub.BalQty -= sub.Qty;
                        await _unitOfWork.EnquirySalesSubs.UpdateAsync(enquirySub);
                        await _unitOfWork.SaveAsync();
                    }

                }
                else
                {
                    // 🔹 Update existing Quote
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    foreach (var subVM in quoteVM.MfgQuoteSubVM)
                    {
                        if (subVM.QuoteSubId == 0)
                        {
                            // New sub
                            if (!subVM.RefEnqSubId.HasValue) continue;

                            var enquirySub = await _unitOfWork.EnquirySalesSubs.GetAsync(subVM.RefEnqSubId.Value);
                            if (enquirySub == null) continue;

                            if (subVM.Qty > enquirySub.BalQty)
                                throw new InvalidOperationException("Quote Qty cannot be greater than BalQty.");

                            enquirySub.BalQty -= subVM.Qty.Value;
                            await _unitOfWork.EnquirySalesSubs.UpdateAsync(enquirySub);
                            await _unitOfWork.SaveAsync();
                        }
                        else
                        {
                            // Update existing sub
                            var existingSub = await _unitOfWork.MfgQuoteSubs.GetAsync(subVM.QuoteSubId);
                            if (existingSub == null) continue;

                            if (!subVM.RefEnqSubId.HasValue) continue;

                            var enquirySub = await _unitOfWork.EnquirySalesSubs.GetAsync(subVM.RefEnqSubId.Value);
                            if (enquirySub == null) continue;

                            // Rollback old qty
                            enquirySub.BalQty += existingSub.Qty;
                            await _unitOfWork.EnquirySalesSubs.UpdateAsync(enquirySub);
                            await _unitOfWork.SaveAsync();

                            if (subVM.Qty > enquirySub.BalQty)
                                throw new InvalidOperationException("Quote Qty cannot be greater than BalQty.");

                            // Deduct new qty
                            enquirySub.BalQty -= subVM.Qty.Value;
                            await _unitOfWork.EnquirySalesSubs.UpdateAsync(enquirySub);
                            await _unitOfWork.SaveAsync();
                        }
                    }

                    await _unitOfWork.MfgQuotes.UpdateAsync(entity);
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                // Reload with navigation properties
                var savedEntity = await _unitOfWork.MfgQuotes
                    .GetQueryable()
                    .Include(q => q.MfgQuoteSub).ThenInclude(s => s.Item)
                    .Include(q => q.Customer)
                    .Include(q => q.Currency)
                    .FirstOrDefaultAsync(q => q.QuoteId == entity.QuoteId);

                return _mapper.Map<MfgQuoteVM>(savedEntity!);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        private async Task AdjustEnqBalQtyAsync(MfgQuoteSub sub, bool subtract)
        {
            if (sub.RefEnqSubId <= 0) return;

            var enqSub = await _unitOfWork.EnquirySalesSubs.GetAsync(sub.RefEnqSubId.Value);
            if (enqSub == null) return;

            if (subtract)
            {
                if (sub.Qty > enqSub.BalQty)
                    throw new InvalidOperationException(
                        $"Quote quantity {sub.Qty} cannot exceed available balance {enqSub.BalQty}.");

                enqSub.BalQty -= sub.Qty;
            }
            else
            {
                enqSub.BalQty += sub.Qty;
            }

            await _unitOfWork.EnquirySalesSubs.UpdateAsync(enqSub);
        }


        public async Task DeleteAndResequenceAsync(MfgQuoteSubVM subitem, MfgQuoteVM quote)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if (subitem.QuoteSubId > 0) // persisted subitem
                {
                    var entity = await _unitOfWork.MfgQuoteSubs.GetAsync(subitem.QuoteSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Restore balance qty
                    if (entity.RefEnqSubId > 0)
                        await AdjustEnqBalQtyAsync(entity, subtract: false);

                    // Delete from DB
                    await _unitOfWork.MfgQuoteSubs.DeleteAsync(entity.QuoteSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Mfg Quote",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"Quotation No: {quote?.QuoteNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    quote.MfgQuoteSubVM.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.MfgQuoteSubs
                    .GetQueryable()
                    .Where(x => x.QuoteId == quote.QuoteId)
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


        public async Task<List<MfgQuoteSubVM>> GetQuoteSubByQuoteIdAsync(int quoteId)
        {
            var subs = await _unitOfWork.MfgQuoteSubs
                .GetQueryable()
                .Include(s => s.Item)
                .Where(s => s.QuoteId == quoteId)
                .OrderBy(s => s.SlNo)
                .ToListAsync();

            return _mapper.Map<List<MfgQuoteSubVM>>(subs);
        }


        public async Task<List<Dictionary<string, object>>> GetEnquiryDetailsByCustId(int custId)
        {
            var result = await (from e in _unitOfWork.EnquirySaless.GetQueryable()
                                join es in _unitOfWork.EnquirySalesSubs.GetQueryable()
                                    on e.EnquiryId equals es.EnquiryId
                                where e.CustId == custId && e.EnquiryTally == false && e.Cancel == false && es.BalQty>0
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
                                    es.CostCenter.ProjectNo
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
                ["ProjectNo"] = r.ProjectNo ?? string.Empty,
            }).ToList();

            return list;
        }



        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int custId)
        {
            var result = new Dictionary<int, decimal>();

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

        public async Task<string> GetPrefixFromDb()
        {
            try
            {
                var prefix = await _unitOfWork.MfgQuotes.GetQueryable()
                            .AsNoTracking()
                            .OrderByDescending(q => q.QuoteId)
                            .Select(q => q.Prefix)
                            .FirstOrDefaultAsync();

                return prefix ?? string.Empty;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in GetPrefixFromDb()");
                return string.Empty;
            }
        }


        public async Task<string> GetQuotationNumberAsync(string suffix)
        {
            // Get the max number for the given suffix
            var lastQuote = await _unitOfWork.MfgQuotes
                .GetQueryable()
                .Where(q => q.Suffix == suffix)
                .OrderByDescending(q => q.QuoteNo)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastQuote != null)
            {
                // Extract numeric part safely (assuming QuoteNo format = Number/Suffix)
                var parts = lastQuote.QuoteNo.Split('/');
                if (int.TryParse(parts[0], out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            // Format your QuoteNo
            return $"{nextNumber}";
        }


        public async Task<decimal> GetEnquiryItemBalQtyFromEnqSubId(int enqSubId)
        {
            var enqSub = await _unitOfWork.EnquirySalesSubs.GetQueryable()
                .Where(e => e.EnquirySubId == enqSubId)
                .Select(e => e.BalQty)
                .FirstOrDefaultAsync();

            return enqSub;
;
        }

        public async Task<MfgQuoteSubVM?> GetQuoteSubItemDetailByQuoteSubIdAsync(int quoteSubId)
        {
            return await _unitOfWork.MfgQuoteSubs
                .GetQueryable()
                .Where(q => q.QuoteSubId == quoteSubId)
                .Select(q => new MfgQuoteSubVM
                {
                    Qty = q.Qty,
                    BalQty = q.BalQty
                })
                .FirstOrDefaultAsync();
        }


    }
}
