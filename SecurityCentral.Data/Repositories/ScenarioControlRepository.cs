using SecurityCentral.Data.DbContext;
using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public class ScenarioControlRepository : IScenarioControlRepository
    {
        private readonly SCdesktopDbContext _dbContext;

        public ScenarioControlRepository(SCdesktopDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IQueryable<ScenarioControl> GetAll()
        {
            return _dbContext.ScenarioControls;
        }

        public IQueryable<ScenarioControl> GetAllbyRiskScenario(int riskScenarioId)
        {
            return _dbContext.ScenarioControls
                             .Where(c => c.RiskScenarioId == riskScenarioId);
        }

        public IQueryable<ScenarioControl> GetAllbyControl(int controlId)
        {
            return _dbContext.ScenarioControls
                             .Where(c => c.ControlId == controlId);
        }

        public ScenarioControl? GetById(int id)
        {
            return _dbContext.ScenarioControls.Find(id);
        }

        public void Add(ScenarioControl scenarioControl)
        {
            _dbContext.ScenarioControls.Add(scenarioControl);
            _dbContext.SaveChanges();
        }

        public void Update(ScenarioControl scenarioControl)
        {
            _dbContext.ScenarioControls.Update(scenarioControl);
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var scenarioControl = _dbContext.ScenarioControls.Find(id);
            if (scenarioControl != null)
            {
                _dbContext.ScenarioControls.Remove(scenarioControl);
                _dbContext.SaveChanges();
            }
        }





        }
}
