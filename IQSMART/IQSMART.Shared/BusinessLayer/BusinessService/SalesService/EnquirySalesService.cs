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

        //Cost Center
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int CustId)
             => await _commonService.GetCostCenterDetailsByCustId(CustId);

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
                await _loggingService.LogDeveloperError(ex, "Error in GetPrefixFromDb()");
                return string.Empty;
            }
        }
        public async Task<EnquirySalesVM> UpsertEnquirySales(EnquirySalesVM enquirySalesVM)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Map VM to entity
                var entity = _mapper.Map<EnquirySales>(enquirySalesVM);
                bool isNew = entity.EnquiryId == 0;

                if (isNew)
                {
                    if (await IsDuplicateEnquiryNoAsync(entity.EnquiryNo, entity.EnquiryId, entity.CustId))
                    {
                        throw new InvalidOperationException("Enquiry No is already exists.");
                    }
                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    // 🔹 Insert
                    await _unitOfWork.EnquirySaless.CreateAsync(entity);

                    foreach (var sub in entity.EnquirySalesSub)
                    {
                        var costCenterIds = entity.EnquirySalesSub
                                            .Where(sub => sub.CostCenterId.HasValue)
                                            .Select(sub => sub.CostCenterId.Value)
                                            .Distinct()
                                            .ToList();

                        if (costCenterIds.Any())
                        {
                            // ✅ Get all CostCenters that match those IDs
                            var costCenters = await _unitOfWork.CostCenters.GetQueryable()
                                .Where(c => costCenterIds.Contains(c.Id))
                                .ToListAsync();

                            // ✅ Update them in memory
                            foreach (var costCenter in costCenters)
                            {
                                costCenter.AssToEnq = true;
                                await _unitOfWork.CostCenters.UpdateAsync(costCenter);
                            }
                            await _unitOfWork.SaveAsync();
                        }
                    }

                }
                else
                {
                    // 🔹 Update existing Quote
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    foreach (var subVM in enquirySalesVM.EnquirySalesSubVM)
                    {
                        if (subVM.EnquiryId == 0)
                        {
                            // New sub
                            if (!subVM.CostCenterId.HasValue) continue;

                            var costCenter = await _unitOfWork.CostCenters.GetAsync(subVM.CostCenterId.Value);
                            if (costCenter == null) continue;

                            costCenter.AssToEnq = true;
                            await _unitOfWork.CostCenters.UpdateAsync(costCenter);
                            await _unitOfWork.SaveAsync();
                        }

                    }

                    await _unitOfWork.EnquirySaless.UpdateAsync(entity);
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

               // Reload with navigation properties
                var savedEntity = await _unitOfWork.EnquirySaless
                    .GetQueryable()
                    .Include(q => q.EnquirySalesSub).ThenInclude(s => s.Item)
                    .Include(q => q.EnquirySalesSub).ThenInclude(s => s.CostCenter)
                    .Include(q => q.Customer)
                    .FirstOrDefaultAsync(q => q.EnquiryId == entity.EnquiryId);

                return _mapper.Map<EnquirySalesVM>(savedEntity!);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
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


        public async Task DeleteAndResequenceAsync(EnquirySalesSubVM subitem, EnquirySalesVM enquiry)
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
            try
            {
                var enquiry = await _unitOfWork.EnquirySaless
                    .FirstOrDefaultAsync(e => e.EnquiryId == enquiryId);

                if (enquiry == null)
                    return false;

                var deleted = await _unitOfWork.EnquirySaless.DeleteAsync(enquiryId);
                if (deleted)
                {
                    await _unitOfWork.SaveAsync();
                    await _loggingService.LogUserAction(
                      UserName: await _currentUserService.GetUsernameAsync(),
                      Machine: _currentUserService.MachineName,
                      IP_Address: _currentUserService.IpAddress,
                      screen: "EnquirySales List",
                      action: $"Deleted EnquirySales: {enquiry.EnquiryNo}",
                      additionalInfo: $"Enquiry Id: {enquiry.EnquiryId}"
                    );

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to delete EnquirySales in DeleteEnquiryAsync for EnquiryId: {enquiryId}"
                );
                throw;
            }
        }


















        public async Task<EnquirySales> CreateEnquiryAsync(EnquirySales enquiry)
        {
            try
            {
                if (await IsDuplicateEnquiryNoAsync(enquiry.EnquiryNo, enquiry.EnquiryId, enquiry.CustId))
                {
                    await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), _currentUserService.MachineName, _currentUserService.IpAddress, "Enquiry", $"Failed to create duplicate Enquiry Sales: {enquiry.EnquiryNo}", "");
                    throw new InvalidOperationException("Enquiry No is already exists.");
                }

                enquiry.CreatedBy = await _currentUserService.GetUsernameAsync();
                enquiry.CreatedDate = DateTime.Now;

                await _unitOfWork.EnquirySaless.CreateAsync(enquiry);
                await _unitOfWork.SaveAsync();

                var costCenterIds = enquiry.EnquirySalesSub
                                   .Where(x => x.CostCenterId.HasValue)
                                   .Select(x => x.CostCenterId.Value)
                                   .Distinct()
                                   .ToList();

                //foreach (var costId in costCenterIds)
                //{
                //    await _unitOfWork.CostCenters.update_CostCenter_Details(costId);
                //}

                await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), Environment.MachineName, _currentUserService.IpAddress, "EnquirySales", $"Created EnquirySales: {enquiry.EnquiryNo}", "");
                return enquiry;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to create EnquirySales in CreateEnquiryAsync for EnquiryNo: {enquiry.EnquiryNo}"
                );
                return null;
            }
        }

        public async Task<EnquirySales> UpdateEnquiryAsync(EnquirySales enquiry)
        {
            try
            {

                enquiry.ModifiedBy = await _currentUserService.GetUsernameAsync();
                enquiry.ModifiedDate = DateTime.Now;

                await _unitOfWork.EnquirySaless.UpdateAsync(enquiry);
                var existingSubs = await _unitOfWork.EnquirySalesSubs.FindAsync(s => s.EnquiryId == enquiry.EnquiryId);
                foreach (var sub in existingSubs)
                {
                    await _unitOfWork.EnquirySalesSubs.DeleteAsync(sub.EnquirySubId);
                }
                await _unitOfWork.SaveAsync();
                // 3. Insert new sub-items
                foreach (var sub in enquiry.EnquirySalesSub)
                {
                    sub.EnquiryId = enquiry.EnquiryId; // make sure FK is set
                    await _unitOfWork.EnquirySalesSubs.CreateAsync(sub);
                  //  await _unitOfWork.CostCenters.update_CostCenter_Details((int)sub.CostCenterId);
                }

;
                await _unitOfWork.SaveAsync();
                await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), Environment.MachineName, _currentUserService.IpAddress, "EnquirySales", $"Updated EnquirySales: {enquiry.EnquiryNo}", "");
                return enquiry;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to update EnquirySales in UpdateEnquiryAsync for EnquiryId: {enquiry.EnquiryId}"
                );
                throw;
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
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to retrieve all items in GetItemDetails method."
                );
                return null;
            }
        }
        public async Task<bool> upDateEnquirSalesCancel(int EnquiryId)
        {
            try
            {
                var cancel = await _unitOfWork.EnquirySaless.CancelEnquirySalesAsync(EnquiryId);
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to Update enquirySales Cancel in upDateEnquirSalesCancel method."
                );
                return false;
            }
        }
        public async Task<bool> revertEnquirySales(int EnquiryId)
        {
            try
            {
                await _unitOfWork.EnquirySaless.RevertEnquirySalesAsync(EnquiryId);
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to Update enquirySales Cancel in revertEnquirySales method."
                );
                return false;
            }
        }




        public int Check_Attachment_Item(int itemId)
        {
            try
            {
                int count = _unitOfWork.EnquirySaless.Check_Attachment_Item(itemId);
                return count;
            }
            catch (Exception ex)
            {
                _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to retrieve enquirySales in Check_Attachment_Item method."
                );

                return 0;
            }
        }
        





        public async Task RemoveEnquirySubItemAsync(int ItemId, int EnquiryId, int EnquirySubId)
        {
            try
            {
                await _unitOfWork.EnquirySalesSubs.RemoveEnquirySubItemAsync(ItemId, EnquiryId, EnquirySubId);

            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to delete enquirySalesSub in RemoveEnquirySubItemAsync method."
                );

            }
        }

    }

}
