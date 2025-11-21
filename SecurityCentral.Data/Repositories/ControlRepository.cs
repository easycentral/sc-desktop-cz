using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SecurityCentral.Data.DbContext;
using SecurityCentral.Data.Entities;

namespace SecurityCentral.Data.Repositories
{
    public class ControlRepository : IControlRepository
    {
        private readonly SCdesktopDbContext _dbContext;
        public ControlRepository(SCdesktopDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public Control? GetById(int id)
        {
            return _dbContext.Controls.Find(id);
        }

        public Control? GetByNumberAndGroup(string code,int group)
        {
            return _dbContext.Controls
                             .FirstOrDefault(c => c.Code == code && c.ControlGroupId==group);
        }

        public IQueryable<Control> GetAll()
        {
            return _dbContext.Controls;
        }

        public void Add(Control control)
        {
            _dbContext.Controls.Add(control);
            _dbContext.SaveChanges();
        }

        public void Update(Control control)
        {
            _dbContext.Controls.Update(control);
            //_dbContext.Entry(controlGroup).State = EntityState.Modified;
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var item = _dbContext.Controls.Find(id);
            if (item != null)
            {
                _dbContext.Controls.Remove(item);
                _dbContext.SaveChanges();
            }
        }

    }
}
