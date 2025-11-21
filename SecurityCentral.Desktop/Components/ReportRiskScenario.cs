using SecurityCentral.Data.Entities;
using SecurityCentral.Desktop.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Components
{
    public class ReportRiskScenario
    {
        public RiskScenario RiskScenario { get; set; } = new();
        public Probability Probability { get; set; } = new();
        public List<ScenarioControl> ScenarioControls { get; set; } = new List<ScenarioControl>();

        public string ToMarkdown()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Rizikový scénář");
            sb.AppendLine();

            sb.AppendLine($"**Název:** {RiskScenario.Name}");
            sb.AppendLine();
            sb.AppendLine($"**Popis:** {RiskScenario.Description}");
            sb.AppendLine();

            sb.AppendLine("<table>");
            sb.AppendLine($"<tr><td>Hrozba</td><td>{Probability.Threat.Name}</td></tr>");
            
            sb.AppendLine($"<tr><td>Zranitelnost</td><td>{Probability.Vulnerability.Name}</td></tr>");
            sb.AppendLine($"<tr><td>Pravděpodobnost</td>{RateColor.GetProbabilityTextRateTD(Probability.Value.ToString())}</tr>");
            sb.AppendLine($"<tr><td>Celkový dopad</td>{RateColor.GetImpactTextRateTD(RiskScenario.OverallImpactVal.ToString())}</tr>");
            sb.AppendLine($"<tr><td>Míra rizika</td>{RateColor.GetRiskLevelTextRateTD(RiskScenario.RiskLevel)}</tr>");
            sb.AppendLine();
            sb.AppendLine($"**Hodnocení pravděpodobnosti:** {Probability.Description}");

            sb.AppendLine();
            sb.AppendLine("## Hodnocení dopadu");
            sb.AppendLine();
            sb.AppendLine("||||");
            sb.AppendLine("|-|-|-|");
            sb.AppendLine($"|Důvěrnost| {RiskScenario.ConfImpactVal} | {RiskScenario.ConfImpact.ReplaceLineEndings(" ")} |");
            sb.AppendLine($"|Integrita| {RiskScenario.IntegImpactVal} | {RiskScenario.IntegImpact.ReplaceLineEndings(" ")} |");
            sb.AppendLine($"|Dostupnost| {RiskScenario.AvailImpactVal} | {RiskScenario.AvailImpact.ReplaceLineEndings(" ")} |");
            sb.AppendLine($"|Finance| {RiskScenario.FinImpactVal} | {RiskScenario.FinImpact.ReplaceLineEndings(" ")} |");
            sb.AppendLine($"|Reputace| {RiskScenario.ReputImpactVal} | {RiskScenario.ReputImpact.ReplaceLineEndings(" ")} |");
            sb.AppendLine();

            sb.AppendLine("<div class=\"page\"></div>");
            
            sb.AppendLine();
            sb.AppendLine("## Navržená opatření");
            sb.AppendLine();
            for (int i=0; i < ScenarioControls.Count; i++)
            {
                sb.Append($"- **{ScenarioControls[i].Control.Code} {ScenarioControls[i].Control.Name}**");
                if (!string.IsNullOrEmpty(ScenarioControls[i].Note))
                {
                    sb.Append($"<br>{ScenarioControls[i].Note}");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
                
    }
}
