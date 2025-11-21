using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
using SecurityCentral.Desktop.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Components
{
    public class ImportControls
    {
        private readonly IControlRepository _repository;
        private readonly IControlGroupRepository _groupRepository;

        public ImportControls(IControlRepository controlRepository, IControlGroupRepository controlGroupRepository)
        {
            _repository = controlRepository;
            _groupRepository = controlGroupRepository;
        }

        public string ImportData(string data)
        {
            List<ImportControl> controls = ImportControl.ParseFromCSV(data);
            for (int i=0;i<controls.Count;i++)
            {
                var group = _groupRepository.GetByName(controls[i].Group);
                if (group == null)
                {
                    group = new ControlGroup(0, controls[i].Group, controls[i].Group); 
                    _groupRepository.Add(group);
                    group = _groupRepository.GetByName(controls[i].Group);
                    if (group == null) return $"Chyba při vytváření skupiny {controls[i].Group}";
                }
                var control = _repository.GetByNumberAndGroup(controls[i].Number,group.Id);
                if (control == null)
                {
                    control = new SecurityCentral.Data.Entities.Control(0, controls[i].Title, controls[i].Description, controls[i].Number, group.Id);
                    _repository.Add(control);
                }
                else
                {
                    control.Name = controls[i].Title;
                    control.Description = controls[i].Description;
                    control.ControlGroupId = group.Id;
                    _repository.Update(control);
                }

            }


            return "OK";
        }
    }
}
