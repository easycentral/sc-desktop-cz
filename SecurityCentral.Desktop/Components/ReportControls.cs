using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Components
{
    public class ReportControls
    {
        private readonly IScenarioControlRepository _scenarioControlRepository;
        public List<SecurityCentral.Data.Entities.Control> Controls { get; set; } = new();
        public ReportControls(IScenarioControlRepository scenarioControlRepository)
        {
            _scenarioControlRepository = scenarioControlRepository;
        }

        public string ToMarkdown()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Navržená opatření - četnost");
            sb.AppendLine();
            sb.AppendLine("||||");
            sb.AppendLine("|-|-|-|");
            for (int i = 0; i < Controls.Count; i++)
            {
                sb.AppendLine($"|{Controls[i].Code}|{Controls[i].Name}|{_scenarioControlRepository.GetAllbyControl(Controls[i].Id).Count()}|");
            }
            sb.AppendLine();
            return sb.ToString();
        }
    }
}
