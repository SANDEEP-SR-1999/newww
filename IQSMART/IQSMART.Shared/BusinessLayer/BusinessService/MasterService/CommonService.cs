using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService
{
    public class CommonService : ICommonService
    {
       
            private readonly IUnitOfWork _unitOfWork;
            private readonly CurrentUserService _userService;
            private readonly ILoggingService _loggingService;

            public CommonService(IUnitOfWork unitOfWork, CurrentUserService userService, ILoggingService loggingService)
            {
                _unitOfWork = unitOfWork;
                _userService = userService;
                _loggingService = loggingService;
            }


        public async Task<IEnumerable<State>> GetStatesAsync()
        {
            return await _unitOfWork.States.GetAllAsync();
        }

        public async Task<IEnumerable<Currency>> GetCurrenciesAsync()
        {
            return await _unitOfWork.Currencyis.GetAllAsync();
        }
    }
}
