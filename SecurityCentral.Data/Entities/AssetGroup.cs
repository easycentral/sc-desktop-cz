using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Entities
{
    public class AssetGroup
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        //navigacni vlastnosti
        public List<AssetGroup> AssetGroups { get; set; } = new List<AssetGroup>();

        
        public AssetGroup() { }
        public AssetGroup(int id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
    }
}
