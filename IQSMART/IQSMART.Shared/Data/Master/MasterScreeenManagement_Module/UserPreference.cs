using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.MasterScreeenManagement
{
    public class UserPreference
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? ScreenName { get; set; }
        public string? PreferenceJson { get; set; }
    }
}
