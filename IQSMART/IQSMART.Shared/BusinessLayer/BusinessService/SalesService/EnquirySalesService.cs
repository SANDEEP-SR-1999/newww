using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.SalesService
{
    public class EnquirySalesService : IEnquirySalesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public EnquirySalesService(IUnitOfWork unitOfWork, ILoggingService loggingService, CurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<EnquirySales?> GetEnquiryAsync(int enquiryId)
        {
            try
            {

                var enquiry = await _unitOfWork.EnquirySaless.GetAsync(enquiryId);
                if (enquiry == null)
                    return null;


                var subItems = await _unitOfWork.EnquirySalesSubs
                    .FindAsync(s => s.EnquiryId == enquiryId);


                enquiry.EnquirySalesSubs = subItems.ToList();

                return enquiry;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to get GetEnquiryAsync in EnquirySales from EnquirySalesService with EnquiryId: {enquiryId}");
                return null;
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

                var costCenterIds = enquiry.EnquirySalesSubs
                                   .Where(x => x.CostCenterId.HasValue)
                                   .Select(x => x.CostCenterId.Value)
                                   .Distinct()
                                   .ToList();

                foreach (var costId in costCenterIds)
                {
                    await _unitOfWork.CostCenters.update_CostCenter_Details(costId);
                }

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
                foreach (var sub in enquiry.EnquirySalesSubs)
                {
                    sub.EnquiryId = enquiry.EnquiryId; // make sure FK is set
                    await _unitOfWork.EnquirySalesSubs.CreateAsync(sub);
                    await _unitOfWork.CostCenters.update_CostCenter_Details((int)sub.CostCenterId);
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

        public async Task<IEnumerable<EnquirySales>> GetAllEnquiryAsync(string? keyword = null)
        {
            try
            {
                var enquirySales = await _unitOfWork.EnquirySaless.GetAllAsync();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim().ToLower();

                    enquirySales = enquirySales.Where(c =>
                        (!string.IsNullOrEmpty(c.EnquiryNo) && c.EnquiryNo.ToLower().Contains(keyword)) ||
                        (c.CustId != null && c.CustId.ToString().Contains(keyword))  // Match CustId also
                    );
                }

                return enquirySales.OrderByDescending(c => c.CreatedDate).ToList();

            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to get all EnquirySales in GetAllEnquiryAsync with keyword: {keyword}"
                );
                return Enumerable.Empty<EnquirySales>();
            }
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
        public async Task<List<CostCenterVM>> ToCostCentreDetails(int CustId)
        {
            try
            {
                var costcentre = await _unitOfWork.CostCenters.GetAllAsync();

                return costcentre
                    .Where(x => x.CustId == CustId &&
                               (x.AssToEnq == null || x.AssToEnq == false) &&
                               (x.AssToQuote == null || x.AssToQuote == false) &&
                               (x.AssToMfgPO == null || x.AssToMfgPO == false))
                    .Select(x => new CostCenterVM
                    {
                        CostCentreId = x.Id,
                        CostCetreNo = x.ProjectNo
                    })
                    .ToList();

            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to retrieve all Costcentre in ToCostCentreDetails method."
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
        public async Task<bool> Check_exist(int EnquiryId)
        {
            try
            {
                var enquiry = await _unitOfWork.EnquirySaless
                    .FirstOrDefaultAsync(e => e.EnquiryId == EnquiryId);

                if (enquiry == null)
                    return false;

                if (enquiry != null)
                {
                    var exist = enquiry.EnquirySalesSubs
                        .Where(sub => sub.Qty != sub.BalQty)
                        .ToList();

                    if (exist.Count == 0)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return true;

                }

            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(
                   ex,
                   $"Failed to retrive enquirySales  in Check_exist method."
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

        public async Task<List<EnquirySales>> to_Get_Customer_EnquiryList()
        {
            try
            {
                var enquiries = await _unitOfWork.EnquirySaless.to_Get_Customer_EnquiryList();
                if (enquiries != null)
                {
                    foreach (var e in enquiries)
                    {
                        e.CustomerName = e.Customer?.CustName ?? string.Empty;
                    }

                }


                return enquiries;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to retrieve enquirySales in to_Get_Customer_EnquiryList method."
                );

                return new List<EnquirySales>();
            }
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
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to retrieve enquirySales in to_Get_Customer_EnquiryList method."
                );

                return null;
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
