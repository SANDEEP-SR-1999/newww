using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService
{
    public class TermsAndConditionsService : ITermsAndConditionsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _userService;

        public TermsAndConditionsService(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
            CurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _userService = userService;
        }

        public async Task<IEnumerable<TermsAndConditions>> GetAllAsync()
        {
            return await _unitOfWork.TermsAndConditions.GetAllAsync();
        }

        public async Task<TermsAndConditions> GetByIdAsync(int id)
        {
            return await _unitOfWork.TermsAndConditions.GetAsync(id);
        }

        public async Task<TermsAndConditions> CreateAsync(TermsAndConditions model)
        {
            try
            {
                model.CreatedDate = DateTime.UtcNow;
                model.CreatedBy = await _userService.GetUsernameAsync(); // TODO: Replace with CurrentUserService
                await _unitOfWork.TermsAndConditions.CreateAsync(model);
                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(await _userService.GetUsernameAsync(),
                    _userService.MachineName, 
                    _userService.IpAddress, "Terms and Conditions", "Created", $"Created T&C: {model.Title}");
                return model;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error while creating Terms & Conditions");
                throw;
            }
        }

        public async Task<TermsAndConditions> UpdateAsync(TermsAndConditions model)
        {
            try
            {
                model.ModifiedDate = DateTime.UtcNow;
                model.ModifiedBy = "System"; // TODO: Replace with CurrentUserService
                await _unitOfWork.TermsAndConditions.UpdateAsync(model);
                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(await _userService.GetUsernameAsync(),
                   _userService.MachineName,
                   _userService.IpAddress, "Terms and Conditions", "Updated", $"Updated T&C: {model.Title}");
                return model;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error while updating Terms & Conditions");
                throw;
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteTermsAsync(int id)
        {
            try
            {
                // Quotation
                bool hasQuote = await _unitOfWork.MfgQuotes
                    .AnyAsync(e => e.TermsId == id);
                if (hasQuote)
                    return (false, "Cannot delete. Terms is referenced in Manufacturing Quotation.");






                return (true, "Terms And Conditions can be safely deleted.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking customer delete eligibility", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var obj = await _unitOfWork.TermsAndConditions.GetAsync(id);
                if (obj == null) return false;

                await _unitOfWork.TermsAndConditions.DeleteAsync(id);
                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(await _userService.GetUsernameAsync(),
                   _userService.MachineName,
                   _userService.IpAddress, "Terms and Conditions", "Deleted", $"Deleted T&C: {obj.Title}");
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error while deleting Terms & Conditions");
                throw;
            }
        }
    }
}
