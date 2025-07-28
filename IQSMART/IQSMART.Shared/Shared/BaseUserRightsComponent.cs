using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Shared
{
    public abstract class BaseUserRightsComponent : ComponentBase
    {
        [Inject] protected IUnitOfWork _unitOfWork { get; set; }
        [Inject] protected CurrentUserService _userService { get; set; }

        protected abstract string ScreenName { get; }

        protected List<UserRight> userRights = new();

        protected bool CanView => RightsHelper.HasViewRight(userRights, ScreenName);
        protected bool CanCreate => RightsHelper.HasCreateRight(userRights, ScreenName);
        protected bool CanEdit => RightsHelper.HasEditRight(userRights, ScreenName);
        protected bool CanDelete => RightsHelper.HasDeleteRight(userRights, ScreenName);
        protected bool IsHidden => RightsHelper.IsHidden(userRights, ScreenName);

        protected async Task LoadRightsAsync()
        {
            try
            {
                var userId = await _userService.GetUserIdAsync();
                userRights = await _unitOfWork.UserRights.GetUserRightsWithScreensAsync(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to load user rights", ex);
            }
        }
    }
}
