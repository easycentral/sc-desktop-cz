using SecurityCentral.Data.DbContext;
using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public class ThreatTypeRepository : IThreatTypeRepository
    {
        private readonly SCdesktopDbContext _dbContext;
        public ThreatTypeRepository(SCdesktopDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public ThreatType? GetById(int id)
        {
            return _dbContext.ThreatTypes.Find(id);
        }

        public IEnumerable<ThreatType> GetAll()
        {
            return _dbContext.ThreatTypes;
        }

        public void Add(ThreatType threatType)
        {
            _dbContext.ThreatTypes.Add(threatType);
            _dbContext.SaveChanges();
        }

        public void Update(ThreatType threatType)
        {
            _dbContext.ThreatTypes.Update(threatType);
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var item = _dbContext.ThreatTypes.Find(id);
            if (item != null)
            {
                _dbContext.ThreatTypes.Remove(item);
                _dbContext.SaveChanges();
            }
        }


    }
}
