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
    public class UOMRepository : Repository<UOM>, IUOMRepository
    {
        private readonly ApplicationDbContext _db;
        public UOMRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
    }
}
