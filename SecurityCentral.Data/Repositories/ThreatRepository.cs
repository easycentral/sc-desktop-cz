using SecurityCentral.Data.DbContext;
using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public class ThreatRepository : IThreatRepository
    {
        private readonly SCdesktopDbContext _dbContext;
        public ThreatRepository(SCdesktopDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public Threat? GetById(int id)
        {
            return _dbContext.Threats.Find(id);
        }
        public Threat? GetByName(string name)
        {
            return _dbContext.Threats.FirstOrDefault(t => t.Name==name);
        }

        public IEnumerable<Threat> GetAll()
        {
            return _dbContext.Threats;
        }

        public void Add(Threat threat)
        {
            _dbContext.Threats.Add(threat);
            _dbContext.SaveChanges();
        }

        public void Update(Threat threat)
        {
            _dbContext.Threats.Update(threat);
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var item = _dbContext.Threats.Find(id);
            if (item != null)
            {
                _dbContext.Threats.Remove(item);
                _dbContext.SaveChanges();
            }
        }

    }
}
