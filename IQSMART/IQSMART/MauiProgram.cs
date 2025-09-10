
using IQSMART.Services;
using IQSMART.Shared.Authentication;
using IQSMART.Shared.BusinessLayer.BusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ILeadservice;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IAccountsService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IHRMasterservice;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.BusinessLayer.BusinessService.LeadService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService.AccountsService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService.HRMasterService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService.InventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.PlanningService;
using IQSMART.Shared.BusinessLayer.BusinessService.SalesService;
using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Repository;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccounts;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccountsRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGenerals;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems;
using IQSMART.Shared.Repository.IRepository.IUtilitiesRepository;
using IQSMART.Shared.Repository.MasterRepository.Accounts;
using IQSMART.Shared.Repository.MasterRepository.AdminRepository;
using IQSMART.Shared.Repository.MasterRepository.ExpenseRepository;
using IQSMART.Shared.Repository.MasterRepository.GeneralRepository;
using IQSMART.Shared.Repository.MasterRepository.Generals;
using IQSMART.Shared.Repository.MasterRepository.Items;
using IQSMART.Shared.Repository.MasterRepository.ItemsRepository;
using IQSMART.Shared.Repository.UtilitiesRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.Services.MultiCompanyService;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;

namespace IQSMART
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Register EF Core DbContext with SQL Server connection
            builder.Services.AddScoped<ITenantProvider, TenantProvider>();
            builder.Services.AddScoped<TenantDbContextFactory>();
            builder.Services.AddScoped<ExcelExportService>();

            builder.Services.AddScoped<ApplicationDbContext>(sp =>
            {
                var factory = sp.GetRequiredService<TenantDbContextFactory>();
                return factory.CreateDbContext();
            });

            //for Master Database in Cloud
            //builder.Services.AddDbContext<MasterDbContext>(options =>
            //    options.UseSqlServer("Server=154.61.76.112,1533;Database=IQSmartDb_Master;User Id=bspl;Password=U^b1p7j61;TrustServerCertificate=True;MultipleActiveResultSets=true;"));
            builder.Services.AddDbContext<MasterDbContext>(options =>
                options.UseSqlServer("Server=DESKTOP-47PUCC7;Database=IQSmartDb_Master;User Id=sa;Password=aDMIN@123;TrustServerCertificate=True;MultipleActiveResultSets=true;"));


            // Add device-specific services used by the IQSMART.Shared project
            builder.Services.AddMudServices();
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            // Registering HttpClient with a custom timeout
            builder.Services.AddScoped<HttpClient>(sp =>
            {
                return new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(30)
                };
            });

            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
            builder.Services.AddScoped<CurrentUserService>();
            builder.Services.AddScoped<IColumnPreferenceService, ColumnPreferenceService>();
            builder.Services.AddScoped<ILoggingService, FileLoggingService>();
            builder.Services.AddScoped<ICorrespondanceRepository, CorrespondanceRepository>();
            builder.Services.AddScoped<IFileUploadService, MauiFileUploadService>();
            builder.Services.AddSingleton<IFileOpener, DesktopFileOpener>();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();
            builder.Services.AddScoped<IUOMRepository, UOMRepository>();
            builder.Services.AddScoped<IStateRepository, StateRepository>();
            builder.Services.AddScoped<IUserRightsRepository, UserRightsRepository>();
            builder.Services.AddScoped<IStoreRepository, StoreRepository>();
            builder.Services.AddScoped<IRawMaterialRepository, RawMaterialRepository>();
            builder.Services.AddScoped<IFactorRepository, FactorRepository>();
            builder.Services.AddScoped<IProcessRepository, ProcessRepository>();
            builder.Services.AddScoped<IMachineRepository, MachineRepository>();
            builder.Services.AddScoped<IGroupingRepository, GroupingRepository>();
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<ICustomerIndirectRepository, CustomerIndirectRepository>();
            builder.Services.AddScoped<IContactPersonRepository, ContactPersonRepository>();

            builder.Services.AddScoped<IAssemblyRepository, AssemblyRepository>();
            builder.Services.AddScoped<IItemRepository, ItemRepository>();

            builder.Services.AddScoped<IVendorRepository, VendorRepository>();
            builder.Services.AddScoped<IVendorContactRepository, VendorContactRepository>();
            builder.Services.AddScoped<IVendorInDirectRepository, VendorInDirectRepository>();
            builder.Services.AddScoped<ICurrencyTodayRepository, CurrencyTodayRepository>();

            //Services for Master Data
            builder.Services.AddScoped<ICommonService, CommonService>();
            builder.Services.AddScoped<ICalculationService, CalculationService>();

            builder.Services.AddScoped<ILeaveApplicationService, LeaveApplicationService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IBankService, BankService>();
            builder.Services.AddScoped<ICompanyService, CompanyService>();
            builder.Services.AddScoped<ITermsAndConditionsService, TermsAndConditionsService>();

            builder.Services.AddScoped<ILeadService, LeadService>();
            builder.Services.AddScoped<IEnquirySalesService, EnquirySalesService>();
            builder.Services.AddScoped<IMfgQuotationService, MfgQuotationService>();

            builder.Services.AddScoped<IApprovalService, ApprovalService>();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
