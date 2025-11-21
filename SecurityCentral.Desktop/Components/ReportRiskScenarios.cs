using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Components
{
    public class ReportRiskScenarios
    {
        public List<RiskScenario> RiskScenarios { get; set; } = new();
        public string ToMarkdown()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Rizikové scénáře - přehled");
            sb.AppendLine();
            sb.AppendLine("||||||");
            sb.AppendLine("|-|-|-|-|-|");
            sb.AppendLine("|ID|Název|Pravděpodobnost|Dopad|Míra rizika|");
            for (int i = 0; i < RiskScenarios.Count; i++)
            {
                sb.AppendLine($"|{RiskScenarios[i].Id}|{RiskScenarios[i].Name}|{RiskScenarios[i].Probability?.Value}|{RiskScenarios[i].OverallImpactVal}|{RiskScenarios[i].RiskLevel}|");
            }
            sb.AppendLine();
            return sb.ToString();
        }
    }
}
