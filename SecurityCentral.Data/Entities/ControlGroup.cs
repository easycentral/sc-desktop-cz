using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Entities
{
    public class ControlGroup
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";

        //navigacni vlastnosti
        public List<Control> Controls { get; set; } = new List<Control>();

        public ControlGroup() { }

        public ControlGroup(int id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
    }
}
