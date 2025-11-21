using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public interface IControlGroupRepository
    {
        ControlGroup? GetById(int id);
        ControlGroup? GetByName(string name);
        IEnumerable<ControlGroup> GetAll();
        void Add(ControlGroup controlGroup);
        void Update(ControlGroup controlGroup);
        void Delete(int id);

    }
}
