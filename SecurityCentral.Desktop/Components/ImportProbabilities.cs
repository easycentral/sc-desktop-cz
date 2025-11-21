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
    public class ImportProbabilities
    {
        private readonly IThreatRepository _repositoryThreat;
        private readonly IVulnerabilityRepository _repositoryVuln;
        private readonly IAssetGroupRepository _repositoryAssetGroup;
        private readonly IProbabilityRepository _repository;

        public ImportProbabilities(IProbabilityRepository repository,
                               IThreatRepository threatRepository,
                               IVulnerabilityRepository vulnerabilityRepository,
                               IAssetGroupRepository assetGroupRepository)
        {
            _repository = repository;
            _repositoryThreat = threatRepository;
            _repositoryVuln = vulnerabilityRepository;
            _repositoryAssetGroup = assetGroupRepository;
        }

        public string ImportData(string data)
        {
            List<ImportProbability> items = ImportProbability.ParseFromCSV(data);
            for (int i = 0; i < items.Count; i++)
            {
                var threat = _repositoryThreat.GetByName(items[i].Threat);
                if (threat == null) return $"Hrozba '{items[i].Threat}' na řádku {i + 2} neexistuje.";
                var vuln = _repositoryVuln.GetByName(items[i].Vulnerability);
                if (vuln == null) return $"Zranitelnost '{items[i].Vulnerability}' na řádku {i + 2} neexistuje.";
                var group = _repositoryAssetGroup.GetByName(items[i].Group);
                if (group == null) return $"Skupina aktiv '{items[i].Group}' na řádku {i + 2} neexistuje.";
                var probability = _repository.GetByThreatVulnAndGroup(threat.Id, vuln.Id, group.Id);
                if (probability == null)
                {
                    probability = new Probability(0, items[i].Value, items[i].Description, items[i].Note,threat.Id,0,vuln.Id,0,group.Id);
                    _repository.Add(probability);
                }
                else
                {
                    probability.Value = items[i].Value;
                    probability.Description = items[i].Description;
                    probability.Note = items[i].Note;
                    _repository.Update(probability);
                }
            }
            return "OK";
        }
    }
}
