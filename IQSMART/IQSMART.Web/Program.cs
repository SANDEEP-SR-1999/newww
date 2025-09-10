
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
using IQSMART.Web.Components;
using IQSMART.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddServerSideBlazor(options =>
{
    options.DetailedErrors = true;
});


//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, TenantProvider>();
builder.Services.AddScoped<TenantDbContextFactory>();
builder.Services.AddScoped<ExcelExportService>();

builder.Services.AddScoped<ApplicationDbContext>(sp =>
{
    var factory = sp.GetRequiredService<TenantDbContextFactory>();
    return factory.CreateDbContext();
});

builder.Services.AddDbContext<MasterDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MasterDb")));



// Add device-specific services used by the IQSMART.Shared project
builder.Services.AddMudServices();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddHttpClient();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddScoped<CurrentUserService>();
builder.Services.AddScoped<IColumnPreferenceService, ColumnPreferenceService>();
builder.Services.AddScoped<ILoggingService, FileLoggingService>();
builder.Services.AddScoped<ICorrespondanceRepository, CorrespondanceRepository>();
builder.Services.AddScoped<IFileUploadService, WebFileUploadService>();
builder.Services.AddScoped<IFileOpener, WebFileOpener>();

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

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ILeaveApplicationService, LeaveApplicationService>();
builder.Services.AddScoped<IBankService, BankService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ITermsAndConditionsService, TermsAndConditionsService>();

//Common services for Master Data
builder.Services.AddScoped<ICommonService, CommonService>();
builder.Services.AddScoped<ICalculationService, CalculationService>();


builder.Services.AddScoped<IMfgQuotationService, MfgQuotationService>();
builder.Services.AddScoped<ILeadService, LeadService>();
builder.Services.AddScoped<IEnquirySalesService, EnquirySalesService>();

builder.Services.AddScoped<IApprovalService, ApprovalService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(IQSMART.Shared._Imports).Assembly);

app.Run();
