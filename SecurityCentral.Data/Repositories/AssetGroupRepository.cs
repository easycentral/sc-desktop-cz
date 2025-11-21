using SecurityCentral.Data.DbContext;
using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public class AssetGroupRepository : IAssetGroupRepository
    {
        private readonly SCdesktopDbContext _dbContext;
        public AssetGroupRepository(SCdesktopDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public AssetGroup? GetById(int id)
        {
            return _dbContext.AssetGroups.Find(id);
        }
        public AssetGroup? GetByName(string name)
        {
            return _dbContext.AssetGroups.FirstOrDefault(x => x.Name == name);
        }
        public IEnumerable<AssetGroup> GetAll()
        {
            return _dbContext.AssetGroups;
        }
        public void Add(AssetGroup assetGroup)
        {
            _dbContext.AssetGroups.Add(assetGroup);
            _dbContext.SaveChanges();
        }
        public void Update(AssetGroup assetGroup)
        {
            _dbContext.AssetGroups.Update(assetGroup);
            _dbContext.SaveChanges();
        }
        public void Delete(int id)
        {
            var item = _dbContext.AssetGroups.Find(id);
            if (item != null)
            {
                _dbContext.AssetGroups.Remove(item);
                _dbContext.SaveChanges();
            }
        }



    }
}
