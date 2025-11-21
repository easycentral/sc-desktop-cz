using SecurityCentral.Desktop.Data;
using SecurityCentral.Desktop.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Components
{
    public class ReportProbabilities
    {
        public List<ProbabilityItem> Items { get; set; } = new List<ProbabilityItem>();
        public string AssetGroupName { get; set; } = "N/A";
        public List<string> Threats { get; set; } = new List<string>();
        public List<string> Vulnerabilities { get; set; } = new List<string>();
        
        public string ToMarkdown(string grp)
        {
            AssetGroupName = grp;
            if (Items.Count == 0) return "## Pravděpodobnosti\n\nŽádná data.";
            Threats.Clear();
            Vulnerabilities.Clear();
            foreach (var item in Items)
            {
                if (!Threats.Contains(item.Threat))
                {
                    Threats.Add(item.Threat);
                }
                if (!Vulnerabilities.Contains(item.Vulnerability))
                {
                    Vulnerabilities.Add(item.Vulnerability);
                }
            }



            var sb = new StringBuilder();
            sb.AppendLine("# Pravděpodobnosti");
            sb.AppendLine();

            sb.AppendLine("<table>");
            sb.AppendLine("  <tr style=\"height:350px;\">");
            sb.AppendLine($"    <th style=\"text-align:left\">{AssetGroupName}</th>");
            for (int i = 0; i < Vulnerabilities.Count; i++)
            {
                sb.AppendLine("<th style=\"writing-mode: vertical-rl; transform: rotate(180deg); text-align: left;\" > ");  
                
                sb.AppendLine($"    {Vulnerabilities[i]}");
                
                sb.AppendLine("    </th>"); 
            }   
            sb.AppendLine("  </tr>");

            for (int i = 0; i < Threats.Count; i++)
            {
                sb.AppendLine("  <tr>");
                sb.AppendLine($"    <td style=\"text-align:left\"><b>{Threats[i]}</b></td>");
                for (int j = 0; j < Vulnerabilities.Count; j++)
                {
                    var item = Items.FirstOrDefault(x => x.Threat == Threats[i] && x.Vulnerability == Vulnerabilities[j]);
                    if (item != null)
                    {
                        //sb.AppendLine($"    <td style=\"text-align:center\">{item.Value}</td>");
                        sb.AppendLine($"{RateColor.GetProbabilityRateTD(item.Value.ToString())}");
                    }
                    else
                    {
                        sb.AppendLine("    <td style=\"text-align:center\">-</td>");
                    }
                }
                sb.AppendLine("  </tr>");
            }
            sb.AppendLine("</table>");

            return sb.ToString();
        }

    }
}
