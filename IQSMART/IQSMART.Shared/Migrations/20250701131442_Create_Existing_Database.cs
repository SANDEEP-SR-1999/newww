using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class Create_Existing_Database : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    CategoryCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CategoryDesc = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.CategoryCode);
                });

            migrationBuilder.CreateTable(
                name: "Currency",
                columns: table => new
                {
                    CurrId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrSub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currency", x => x.CurrId);
                });

            migrationBuilder.CreateTable(
                name: "Expense",
                columns: table => new
                {
                    ExpenseCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpenseName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ExpenseDesc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDirect = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expense", x => x.ExpenseCode);
                });

            migrationBuilder.CreateTable(
                name: "Factors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Factors = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Factors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Grouping",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FRCNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LeadTime = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grouping", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "HSNMaster",
                columns: table => new
                {
                    Slno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HSNCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HSNcode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Required = table.Column<bool>(type: "bit", nullable: false),
                    HSNCategory = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HSNMaster", x => x.Slno);
                });

            migrationBuilder.CreateTable(
                name: "Machine",
                columns: table => new
                {
                    MachineId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    SerialNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Identification = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Make = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MachineCapacity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MachineModel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MachineAccuracy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MachineHrRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Machine", x => x.MachineId);
                });

            migrationBuilder.CreateTable(
                name: "Process",
                columns: table => new
                {
                    ProcessId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    HrlyRate = table.Column<float>(type: "real", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Process", x => x.ProcessId);
                });

            migrationBuilder.CreateTable(
                name: "RawMaterial",
                columns: table => new
                {
                    RMId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Materials = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Grade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Specification = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Density = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawMaterial", x => x.RMId);
                });

            migrationBuilder.CreateTable(
                name: "ScreenManagements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScreenName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Display = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Topic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Required = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreenManagements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Screens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScreenCode = table.Column<int>(type: "int", nullable: false),
                    ScreenName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Screens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "State",
                columns: table => new
                {
                    StateCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_State", x => x.StateCode);
                });

            migrationBuilder.CreateTable(
                name: "Stores",
                columns: table => new
                {
                    StoreId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoreName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    StoreDesc = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CanIssue = table.Column<bool>(type: "bit", nullable: false),
                    CanAdd = table.Column<bool>(type: "bit", nullable: false),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.StoreId);
                });

            migrationBuilder.CreateTable(
                name: "UOM",
                columns: table => new
                {
                    UnitCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UnitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UOM", x => x.UnitCode);
                });

            migrationBuilder.CreateTable(
                name: "UserPreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScreenName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreferenceJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserPassword = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    email_id = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "GroupingSub",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupingId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: true),
                    Factors = table.Column<int>(type: "int", nullable: true),
                    Processid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupingSub", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GroupingSub_Factors_Factors",
                        column: x => x.Factors,
                        principalTable: "Factors",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GroupingSub_Grouping_GroupingId",
                        column: x => x.GroupingId,
                        principalTable: "Grouping",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupingSub_Process_Processid",
                        column: x => x.Processid,
                        principalTable: "Process",
                        principalColumn: "ProcessId");
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    CustId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustAddr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    GSTNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PANNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    VenderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    StateName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OpenBal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    OpenBalPndg = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    OpenBalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PinCode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BusiType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TanNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CINNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RejectRetrac = table.Column<bool>(type: "bit", nullable: false),
                    CurrId = table.Column<int>(type: "int", nullable: false),
                    BankDetails = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Distance = table.Column<float>(type: "real", nullable: false),
                    TDS = table.Column<float>(type: "real", nullable: true),
                    TDSExmptdAmt = table.Column<float>(type: "real", nullable: true),
                    TDSBillval = table.Column<float>(type: "real", nullable: true),
                    TDSDeductper = table.Column<float>(type: "real", nullable: true),
                    TdsDeduct = table.Column<bool>(type: "bit", nullable: false),
                    SupTyp = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TdsDeductInSales = table.Column<bool>(type: "bit", nullable: false),
                    LineId = table.Column<bool>(type: "bit", nullable: false),
                    TaxValidate = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.CustId);
                    table.ForeignKey(
                        name: "FK_Customer_Currency_CurrId",
                        column: x => x.CurrId,
                        principalTable: "Currency",
                        principalColumn: "CurrId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Customer_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "StateCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vendor",
                columns: table => new
                {
                    VendorCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VendorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VendorAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    PANNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: true),
                    Scope = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    GSTNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CustomerCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    OpenBal = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    OpenBalPndg = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    OpenBalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BusiType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    SSI = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BankAccountNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    BankIFSCCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    BankBranchName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    StateName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    StateCode = table.Column<int>(type: "int", nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PinCode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    TDS = table.Column<float>(type: "real", nullable: true),
                    TDSExmptdAmt = table.Column<float>(type: "real", nullable: true),
                    TDSBillval = table.Column<float>(type: "real", nullable: true),
                    TDSDeductper = table.Column<float>(type: "real", nullable: true),
                    TdsDeduct = table.Column<bool>(type: "bit", nullable: false),
                    IsitPurch = table.Column<bool>(type: "bit", nullable: false),
                    IsitSubCon = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TANNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CINNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RejectionRetract = table.Column<bool>(type: "bit", nullable: false),
                    RejectRetrackSCN = table.Column<bool>(type: "bit", nullable: false),
                    Distance = table.Column<float>(type: "real", nullable: false),
                    TaxValidate = table.Column<bool>(type: "bit", nullable: false),
                    TermsAndCondition = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vendor", x => x.VendorCode);
                    table.ForeignKey(
                        name: "FK_Vendor_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "StateCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Item",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Specification = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DrawingNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QRCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BtOtorMfg = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryCode = table.Column<int>(type: "int", nullable: false),
                    Hide = table.Column<bool>(type: "bit", nullable: false),
                    MeasureUnit = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PurchaseUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitConvert = table.Column<double>(type: "float(18)", precision: 18, scale: 4, nullable: true),
                    RackNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ROL = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: true),
                    MOL = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: true),
                    leadTime = table.Column<int>(type: "int", nullable: true),
                    PartWeight = table.Column<double>(type: "float", nullable: false),
                    BinLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsiderAsRm = table.Column<bool>(type: "bit", nullable: false),
                    Make = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RmId = table.Column<int>(type: "int", nullable: true),
                    Shape = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Density = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    Length = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    Width = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    Height = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    Thickness = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    WallThickness = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    OuterDia = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    InnerDia = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    Weight = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    Rate = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    AltRate = table.Column<double>(type: "float(18)", precision: 18, scale: 3, nullable: false),
                    HSNCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SACCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsServcS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsServcL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CGST = table.Column<double>(type: "float(5)", precision: 5, scale: 3, nullable: false),
                    SGST = table.Column<double>(type: "float(5)", precision: 5, scale: 3, nullable: false),
                    IGST = table.Column<double>(type: "float(5)", precision: 5, scale: 3, nullable: false),
                    Rev = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RevItemId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Item", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_Item_Category_CategoryCode",
                        column: x => x.CategoryCode,
                        principalTable: "Category",
                        principalColumn: "CategoryCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Item_RawMaterial_RmId",
                        column: x => x.RmId,
                        principalTable: "RawMaterial",
                        principalColumn: "RMId");
                    table.ForeignKey(
                        name: "FK_Item_UOM_MeasureUnit",
                        column: x => x.MeasureUnit,
                        principalTable: "UOM",
                        principalColumn: "UnitCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScreenCode = table.Column<int>(type: "int", nullable: false),
                    CanView = table.Column<bool>(type: "bit", nullable: false),
                    CanCreate = table.Column<bool>(type: "bit", nullable: false),
                    CanEdit = table.Column<bool>(type: "bit", nullable: false),
                    CanDelete = table.Column<bool>(type: "bit", nullable: false),
                    IsHide = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRights_Screens_ScreenCode",
                        column: x => x.ScreenCode,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRights_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContactPerson",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    ContactPersonName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PhoneNo = table.Column<string>(type: "nvarchar(33)", maxLength: 33, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactPerson", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactPerson_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomerIndirect",
                columns: table => new
                {
                    AltCustId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    AltCustName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    AltCustAddr1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AltCustAddr2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GSTNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Pincode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: true),
                    PANNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerIndirect", x => x.AltCustId);
                    table.ForeignKey(
                        name: "FK_CustomerIndirect_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssmblyDef",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssmblyID = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    UtilQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    CostCentreID = table.Column<int>(type: "int", nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Cancel = table.Column<bool>(type: "bit", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    Stock = table.Column<bool>(type: "bit", nullable: false),
                    PR = table.Column<bool>(type: "bit", nullable: false),
                    SubConPR = table.Column<bool>(type: "bit", nullable: false),
                    Completed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssmblyDef", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssmblyDef_Item_AssmblyID",
                        column: x => x.AssmblyID,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssmblyDef_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssmblyDef_Process_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemProductAssign",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    ProuctName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemProductAssign", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemProductAssign_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemProductAssign_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryCode", "CategoryDesc", "CategoryName", "CreatedBy", "CreatedDate", "IsSystemDefined", "ModifiedBy", "ModifiedDate" },
                values: new object[,]
                {
                    { 1, "Basic unprocessed materials used in the manufacturing of products.", "RAW MATERIAL", null, null, true, null, null },
                    { 2, "Individual parts or elements that make up a final product or assembly.", "COMPONENT", null, null, true, null, null },
                    { 3, "A group of components put together to form a complete unit or system.", "ASSEMBLY", null, null, true, null, null },
                    { 4, "Tools used to remove material from a workpiece through cutting operations.", "CUTTING TOOLS", null, null, true, null, null },
                    { 5, "Devices used for measuring, inspecting, or testing during production.", "GAUGES & INSTRUMENTS", null, null, true, null, null },
                    { 6, "Custom supports or holders used to securely position workpieces during manufacturing.", "FIXTURES", null, null, true, null, null },
                    { 7, "An assembled unit that is part of a larger final assembly.", "SUB-ASSEMBLY", null, null, true, null, null },
                    { 8, "Partially completed products that require further processing before becoming final goods.", "SEMI-FINISHED GOODS", null, null, true, null, null },
                    { 9, "Standard items purchased from vendors and used directly in production or assembly.", "BOUGHTOUT ITEMS", null, null, true, null, null }
                });

            migrationBuilder.InsertData(
                table: "Currency",
                columns: new[] { "CurrId", "CreatedBy", "CreatedDate", "CurrName", "CurrSub", "IsSystemDefined", "ModifiedBy", "ModifiedDate", "Symbol" },
                values: new object[,]
                {
                    { 1, null, null, "Rupees", "Paise", true, null, null, "₹" },
                    { 2, null, null, "US Dollar", "Cent", true, null, null, "$" },
                    { 3, null, null, "Euro", "Cent", true, null, null, "€" }
                });

            migrationBuilder.InsertData(
                table: "ScreenManagements",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[] { 1, "If enabled, the system will check whether the Material Weight is properly assigned for each component when saving an item.", "Material Weight", false, "Item", "Enable this option to validate component weight before saving the item." });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 1, 1, "User" },
                    { 2, 2, "Category" },
                    { 3, 3, "UOM" },
                    { 4, 4, "State" },
                    { 5, 5, "Currency" },
                    { 6, 6, "User Rights" },
                    { 7, 7, "Store" },
                    { 8, 8, "Raw Material" },
                    { 9, 9, "Factors" },
                    { 10, 10, "Process" },
                    { 11, 11, "Machine" },
                    { 12, 12, "Grouping" },
                    { 13, 13, "Item" },
                    { 14, 14, "HSNMaster" },
                    { 15, 15, "Customer" },
                    { 16, 16, "Expense" },
                    { 17, 17, "Screen Management" },
                    { 18, 18, "Vendor" },
                    { 19, 19, "BOM" }
                });

            migrationBuilder.InsertData(
                table: "State",
                columns: new[] { "StateCode", "IsSystemDefined", "StateName" },
                values: new object[,]
                {
                    { 1, true, "JAMMU AND KASHMIR" },
                    { 2, true, "HIMACHAL PRADESH" },
                    { 3, true, "PUNJAB" },
                    { 4, true, "CHANDIGARH" },
                    { 5, true, "UTTARAKHAND" },
                    { 6, true, "HARYANA" },
                    { 7, true, "DELHI" },
                    { 8, true, "RAJASTHAN" },
                    { 9, true, "UTTAR PRADESH" },
                    { 10, true, "BIHAR" },
                    { 11, true, "SIKKIM" },
                    { 12, true, "ARUNACHAL PRADESH" },
                    { 13, true, "NAGALAND" },
                    { 14, true, "MANIPUR" },
                    { 15, true, "MIZORAM" },
                    { 16, true, "TRIPURA" },
                    { 17, true, "MEGHALAYA" },
                    { 18, true, "ASSAM" },
                    { 19, true, "WEST BENGAL" },
                    { 20, true, "JHARKHAND" },
                    { 21, true, "ODISHA" },
                    { 22, true, "CHHATTISGARH" },
                    { 23, true, "MADHYA PRADESH" },
                    { 24, true, "GUJARAT" },
                    { 25, true, "DAMAN AND DIU" },
                    { 26, true, "DADRA AND NAGAR HAVELI" },
                    { 27, true, "MAHARASHTRA" },
                    { 29, true, "KARNATAKA" },
                    { 30, true, "GOA" },
                    { 31, true, "LAKSHADWEEP" },
                    { 32, true, "KERALA" },
                    { 33, true, "TAMIL NADU" },
                    { 34, true, "PUDUCHERRY" },
                    { 35, true, "ANDAMAN AND NICOBAR" },
                    { 36, true, "TELANGANA" },
                    { 37, true, "ANDHRA PRADESH" },
                    { 38, true, "LADAKH" },
                    { 96, true, "OTHER COUNTRIES" },
                    { 97, true, "Other Territory" },
                    { 99, true, "OTHER COUNTRIES" }
                });

            migrationBuilder.InsertData(
                table: "Stores",
                columns: new[] { "StoreId", "CanAdd", "CanIssue", "CreatedBy", "CreatedDate", "IsSystemDefined", "ModifiedBy", "ModifiedDate", "StoreDesc", "StoreName" },
                values: new object[,]
                {
                    { 1, true, true, null, null, true, null, null, "Central store for all incoming and outgoing materials.", "MAIN STORE" },
                    { 2, true, false, null, null, true, null, null, "Stores all materials received directly from vendors.", "PURCHASE STORE" },
                    { 3, true, false, null, null, true, null, null, "Used for storing items related to subcontract operations.", "SUB-CONTRACT STORE" },
                    { 4, true, false, null, null, true, null, null, "Used for managing labour-related tools and materials.", "LABOUR STORE" },
                    { 5, true, false, null, null, true, null, null, "Holds raw materials and components for internal production use.", "PRODUCTION STORE" },
                    { 6, true, true, null, null, true, null, null, "Stores all rejected or defective materials after quality checks.", "REJECTION STORE" },
                    { 7, true, true, null, null, true, null, null, "Stores items that need rework or correction before reuse.", "REWORK STORE" },
                    { 8, true, true, null, null, true, null, null, "Stores finished products ready for dispatch or delivery.", "FINISH GOODS (FG) STORE" },
                    { 9, true, true, null, null, true, null, null, "Handles items tracked and moved via route cards in production.", "ROUTECARD STORE" }
                });

            migrationBuilder.InsertData(
                table: "UOM",
                columns: new[] { "UnitCode", "IsSystemDefined", "UnitDescription" },
                values: new object[,]
                {
                    { "BAG", true, "BAGS" },
                    { "BAL", true, "BALE" },
                    { "BDL", true, "BUNDLES" },
                    { "BKL", true, "BUCKLES" },
                    { "BOU", true, "BILLION OF UNITS" },
                    { "BOX", true, "BOX" },
                    { "BTL", true, "BOTTLES" },
                    { "BUN", true, "BUNCHES" },
                    { "CAN", true, "CANS" },
                    { "CBM", true, "CUBIC METERS" },
                    { "CCM", true, "CUBIC CENTIMETERS" },
                    { "CMS", true, "CENTIMETERS" },
                    { "CTN", true, "CARTONS" },
                    { "DOZ", true, "DOZENS" },
                    { "DRM", true, "DRUMS" },
                    { "GGK", true, "GREAT GROSS" },
                    { "GMS", true, "GRAMMES" },
                    { "GRS", true, "GROSS" },
                    { "GYD", true, "GROSS YARDS" },
                    { "HRS", true, "HOURS" },
                    { "KGS", true, "KILOGRAMS" },
                    { "KLR", true, "KILOLITRE" },
                    { "KME", true, "KILOMETRE" },
                    { "LTR", true, "LITRES" },
                    { "MLS", true, "MILLI LITRES" },
                    { "MLT", true, "MILILITRE" },
                    { "MM", true, "Mili Meter" },
                    { "MTR", true, "METERS" },
                    { "MTS", true, "METRIC TON" },
                    { "NOS", true, "NUMBERS" },
                    { "OTH", true, "OTHERS" },
                    { "PAC", true, "PACKS" },
                    { "PCS", true, "PIECES" },
                    { "PRS", true, "PAIRS" },
                    { "QTL", true, "QUINTAL" },
                    { "ROL", true, "ROLLS" },
                    { "SCM", true, "Square Centimeter" },
                    { "SET", true, "SETS" },
                    { "SQF", true, "SQUARE FEET" },
                    { "SQM", true, "SQUARE METERS" },
                    { "SQY", true, "SQUARE YARDS" },
                    { "TBS", true, "TABLETS" },
                    { "TGM", true, "TEN GROSS" },
                    { "THD", true, "THOUSANDS" },
                    { "TON", true, "TONNES" },
                    { "TUB", true, "TUBES" },
                    { "UGS", true, "US GALLONS" },
                    { "UNT", true, "UNITS" },
                    { "YDS", true, "YARDS" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "IsActive", "PhoneNumber", "Role", "UserName", "UserPassword", "email_id" },
                values: new object[] { 1, true, "9999999999", 0, "Administrator", "AQAAAAIAAYagAAAAEBDHR4whgjIYMVkEU8I4FUjARxtH1DI/eoKgzld07jJ5NSwY+iIDLIiFRt7Q1YxcYQ==", "admin@example.com" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 1, true, true, true, true, null, null, false, null, 1, null, null, 1 },
                    { 2, true, true, true, true, null, null, false, null, 2, null, null, 1 },
                    { 3, true, true, true, true, null, null, false, null, 3, null, null, 1 },
                    { 4, true, true, true, true, null, null, false, null, 4, null, null, 1 },
                    { 5, true, true, true, true, null, null, false, null, 5, null, null, 1 },
                    { 6, true, true, true, true, null, null, false, null, 6, null, null, 1 },
                    { 7, true, true, true, true, null, null, false, null, 7, null, null, 1 },
                    { 8, true, true, true, true, null, null, false, null, 8, null, null, 1 },
                    { 9, true, true, true, true, null, null, false, null, 9, null, null, 1 },
                    { 10, true, true, true, true, null, null, false, null, 10, null, null, 1 },
                    { 11, true, true, true, true, null, null, false, null, 11, null, null, 1 },
                    { 12, true, true, true, true, null, null, false, null, 12, null, null, 1 },
                    { 13, true, true, true, true, null, null, false, null, 13, null, null, 1 },
                    { 14, true, true, true, true, null, null, false, null, 14, null, null, 1 },
                    { 15, true, true, true, true, null, null, false, null, 15, null, null, 1 },
                    { 16, true, true, true, true, null, null, false, null, 16, null, null, 1 },
                    { 17, true, true, true, true, null, null, false, null, 17, null, null, 1 },
                    { 18, true, true, true, true, null, null, false, null, 18, null, null, 1 },
                    { 19, true, true, true, true, null, null, false, null, 19, null, null, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssmblyDef_AssmblyID_ItemId",
                table: "AssmblyDef",
                columns: new[] { "AssmblyID", "ItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssmblyDef_ItemId",
                table: "AssmblyDef",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_AssmblyDef_ProcessId",
                table: "AssmblyDef",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactPerson_CustId",
                table: "ContactPerson",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_CurrId",
                table: "Customer",
                column: "CurrId");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_StateId",
                table: "Customer",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerIndirect_CustId",
                table: "CustomerIndirect",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupingSub_Factors",
                table: "GroupingSub",
                column: "Factors");

            migrationBuilder.CreateIndex(
                name: "IX_GroupingSub_GroupingId",
                table: "GroupingSub",
                column: "GroupingId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupingSub_Processid",
                table: "GroupingSub",
                column: "Processid");

            migrationBuilder.CreateIndex(
                name: "IX_Item_CategoryCode",
                table: "Item",
                column: "CategoryCode");

            migrationBuilder.CreateIndex(
                name: "IX_Item_MeasureUnit",
                table: "Item",
                column: "MeasureUnit");

            migrationBuilder.CreateIndex(
                name: "IX_Item_RmId",
                table: "Item",
                column: "RmId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemProductAssign_CustId",
                table: "ItemProductAssign",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemProductAssign_ItemId",
                table: "ItemProductAssign",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRights_ScreenCode",
                table: "UserRights",
                column: "ScreenCode");

            migrationBuilder.CreateIndex(
                name: "IX_UserRights_UserId",
                table: "UserRights",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Vendor_StateId",
                table: "Vendor",
                column: "StateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssmblyDef");

            migrationBuilder.DropTable(
                name: "ContactPerson");

            migrationBuilder.DropTable(
                name: "CustomerIndirect");

            migrationBuilder.DropTable(
                name: "Expense");

            migrationBuilder.DropTable(
                name: "GroupingSub");

            migrationBuilder.DropTable(
                name: "HSNMaster");

            migrationBuilder.DropTable(
                name: "ItemProductAssign");

            migrationBuilder.DropTable(
                name: "Machine");

            migrationBuilder.DropTable(
                name: "ScreenManagements");

            migrationBuilder.DropTable(
                name: "Stores");

            migrationBuilder.DropTable(
                name: "UserPreferences");

            migrationBuilder.DropTable(
                name: "UserRights");

            migrationBuilder.DropTable(
                name: "Vendor");

            migrationBuilder.DropTable(
                name: "Factors");

            migrationBuilder.DropTable(
                name: "Grouping");

            migrationBuilder.DropTable(
                name: "Process");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "Item");

            migrationBuilder.DropTable(
                name: "Screens");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Currency");

            migrationBuilder.DropTable(
                name: "State");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "RawMaterial");

            migrationBuilder.DropTable(
                name: "UOM");
        }
    }
}
