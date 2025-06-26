using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public interface IColumnPreferenceService
    {
        Task<List<GridColumn>> LoadPreferencesAsync(string screenName, string userId);
        Task SavePreferencesAsync(string screenName, string userId, List<GridColumn> settings);
    }

}
