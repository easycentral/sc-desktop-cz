using SecurityCentral.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Data.Repositories
{
    public interface IAssetGroupRepository
    {
        AssetGroup? GetById(int id);
        AssetGroup? GetByName(string name);
        IEnumerable<AssetGroup> GetAll();
        void Add(AssetGroup assetGroup);
        void Update(AssetGroup assetGroup);
        void Delete(int id);
    }
}
