
using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public interface IScenarioControlRepository
    {
        ScenarioControl? GetById(int id);
        IQueryable<ScenarioControl> GetAll();
        IQueryable<ScenarioControl> GetAllbyRiskScenario(int riskScenarioId);
        IQueryable<ScenarioControl> GetAllbyControl(int controlId);
        void Add(ScenarioControl scenarioControl);
        void Update(ScenarioControl scenarioControl);
        void Delete(int id);

    }
}
