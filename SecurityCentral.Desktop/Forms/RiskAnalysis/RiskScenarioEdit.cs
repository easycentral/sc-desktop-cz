using Microsoft.EntityFrameworkCore;
using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
using SecurityCentral.Desktop.Components;
using SecurityCentral.Desktop.Data;
using SecurityCentral.Desktop.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecurityCentral.Desktop.Forms.RiskAnalysis
{
    public partial class RiskScenarioEdit : Form
    {
        private int Id { get; set; } = 0;
        private readonly IRiskScenarioRepository _repository;
        private readonly IProbabilityRepository _probabilityRepository;
        private readonly IScenarioControlRepository _scenarioControlRepository;
        private readonly IControlRepository _controlRepository;
        private RiskScenario Entity { get; set; } = new();
        private List<Probability> Probabilities { get; set; } = new List<Probability>();
        private List<ListItem> ProbItems { get; set; } = new List<ListItem>();
        private List<ColumnDefinition> Columns { get; set; }
        private List<ColumnDefinition> ControlColumns { get; set; }
        private List<ScenarioControl> scenarioControls = new List<ScenarioControl>();
        private ScenarioControls? _controlsForm;
        private Print? _printForm;

        //udalost pro zmenu dat
        public event EventHandler? DataChanged;
        public RiskScenarioEdit(IRiskScenarioRepository riskScenarioRepository,
                                IProbabilityRepository probabilityRepository,
                                IScenarioControlRepository scenarioControlRepository,
                                IControlRepository controlRepository)
        {
            InitializeComponent();
            _repository = riskScenarioRepository;
            _probabilityRepository = probabilityRepository;
            _scenarioControlRepository = scenarioControlRepository;
            _controlRepository = controlRepository;
            Columns = new();
            Columns.Add(new("Id", 4, "Id"));
            Columns.Add(new("Value", 5, "Hdnt"));
            Columns.Add(new("Threat", 40, "Hrozba"));
            Columns.Add(new("Vulnerability", 40, "Zranitelnost"));
            ControlColumns = new();
            ControlColumns.Add(new("Code", 10, "Code"));
            ControlColumns.Add(new("Name", 45, "Název"));
        }
        public void SetEntity(RiskScenario entity)
        {
            this.Entity = entity;
            if (Entity.ProbabilityId > 0)
            {
                lstProbabilities.SelectedIndex = Probabilities.FindIndex(p => p.Id == Entity.ProbabilityId);

            }
            numConf.Value = Entity.ConfImpactVal;
            numFin.Value = Entity.FinImpactVal;
            numAvail.Value = Entity.AvailImpactVal;
            numInteg.Value = Entity.IntegImpactVal;
            numReput.Value = Entity.ReputImpactVal;
            txtAvail.Text = Entity.AvailImpact;
            txtInteg.Text = Entity.IntegImpact;
            txtConf.Text = Entity.ConfImpact;
            txtFin.Text = Entity.FinImpact;
            txtReput.Text = Entity.ReputImpact;

            if (Entity.RiskLevelMethod == 1)
            {
                lstMethod.SelectedIndex = 0;
            }
            else
            {
                lstMethod.SelectedIndex = 1;
            }


            txtName.Text = Entity.Name;
            txtDescription.Text = Entity.Description;

            RefreshControls();
        }

        private void RiskScenarioEdit_Load(object sender, EventArgs e)
        {
            GetProbabilities();
            lstMethod.SelectedIndex = 0;


        }
        private void GetProbabilities()
        {
            Probabilities = _probabilityRepository.GetAll().Include(p => p.Threat).Include(p => p.Vulnerability).ToList();
            ProbItems.Clear();
            lstProbabilities.Items.Clear();
            foreach (var p in Probabilities)
            {
                ProbabilityItem pi = new ProbabilityItem(p.Id, p.Value, p.Threat.Name, p.Vulnerability.Name);
                ProbItems.Add(new ListItem(p.Id, StringFormatter.ToTableString(pi, Columns)));
            }
            for (int i = 0; i < ProbItems.Count; i++)
            {
                lstProbabilities.Items.Add(ProbItems[i].Text);
            }

        }

        private void CountImpact()
        {
            int max = 0;
            if (numAvail.Value > max) max = (int)numAvail.Value;
            if (numInteg.Value > max) max = (int)numInteg.Value;
            if (numConf.Value > max) max = (int)numConf.Value;
            if (numFin.Value > max) max = (int)numFin.Value;
            if (numReput.Value > max) max = (int)numReput.Value;
            txtOveralImpact.Text = max.ToString();
            int risklevel = 0;
            switch (lstMethod.SelectedIndex)
            {

                case 0:
                    try
                    {
                        risklevel = int.Parse(txtOveralImpact.Text) * int.Parse(txtValue.Text);
                    }
                    catch { }
                    break;
                case 1:
                    try
                    {
                        risklevel = int.Parse(txtOveralImpact.Text) * int.Parse(txtThreatValue.Text) * int.Parse(txtVulnValue.Text);
                    }
                    catch { }
                    break;
            }
            txtRiskLevel.Text = risklevel.ToString();

        }

        private void lstProbabilities_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtThreat.Text = Probabilities[lstProbabilities.SelectedIndex].Threat.Name;
            txtVulnerability.Text = Probabilities[lstProbabilities.SelectedIndex].Vulnerability.Name;
            txtValue.Text = Probabilities[lstProbabilities.SelectedIndex].Value.ToString();
            txtThreatValue.Text = Probabilities[lstProbabilities.SelectedIndex].ThreatValue.ToString();
            txtVulnValue.Text = Probabilities[lstProbabilities.SelectedIndex].VulnerabilityValue.ToString();
            txtProbDescription.Text = Probabilities[lstProbabilities.SelectedIndex].Description;
        }

        private void ImpactValueChanged(object sender, EventArgs e)
        {
            CountImpact();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lstProbabilities.SelectedIndex < 0)
            {
                MessageBox.Show("Musíte vybrat pravděpodobnost výskytu rizika.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Název scénáře nesmí být prázdný.");
                return;
            }
            Entity.Name = txtName.Text;
            Entity.Description = txtDescription.Text;
            Entity.ProbabilityId = Probabilities[lstProbabilities.SelectedIndex].Id;
            Entity.ConfImpactVal = (int)numConf.Value;
            Entity.ConfImpact = txtConf.Text;
            Entity.FinImpactVal = (int)numFin.Value;
            Entity.FinImpact = txtFin.Text;
            Entity.IntegImpactVal = (int)numInteg.Value;
            Entity.IntegImpact = txtInteg.Text;
            Entity.AvailImpactVal = (int)numAvail.Value;
            Entity.AvailImpact = txtAvail.Text;
            Entity.ReputImpactVal = (int)numReput.Value;
            Entity.ReputImpact = txtReput.Text;
            Entity.RiskLevelMethod = lstMethod.SelectedIndex == 0 ? 1 : 2;
            Entity.RiskLevel = int.Parse(txtRiskLevel.Text);
            Entity.OverallImpactVal = int.Parse(txtOveralImpact.Text);
            try
            {
                if (Entity.Id == 0)
                {
                    _repository.Add(Entity);
                }
                else
                {
                    _repository.Update(Entity);
                }
                DataChanged?.Invoke(this, EventArgs.Empty);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba při ukládání dat: " + ex.Message);
            }

        }

        public void RefreshControls()
        {
            scenarioControls = _scenarioControlRepository.GetAllbyRiskScenario(Entity.Id).Include(sc => sc.Control).ToList();
            lstControls.Items.Clear();
            foreach (var sc in scenarioControls)
            {
                lstControls.Items.Add(StringFormatter.ToTableString(sc.Control, ControlColumns));
            }

        }

        private void btnControls_Click(object sender, EventArgs e)
        {
            if (Entity.Id == 0)
            {
                MessageBox.Show("Nejdříve musíte scénář uložit.");
                return;
            }
            if (_controlsForm != null && !_controlsForm.IsDisposed)
            {
                _controlsForm.Activate();
                return;
            }
            _controlsForm = new ScenarioControls(_scenarioControlRepository, _controlRepository);
            _controlsForm.ScenarioId = Entity.Id;
            _controlsForm.ScenarioName = Entity.Name;
            _controlsForm.MdiParent = this.MdiParent;
            _controlsForm.DataChanged += (s, args) => { RefreshControls(); };
            _controlsForm.FormClosed += (s, args) => { _controlsForm = null; };
            _controlsForm.Show();

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            _printForm = (this.MdiParent as SCDesktop)?.OpenPrintForm();
            ReportRiskScenario report = new();
            report.Probability = Probabilities[lstProbabilities.SelectedIndex];
            report.RiskScenario = Entity;
            report.ScenarioControls = scenarioControls;

            _printForm?.SetContent(report.ToMarkdown());

        }
    }
}
