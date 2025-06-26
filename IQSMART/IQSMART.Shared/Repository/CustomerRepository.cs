using IQSMART.Shared.Data;
using IQSMART.Shared.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        private readonly ApplicationDbContext _db;

        public CustomerRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<bool> ExistsByNameAsync(string CustName, int? excludeId = null)
        {
            return await _db.Customer.AnyAsync(c => c.CustName == CustName && (!excludeId.HasValue || c.CustId != excludeId.Value));
        }
        public override async Task<Customer> UpdateAsync(Customer obj)
        {
            var existing = await _db.Customer.FirstOrDefaultAsync(c => c.CustId == obj.CustId);
            if (existing != null)
            {
                existing.CustName = obj.CustName;
                existing.CustAddr = obj.CustAddr;
                existing.GSTNo = obj.GSTNo;
                existing.PANNo = obj.PANNo;
                existing.VenderCode = obj.VenderCode;
                existing.ContactNo = obj.ContactNo;
                existing.StateId = obj.StateId;
                existing.StateName = obj.StateName;
                existing.State = obj.State;
                existing.OpenBal = obj.OpenBal;
                existing.OpenBalPndg = obj.OpenBalPndg;
                existing.OpenBalDate = obj.OpenBalDate;
                existing.Email = obj.Email;
                existing.Inactive = obj.Inactive;
                existing.CreatedBy = obj.CreatedBy;
                existing.CreatedDate = obj.CreatedDate;
                existing.ModifiedBy = obj.ModifiedBy;
                existing.ModifiedDate = obj.ModifiedDate;
                existing.Remark = obj.Remark;
                existing.PinCode = obj.PinCode;
                existing.Scope = obj.Scope;
                existing.BusiType = obj.BusiType;
                existing.TanNo = obj.TanNo;
                existing.CINNo = obj.CINNo;
                existing.RejectRetrac = obj.RejectRetrac;
                existing.CurrId = obj.CurrId;
                existing.BankDetails = obj.BankDetails;
                existing.Location = obj.Location;
                existing.Distance = obj.Distance;
                existing.TDS = obj.TDS;
                existing.TDSExmptdAmt = obj.TDSExmptdAmt;
                existing.TDSBillval = obj.TDSBillval;
                existing.TDSDeductper = obj.TDSDeductper;
                existing.TdsDeduct = obj.TdsDeduct;
                existing.SupTyp = obj.SupTyp;
                existing.TdsDeductInSales = obj.TdsDeductInSales;
                existing.LineId = obj.LineId;
                existing.TaxValidate = obj.TaxValidate;


                return existing;
            }

            return new Customer();
        }
    }
}
