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
    public class ExpenseRepository : Repository<Expense>, IExpenseRepository
    {
        private readonly ApplicationDbContext _db;

        public ExpenseRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public override async Task<Expense> UpdateAsync(Expense obj)
        {
            var existing = await _db.Expense.FirstOrDefaultAsync(c => c.ExpenseCode == obj.ExpenseCode);
            if (existing != null)
            {
                existing.ExpenseCode = obj.ExpenseCode;
                existing.ExpenseName = obj.ExpenseName;
                existing.ExpenseDesc = obj.ExpenseDesc;
                existing.IsDirect= obj.IsDirect;
                existing.ModifiedBy = obj.ModifiedBy;
                existing.ModifiedDate = DateTime.Now;
                return existing;
            }

            return new Expense();
        }
    }
}
