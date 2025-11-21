using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Data
{
    public class ProbabilityItem
    {
        public int Id { get; set; }
        public int Value { get; set; }
        public string Threat { get; set; } = string.Empty;
        public string Vulnerability { get; set; } = string.Empty;
        public ProbabilityItem(int id, int value, string threat, string vulnerability)
        {
            Id = id;
            Value = value;
            Threat = threat;
            Vulnerability = vulnerability;
        }
    }
}
