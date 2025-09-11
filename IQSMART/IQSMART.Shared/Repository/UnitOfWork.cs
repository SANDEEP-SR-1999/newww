using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Data.Planning;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccounts;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccountsRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdmins;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.ICompany;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGenerals;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResource_Master;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.ITermsAndConditions;
using IQSMART.Shared.Repository.IRepository.IPlanningRepository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgLeads;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgQuotation;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesEnquiry;
using IQSMART.Shared.Repository.IRepository.IUtilitiesRepository;
using IQSMART.Shared.Repository.MasterRepository.Accounts;
using IQSMART.Shared.Repository.MasterRepository.AdminRepository;
using IQSMART.Shared.Repository.MasterRepository.Admins;
using IQSMART.Shared.Repository.MasterRepository.Company;
using IQSMART.Shared.Repository.MasterRepository.ExpenseRepository;
using IQSMART.Shared.Repository.MasterRepository.GeneralRepository;
using IQSMART.Shared.Repository.MasterRepository.Generals;
using IQSMART.Shared.Repository.MasterRepository.HumanResourceMaster;
using IQSMART.Shared.Repository.MasterRepository.Items;
using IQSMART.Shared.Repository.MasterRepository.ItemsRepository;
using IQSMART.Shared.Repository.MasterRepository.MasterSettings;
using IQSMART.Shared.Repository.MasterRepository.TermsAndCondition;
using IQSMART.Shared.Repository.PlanningRepository;
using IQSMART.Shared.Repository.SalesAndLabourRepository.MfgLeads;
using IQSMART.Shared.Repository.SalesAndLabourRepository.MfgQuotation;
using IQSMART.Shared.Repository.SalesAndLabourRepository.SalesEnquiry;
using IQSMART.Shared.Repository.UtilitiesRepository;
using IQSMART.Shared.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;

