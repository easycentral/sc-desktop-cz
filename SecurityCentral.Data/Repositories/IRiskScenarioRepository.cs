using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public interface IRiskScenarioRepository
    {
        RiskScenario? GetById(int id);
        IQueryable<RiskScenario> GetAll();
        void Add(RiskScenario riskScenario);
        void Update(RiskScenario riskScenario);
        void Delete(int id);
    }
}
