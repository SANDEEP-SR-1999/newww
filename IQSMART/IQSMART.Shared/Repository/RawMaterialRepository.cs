using IQSMART.Shared.Data;
using IQSMART.Shared.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository
{
    public class RawMaterialRepository: Repository<RawMaterial>, IRawMaterialRepository
    {
        private readonly ApplicationDbContext _db;

        public RawMaterialRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

    }
}
