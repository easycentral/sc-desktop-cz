using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Entities
{
    public class RiskScenario
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int ProbabilityId { get; set; }
        public int RiskLevel { get; set; }
        
        // 1=pravdepodobnost x dopad
        // 2=hrozba x zranitelnost x dopad
        public int RiskLevelMethod { get; set; }

        public int ConfImpactVal { get; set; }
        public int IntegImpactVal { get; set; }
        public int AvailImpactVal { get; set; }
        public int FinImpactVal { get; set; }
        public int ReputImpactVal { get; set; }
        public int OverallImpactVal { get; set; }
        public string ConfImpact { get; set; } = "";
        public string IntegImpact { get; set; } = "";
        public string AvailImpact { get; set; } = "";
        public string FinImpact { get; set; } = "";
        public string ReputImpact { get; set; } = "";

        public Probability? Probability { get; set; }
        public List<ScenarioControl> ScenarioControls { get; set; } = new List<ScenarioControl>();

    }
}
