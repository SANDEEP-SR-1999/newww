using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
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
