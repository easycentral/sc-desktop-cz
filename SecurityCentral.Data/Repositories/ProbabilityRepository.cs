using SecurityCentral.Data.DbContext;
using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public class ProbabilityRepository : IProbabilityRepository
    {
        private readonly SCdesktopDbContext _dbContext;
        public ProbabilityRepository(SCdesktopDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Probability? GetById(int id)
        {
            return _dbContext.Probabilities.Find(id);
        }
        public Probability? GetByThreatVulnAndGroup(int threatId, int vulnId, int groupId)
        {
            return _dbContext.Probabilities.FirstOrDefault(p => p.ThreatId == threatId && p.VulnerabilityId == vulnId && p.AssetGroupId == groupId);
        }

        public IQueryable<Probability> GetAll()
        {
            return _dbContext.Probabilities;
        }
        public void Add(Probability probability)
        {
            _dbContext.Probabilities.Add(probability);
            _dbContext.SaveChanges();
        }
        public void Delete(int id)
        {
            var item = _dbContext.Probabilities.Find(id);
            if (item != null)
            {
                _dbContext.Probabilities.Remove(item);
                _dbContext.SaveChanges();
            }

        }

        public void Update(Probability probability)
        {
            _dbContext.Probabilities.Update(probability);
            _dbContext.SaveChanges();
        }
    }
}
