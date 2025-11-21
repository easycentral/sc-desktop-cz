using SecurityCentral.Data.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public class RiskScenarioRepository : IRiskScenarioRepository
    {
        private readonly SCdesktopDbContext _dbContext;
        
        public RiskScenarioRepository(SCdesktopDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IQueryable<Entities.RiskScenario> GetAll()
        {
            return _dbContext.RiskScenarios;
        }

        public Entities.RiskScenario? GetById(int id)
        {
            return _dbContext.RiskScenarios.Find(id);
        }

        public void Add(Entities.RiskScenario riskScenario)
        {
            _dbContext.RiskScenarios.Add(riskScenario);
            _dbContext.SaveChanges();
        }

        public void Update(Entities.RiskScenario riskScenario)
        {
            _dbContext.RiskScenarios.Update(riskScenario);
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var scenario = _dbContext.RiskScenarios.Find(id);
            if (scenario != null)
            {
                _dbContext.RiskScenarios.Remove(scenario);
                _dbContext.SaveChanges();
            }
        }

    }
}
