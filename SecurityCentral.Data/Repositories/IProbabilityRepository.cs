using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public interface IProbabilityRepository
    {
        Probability? GetById(int id);
        Probability? GetByThreatVulnAndGroup(int threatId, int vulnId, int groupId);
        IQueryable<Probability> GetAll();
        void Add(Probability probability);
        void Update(Probability probability);
        void Delete(int id);

    }
}
