using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Entities
{
    public class Probability
    {
        public int Id { get; set; }
        public int Value { get; set; }
        public string Description { get; set; } = "";
        public string Note { get; set; } = "";

        public int ThreatId { get; set; }
        public int ThreatValue { get; set; }
        public int VulnerabilityId { get; set; }
        public int VulnerabilityValue { get; set; }
        public int AssetGroupId { get; set; }

        public Threat? Threat { get; set; }
        public Vulnerability? Vulnerability { get; set; }
        public AssetGroup? AssetGroup { get; set; }

        public List<RiskScenario> riskScenarios { get; set; } = new List<RiskScenario>();

        public Probability() { }
        public Probability(int id, int value, string description, string note, int threatId, int threatValue, int vulnerabilityId, int vulnerabilityValue,int assetGroup)
        {
            Id = id;
            Value = value;
            Description = description;
            Note = note;
            ThreatId = threatId;
            ThreatValue = threatValue;
            VulnerabilityId = vulnerabilityId;
            VulnerabilityValue = vulnerabilityValue;
            AssetGroupId = assetGroup;
        }
    }
}
