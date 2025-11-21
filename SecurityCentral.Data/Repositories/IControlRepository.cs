using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SecurityCentral.Data.Entities;

namespace SecurityCentral.Data.Repositories
{
    public interface IControlRepository
    {
        Control? GetById(int id);
        Control? GetByNumberAndGroup(string code, int group);
        IQueryable<Control> GetAll();
        void Add(Control control);
        void Update(Control control);
        void Delete(int id);
    }
}
