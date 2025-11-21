using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Entities
{
    public class Threat
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string Code { get; set; } = "";

        //cizi klic
        public int ThreatTypeId { get; set; }

        //navigacni vlastnosti
        public ThreatType? ThreatType { get; set; }
        public List<Probability> Probabilities { get; set; }=new List<Probability>();

    }
}