namespace IQSMART.Shared.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        private readonly TenantDbContextFactory _dbFactory;

        //Screen management
        public IScreenRepository Screens { get; private set; }
        public IScreenManagementRepository ScreenManagements { get; private set; }

        public ITermsAndConditionsRepository TermsAndConditions { get; private set; }

        //Correspondence
        public ICorrespondanceRepository Correspondances { get; private set; }
        

        //users
        public IUserRepository Users { get; private set; }
        public IUserRightsRepository UserRights { get; private set; }
        public IUserAuthorityRepository UserAuthorities { get; private set; }


        //Inventory
        public ICategoryRepository Categories { get; private set; }
        public IUOMRepository UOMs { get; private set; }
        public IStoreRepository Stores { get; private set; }
        public IRawMaterialRepository RawMaterial { get; private set; }
        public IFactorRepository Factors { get; private set; }
        public IProcessRepository Processes { get; private set; }
        public IMachineRepository Machines { get; private set; }
        public IGroupingRepository Groupings { get; private set; }
        public IGroupingSubRepository GroupingSubs { get; private set; }
        public IItemRepository ItemRepositories { get; private set; }
        public IHSNMasterRepository HSNMasters { get; private set; }
        public IItemProductAssignRepository ItemProductAssigns { get; private set; }
        public IAssemblyRepository AssmblyDefs { get; private set; }
        public ICompMasterRepository CompMasters { get; private set; }
        public IItemSubRepository ItemSubs { get; private set; }
        public IProcessFlowChartRepository ProcessFlowCharts { get; private set; }


        // General
        public IStateRepository States { get; private set; }
        public ICustomerRepository Customers { get; private set; }
        public ICustomerIndirectRepository CustomerIndirects { get; private set; }
        public IContactPersonRepository ContactPersons { get; private set; }
        public IVendorRepository Vendors { get; private set; }
        public IVendorContactRepository VendorContacts { get; private set; }
        public IVendorInDirectRepository VendorInDirects { get; private set; }

        //Accounts
        public IExpenseRepository Expenses { get; private set; }
        public ICurrencyRepository Currencyis { get; private set; }
        public IIncomeRepository Incomes { get; private set; }
        public ICurrencyTodayRepository CurrencyTodays { get; private set; }
        public IBanksRepository Banks { get; private set; }
        public IProjectTypeMasterRepository ProjectTypeMasters { get; private set; }
        public ICostCenterRepository CostCenters { get; private set; }

        //Human Resource
        public IStaffRepository Staffs { get; private set; }
        public IStaffFamilyDetailRepository StaffFamilyDetails { get; private set; }
        public IStaffEducationRepository StaffEducations { get; private set; }
        public IStaffEmergencyRepository StaffEmergencys { get; private set; }
        public ILeaveTypeRepository LeaveTypes { get; private set; }
        public IEmployeeLeaveBalanceRepository EmployeeLeaveBalances { get; private set; }
        public ILeaveApplicationRepository LeaveApplications { get; private set; }

        public IDailyLeaveRecordRepository DailyLeaveRecords { get; private set; }
        public IShiftAllocationRepository ShiftAllocations { get; private set; }
        public IHolidayListRepository HolidayLists { get; private set; }

        //Company
        public ICompanyRepository Companies { get; private set; }

        //Manufacturing
        public ILeadsRepository Leads { get; private set; }

        public IEnquirySalesRepository EnquirySaless { get; private set; }
        public IEnquirySalesSubRepository EnquirySalesSubs { get; private set; }

        public IMfgQuoteRepository MfgQuotes { get; private set; }
        public IMfgQuoteSubRepository MfgQuoteSubs { get; private set; }

        //Planning 
        public IApprovalHistoryRepository ApprovalHistories { get; private set; }


        public UnitOfWork(ApplicationDbContext db, IPasswordHasher<User> passwordHasher, ILoggingService loggingService,
                            CurrentUserService currentUserService, TenantDbContextFactory dbFactory)
        {
            _db = db;
            _dbFactory = dbFactory;
            //Admins
            Users = new UserRepository(db, passwordHasher, loggingService, currentUserService);
            UserRights = new UserRightsRepository(db, loggingService);
            UserAuthorities = new UserAuthorityRepository(db, loggingService, currentUserService);

            //Inventory
            Categories = new CategoryRepository(db, loggingService, currentUserService);
            UOMs = new UOMRepository(db, loggingService);
            States = new StateRepository(db, loggingService);
            Currencyis = new CurrencyRepository(db, loggingService, currentUserService);
            Screens = new ScreenRepository(db, loggingService);
            Stores = new StoreRepository(db, loggingService, currentUserService);
            RawMaterial = new RawMaterialRepository(db, loggingService, currentUserService);
            Factors = new FactorRepository(db, loggingService, currentUserService);
            Processes = new ProcessRepository(db, loggingService, currentUserService);
            Machines = new MachineRepository(db, loggingService, currentUserService);
            Groupings = new GroupingRepository(db, loggingService, currentUserService);
            GroupingSubs = new GroupingSubRepository(db, loggingService, currentUserService);
            ItemRepositories = new ItemRepository(db, loggingService, currentUserService, dbFactory);
            HSNMasters = new HSNMasterRepository(db, loggingService);
            ItemProductAssigns = new ItemProductAssignRepository(db, loggingService, currentUserService);
            AssmblyDefs = new AssemblyRepository(db, loggingService, currentUserService);
            CompMasters = new CompMasterRepository(db, loggingService, currentUserService);
            ItemSubs = new ItemSubRepository(db, loggingService, currentUserService);
            ProcessFlowCharts = new ProcessFlowChartRepository(db, loggingService, currentUserService);

            //General
            Customers = new CustomerRepository(db, currentUserService, loggingService);
            CustomerIndirects = new CustomerIndirectRepository(db, loggingService, currentUserService);
            ContactPersons = new ContactPersonRepository(db, loggingService, currentUserService);
            Vendors = new VendorRepository(db, loggingService, currentUserService);
            VendorContacts = new VendorContactRepository(db, loggingService, currentUserService);
            VendorInDirects = new VendorInDirectRepository(db, loggingService, currentUserService);

            //Accounts
            Expenses = new ExpenseRepository(db, loggingService, currentUserService);
            Incomes = new IncomeRepository(db, loggingService, currentUserService);
            CurrencyTodays = new CurrencyTodayRepository(db, loggingService, currentUserService);
            Banks = new BanksRepository(db, loggingService, currentUserService);
            Companies = new CompanyRepository(db, loggingService, currentUserService);
            ProjectTypeMasters = new ProjectTypeMasterRepository(db, loggingService, currentUserService);
            CostCenters = new CostCenterRepository(db, loggingService, currentUserService);

            //Human Resource
            HolidayLists = new HolidayListRepository(db, loggingService, currentUserService);
            Staffs = new StaffRepository(db, loggingService, currentUserService);
            StaffEmergencys = new StaffEmergencyRepository(db, loggingService, currentUserService);
            StaffFamilyDetails = new StaffFamilyDetailRepository(db, loggingService, currentUserService);
            StaffEducations = new StaffEducationRepository(db, loggingService, currentUserService);
            LeaveTypes = new LeaveTypeRepository(db, loggingService, currentUserService);
            EmployeeLeaveBalances = new EmployeeLeaveBalanceRepository(db, loggingService, currentUserService);
            LeaveApplications = new LeaveApplicationRepository(db, loggingService, currentUserService);
            DailyLeaveRecords = new DailyLeaveRecordRepository(db, loggingService, currentUserService);
            ShiftAllocations = new ShiftAllocationRepository(db, loggingService, currentUserService);

            //Settings 
            ScreenManagements = new ScreenManagementRepository(db, loggingService);
            TermsAndConditions = new TermsAndConditionsRepository(db, loggingService, currentUserService);

            //Manufacturing
            Leads = new LeadsRepository(db, loggingService, currentUserService);

            EnquirySaless = new EnquirySalesRepository(db, loggingService, currentUserService);
            EnquirySalesSubs = new EnquirySalesSubRepository(db, loggingService, currentUserService);

            MfgQuotes = new MfgQuoteRepository(db, loggingService, currentUserService);
            MfgQuoteSubs = new MfgQuoteSubRepository(db, loggingService, currentUserService);

            //Planning
            ApprovalHistories = new ApprovalHistoryRepository(db, loggingService, currentUserService);


            //Correspondence
            Correspondances = new CorrespondanceRepository(db, loggingService, currentUserService);

        }

        public async Task<int> SaveAsync()
        {
            return await _db.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _db.Database.BeginTransactionAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }


}
