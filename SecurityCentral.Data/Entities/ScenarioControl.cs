using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Entities
{
    public class ScenarioControl
    {
        public int Id { get; set; }
        public int RiskScenarioId { get; set; }
        public int ControlId { get; set; }
        public string Note { get; set; } = "";
        public RiskScenario? RiskScenario { get; set; }
        public Control? Control { get; set; }
        public ScenarioControl() { }
        public ScenarioControl(int id, int riskScenarioId, int controlId, string note)
        {
            Id = id;
            RiskScenarioId = riskScenarioId;
            ControlId = controlId;
            Note = note;
        }


    }
}
