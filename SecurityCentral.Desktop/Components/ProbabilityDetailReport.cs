using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Components
{
    public class ProbabilityDetailReport
    {
        public List<Probability> probabilities { get; set; } = new List<Probability>();
        public string ToMarkdown()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Detail pravděpodobností");
            sb.AppendLine();
            foreach (var prob in probabilities)
            {
                sb.AppendLine($"({prob.Id}) **{prob.Threat.Name} - {prob.Vulnerability.Name}**<br>*Hodnota:* {prob.Value} *Skupina aktiv:* {prob.AssetGroup.Name}");
                sb.AppendLine();
                sb.AppendLine($"{prob.Description}");
                sb.AppendLine();
                sb.AppendLine("---");
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
