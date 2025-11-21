using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Entities
{
    public class Control
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string Code { get; set; } = "";

        //cizi klic
        public int ControlGroupId { get; set; }
        
        //navigacni vlastnosti
        public ControlGroup? ControlGroup { get; set; }
        public List<ScenarioControl> ScenarioControls { get; set; } = new List<ScenarioControl>();

        public Control() { }
        public Control(int id, string name, string description, string code)
        {
            Id = id;
            Name = name;
            Description = description;
            Code = code;
        }
        
        public Control(int id, string name, string description, string code,int controlGroupId)
        {
            Id = id;
            Name = name;
            Description = description;
            Code = code;
            ControlGroupId = controlGroupId;
        }


    }
}
