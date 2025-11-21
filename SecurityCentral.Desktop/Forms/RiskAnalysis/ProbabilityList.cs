using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
using SecurityCentral.Desktop.Components;
using SecurityCentral.Desktop.Data;
using SecurityCentral.Desktop.Forms.File;
using SecurityCentral.Desktop.Forms.RiskAnalysis.Lists;
using SecurityCentral.Desktop.Utils;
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
    public partial class ProbabilityList : Form
    {
        private readonly IThreatRepository _repositoryThreat;
        private readonly IVulnerabilityRepository _repositoryVuln;
        private readonly IAssetGroupRepository _repositoryAssetGroup;
        private readonly IProbabilityRepository _repository;
        private List<Probability> Items { get; set; } = new();
        List<Threat> threats = new();
        List<Vulnerability> vulns = new();
        List<AssetGroup> assetGroups = new();
        private List<ColumnDefinition> columns { get; set; }
        private ProbabilityEdit? _editForm;
        private Print? _printForm;

        public ProbabilityList(IProbabilityRepository repository,
                               IThreatRepository threatRepository,
                               IVulnerabilityRepository vulnerabilityRepository,
                               IAssetGroupRepository assetGroupRepository)
        {
            InitializeComponent();
            _repository = repository;
            _repositoryThreat = threatRepository;
            _repositoryVuln = vulnerabilityRepository;
            _repositoryAssetGroup = assetGroupRepository;
            columns = new();
            columns.Add(new("Id", 4, "Id"));
            columns.Add(new("Value", 5, "Hdnt"));
            columns.Add(new("Threat", 40, "Hrozba"));
            columns.Add(new("Vulnerability", 40, "Zranitelnost"));
            lblHeader.Text = StringFormatter.GetHeaderString(columns);
        }
        private void ProbabilityList_Load(object sender, EventArgs e)
        {
            getThreats();
            getVulns();
            getAssetGroups();
            GetData();
        }
        private void getThreats()
        {
            threats = _repositoryThreat.GetAll().ToList();
            lstThreats.Items.Clear();
            lstThreats.Items.Add("--- Všechny hrozby ---");
            for (int i = 0; i < threats.Count; i++)
            {
                lstThreats.Items.Add(threats[i].Name);
            }
            lstThreats.SelectedIndex = 0;
            lstThreats.Refresh();
        }
        private void getVulns()
        {
            vulns = _repositoryVuln.GetAll().ToList();
            lstVulns.Items.Clear();
            lstVulns.Items.Add("--- Všechny zranitelnosti ---");
            for (int i = 0; i < vulns.Count; i++)
            {
                lstVulns.Items.Add(vulns[i].Name);
            }
            lstVulns.SelectedIndex = 0;
            lstVulns.Refresh();
        }
        private void getAssetGroups()
        {
            assetGroups = _repositoryAssetGroup.GetAll().ToList();
            lstAssetGroups.Items.Clear();
            lstAssetGroups.Items.Add("--- Všechny skupiny aktiv ---");
            for (int i = 0; i < assetGroups.Count; i++)
            {
                lstAssetGroups.Items.Add(assetGroups[i].Name);
            }
            lstAssetGroups.SelectedIndex = 0;
            lstAssetGroups.Refresh();
        }
        private void lstThreats_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetData();
        }
        private void lstVulns_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetData();
        }
        private void lstAssetGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetData();
        }
        private void GetData()
        {
            Items = _repository.GetAll().ToList();
            if (lstThreats.SelectedIndex > 0)
            {
                int threatId = threats[lstThreats.SelectedIndex - 1].Id;
                Items = Items.Where(i => i.ThreatId == threatId).ToList();
            }
            if (lstVulns.SelectedIndex > 0)
            {
                int vulnId = vulns[lstVulns.SelectedIndex - 1].Id;
                Items = Items.Where(i => i.VulnerabilityId == vulnId).ToList();
            }
            if (lstAssetGroups.SelectedIndex > 0)
            {
                int assetGroupId = assetGroups[lstAssetGroups.SelectedIndex - 1].Id;
                Items = Items.Where(i => i.AssetGroupId == assetGroupId).ToList();
            }
            lstItems.Items.Clear();
            for (int i = 0; i < Items.Count; i++)
            {
                ProbabilityItem probabilityItem = new ProbabilityItem(
                    Items[i].Id,
                    Items[i].Value,
                    threats.FirstOrDefault(t => t.Id == Items[i].ThreatId)?.Name ?? "Neznámá hrozba",
                    vulns.FirstOrDefault(v => v.Id == Items[i].VulnerabilityId)?.Name ?? "Neznámá zranitelnost"
                    );
                lstItems.Items.Add(StringFormatter.ToTableString(probabilityItem, columns));
            }
            lstItems.Refresh();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            Edit(Items[lstItems.SelectedIndex]);
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            Edit(new Probability());
        }
        private void Edit(Probability entity)
        {
            if (_editForm != null && !_editForm.IsDisposed)
            {
                _editForm.Activate();
            }
            else
            {
                _editForm = new ProbabilityEdit(_repository, _repositoryThreat, _repositoryVuln, _repositoryAssetGroup);
            }

            _editForm.FormClosed += (s, args) =>
            {

                GetData();

            };
            _editForm.MdiParent = this.MdiParent;
            _editForm.SetEntity(entity);

            _editForm.Show();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            var entity = Items[lstItems.SelectedIndex];
            var confirmResult = MessageBox.Show("Opravdu chcete smazat tuto pravděpodobnost?",
                                     "Potvrzení smazání",
                                     MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    _repository.Delete(entity.Id);
                    GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Chyba při mazání pravděpodobnosti: " + ex.Message, "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (lstAssetGroups.SelectedIndex <= 0)
            {
                MessageBox.Show("Pro generování reportu je nutné vybrat konkrétní skupinu aktiv.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _printForm = (this.MdiParent as SCDesktop)?.OpenPrintForm();
            ReportProbabilities report = new ReportProbabilities();
            for (int i = 0; i < Items.Count; i++)
            {
                ProbabilityItem probabilityItem = new ProbabilityItem(
                    Items[i].Id,
                    Items[i].Value,
                    threats.FirstOrDefault(t => t.Id == Items[i].ThreatId)?.Name ?? "Neznámá hrozba",
                    vulns.FirstOrDefault(v => v.Id == Items[i].VulnerabilityId)?.Name ?? "Neznámá zranitelnost"
                    );
                report.Items.Add(probabilityItem);
            }
            _printForm?.SetContent(report.ToMarkdown(assetGroups[lstAssetGroups.SelectedIndex - 1].Name));

        }

        private void btnDetailReport_Click(object sender, EventArgs e)
        {
            _printForm = (this.MdiParent as SCDesktop)?.OpenPrintForm();
            ProbabilityDetailReport report = new ProbabilityDetailReport();
            report.probabilities = Items;
            _printForm?.SetContent(report.ToMarkdown());
        }
    }
}
