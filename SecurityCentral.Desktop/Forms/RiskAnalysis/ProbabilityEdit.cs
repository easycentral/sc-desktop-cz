using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecurityCentral.Desktop.Forms.RiskAnalysis
{
    public partial class ProbabilityEdit : Form
    {
        private readonly IThreatRepository _repositoryThreat;
        private readonly IVulnerabilityRepository _repositoryVuln;
        private readonly IAssetGroupRepository _repositoryAssetGroup;
        private readonly IProbabilityRepository _repository;
        List<Threat> threats = new();
        List<Vulnerability> vulns = new();
        List<AssetGroup> assetGroups = new();

        private Probability _entity { get; set; } = new();

        public ProbabilityEdit(IProbabilityRepository repository,
                                IThreatRepository threatRepository,
                                IVulnerabilityRepository vulnerabilityRepository, 
                                IAssetGroupRepository assetGroupRepository)
        {
            InitializeComponent();
            _repository = repository;
            _repositoryThreat = threatRepository;
            _repositoryVuln = vulnerabilityRepository;
            _repositoryAssetGroup = assetGroupRepository;
        }

        public void SetEntity(Probability entity)
        {
            this._entity = entity;
            numValue.Text = entity.Value.ToString();
            txtDescription.Text = entity.Description;
            numThreat.Value = entity.ThreatValue;
            numVulnerability.Value = entity.VulnerabilityValue;
            getThreats();
            getVulns();
            getAssetGroups();
            if (entity.Threat != null)
            {
                lstThreats.SelectedItem = entity.Threat.Name;
            }
            else
            {
                lstThreats.SelectedIndex = 0;
            }
            if (entity.Vulnerability != null)
            {
                lstVulns.SelectedItem = entity.Vulnerability.Name;
            }
            else
            {
                lstVulns.SelectedIndex = 0;
            }
            if (entity.AssetGroup != null)
            {
                lstAssetGroups.SelectedItem = entity.AssetGroup.Name;
            }
            else
            {
                lstAssetGroups.SelectedIndex = 0;
            }
        }

        private void getThreats()
        {
            threats = _repositoryThreat.GetAll().ToList();
            lstThreats.Items.Clear();
            int selectedIndex = 0;
            for (int i = 0; i < threats.Count; i++)
            {
                lstThreats.Items.Add(threats[i].Name);
                if (_entity.ThreatId == threats[i].Id) selectedIndex = i;
            }
            lstThreats.SelectedIndex = selectedIndex;
        }

        private void getVulns()
        {
            vulns = _repositoryVuln.GetAll().ToList();
            lstVulns.Items.Clear();
            int selectedIndex = 0;
            for (int i = 0; i < vulns.Count; i++)
            {
                lstVulns.Items.Add(vulns[i].Name);
                if (_entity.VulnerabilityId == vulns[i].Id) selectedIndex = i;
            }
            lstVulns.SelectedIndex = selectedIndex;
        }

        private void getAssetGroups()
        {
            assetGroups = _repositoryAssetGroup.GetAll().ToList();
            lstAssetGroups.Items.Clear();
            int selectedIndex = 0;
            for (int i = 0; i < assetGroups.Count; i++)
            {
                lstAssetGroups.Items.Add(assetGroups[i].Name);
                if (_entity.AssetGroupId == assetGroups[i].Id) selectedIndex = i;
            }
            lstAssetGroups.SelectedIndex = selectedIndex;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lstThreats.SelectedIndex < 0)
            {
                MessageBox.Show("Musíte vybrat Hrozbu", "Chyba", MessageBoxButtons.OK);
                return;
            }
            if (lstVulns.SelectedIndex < 0)
            {
                MessageBox.Show("Musíte vybrat Zranitelnost", "Chyba", MessageBoxButtons.OK);
                return;
            }
            if (lstAssetGroups.SelectedIndex < 0)
            {
                MessageBox.Show("Musíte vybrat Skupinu aktiv", "Chyba", MessageBoxButtons.OK);
                return;
            }
            if (numValue.Value <= 0)
            {
                MessageBox.Show("Hodnota pravděpodobnosti musí být větší než 0", "Chyba", MessageBoxButtons.OK);
                return;
            }
            _entity.Value = (int)numValue.Value;
            _entity.Description = txtDescription.Text;
            _entity.ThreatId = threats[lstThreats.SelectedIndex].Id;
            _entity.VulnerabilityId = vulns[lstVulns.SelectedIndex].Id;
            _entity.AssetGroupId = assetGroups[lstAssetGroups.SelectedIndex].Id;
            _entity.ThreatValue = (int)numThreat.Value;
            _entity.VulnerabilityValue = (int)numVulnerability.Value;
            if (_entity.Id == 0)
            {
                _repository.Add(_entity);
            }
            else
            {
                _repository.Update(_entity);
            }
            this.Close();
        }

    }
}
