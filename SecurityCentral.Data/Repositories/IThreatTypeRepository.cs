using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public interface IThreatTypeRepository
    {
        ThreatType? GetById(int id);
        IEnumerable<ThreatType> GetAll();
        void Add(ThreatType threatType);
        void Update(ThreatType threatType);
        void Delete(int id);
    }
}
