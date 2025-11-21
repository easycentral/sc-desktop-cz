using Microsoft.EntityFrameworkCore;
using SecurityCentral.Data.DbContext;
using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public class ControlGroupRepository : IControlGroupRepository
    {
        private readonly SCdesktopDbContext _dbContext;

        public ControlGroupRepository(SCdesktopDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public ControlGroup? GetById(int id)
        {
            return _dbContext.ControlGroups.Find(id);
        }

        public ControlGroup? GetByName(string name)
        {
            return _dbContext.ControlGroups
                             .FirstOrDefault(g => g.Name == name);
        }

        public IEnumerable<ControlGroup> GetAll()
        {
            return _dbContext.ControlGroups;
        }

        public void Add(ControlGroup controlGroup)
        {
            _dbContext.ControlGroups.Add(controlGroup);
            _dbContext.SaveChanges();
        }

        public void Update(ControlGroup controlGroup)
        {
            _dbContext.ControlGroups.Update(controlGroup);
            //_dbContext.Entry(controlGroup).State = EntityState.Modified;
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var group = _dbContext.ControlGroups.Find(id);
            if (group != null)
            {
                _dbContext.ControlGroups.Remove(group);
                _dbContext.SaveChanges();
            }
        }
    }
}
