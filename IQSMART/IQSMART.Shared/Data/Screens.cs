using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data
{
    public class Screens
    {
        public int Id { get; set; }
        public int ScreenCode { get; set; }
        public string ScreenName { get; set; }

        public ICollection<UserRights> UserRights { get; set; }

    }
}
