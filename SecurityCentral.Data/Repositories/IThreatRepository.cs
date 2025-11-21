using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public interface IThreatRepository
    {
        Threat? GetById(int id);
        Threat? GetByName(string name);
        IEnumerable<Threat> GetAll();
        void Add(Threat threat);
        void Update(Threat threat);
        void Delete(int id);
    }
}
