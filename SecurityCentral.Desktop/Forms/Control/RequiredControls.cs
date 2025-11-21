using Microsoft.EntityFrameworkCore;
using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
using SecurityCentral.Desktop.Components;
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

namespace SecurityCentral.Desktop.Forms.Control
{
    public partial class RequiredControls : Form
    {
        private readonly IControlRepository _repository;
        private readonly IControlGroupRepository _controlGroupRepository;
        private readonly IRiskScenarioRepository _riskScenarioRepository;
        private readonly IScenarioControlRepository _scenarioControlRepository;

        private List<SecurityCentral.Data.Entities.Control> controls = new();
        private List<ColumnDefinition> ControlColumns { get; set; }
        private List<ColumnDefinition> ScenarioColumns { get; set; }
        private List<ScenarioControl> scenarios = new();

        private Print? _printForm;

        public RequiredControls(IControlRepository controlRepository,
                                IControlGroupRepository controlGroupRepository,
                                IRiskScenarioRepository riskScenarioRepository,
                                IScenarioControlRepository scenarioControlRepository)
        {
            InitializeComponent();
            _repository = controlRepository;
            _controlGroupRepository = controlGroupRepository;
            _riskScenarioRepository = riskScenarioRepository;
            _scenarioControlRepository = scenarioControlRepository;
            ControlColumns = new();
            ControlColumns.Add(new("Code", 10, "Code"));
            ControlColumns.Add(new("Name", 45, "Název"));
            ScenarioColumns = new();
            ScenarioColumns.Add(new("Id", 5, "ID"));
            ScenarioColumns.Add(new("Name", 80, "Název"));


        }

        private void GetData()
        {
            var reqcontrols = _scenarioControlRepository.GetAll().Select(sc => sc.ControlId).Distinct().ToList();
            controls = _repository.GetAll().Where(c => reqcontrols.Contains(c.Id)).Where(c => (c.Code.Contains(txtFilter.Text) ||
                                                                      c.Name.Contains(txtFilter.Text))).Include(c => c.ControlGroup)
                                                            .ToList();
            lstControls.Items.Clear();
            foreach (var item in controls)
            {
                lstControls.Items.Add(StringFormatter.ToTableString(item, ControlColumns));
            }
        }

        private void RequiredControls_Load(object sender, EventArgs e)
        {
            GetData();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            GetData();

        }

        private void btnRemoveFilter_Click(object sender, EventArgs e)
        {
            txtFilter.Text = "";
            GetData();
        }

        private void lstControls_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstControls.SelectedIndex < 0) return;
            txtControl.Text = controls[lstControls.SelectedIndex].Name;
            txtControlDescription.Text = controls[lstControls.SelectedIndex].Description;
            txtControlGroup.Text = controls[lstControls.SelectedIndex].ControlGroup != null ? controls[lstControls.SelectedIndex].ControlGroup.Name : "";
            var control = controls[lstControls.SelectedIndex];
            scenarios = _scenarioControlRepository.GetAllbyControl(control.Id).Include(sc => sc.RiskScenario).ToList();
            lstScenarios.Items.Clear();
            for (int i = 0; i < scenarios.Count; i++)
            {
                lstScenarios.Items.Add(StringFormatter.ToTableString(scenarios[i].RiskScenario, ScenarioColumns));
            }


        }

        private void lstScenarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstScenarios.SelectedIndex < 0) return;
            var scenariocontrol = scenarios[lstScenarios.SelectedIndex];
            txtScenarioComment.Text = scenariocontrol != null ? scenariocontrol.Note : "";

        }

        private void btnReportAll_Click(object sender, EventArgs e)
        {
            if (_printForm != null && !_printForm.IsDisposed)
            {
                _printForm.Activate();
            }
            else
            {
                _printForm = new Print();
            }

            var report = new ReportControls(_scenarioControlRepository);
            report.Controls = controls;

            _printForm.SetContent(report.ToMarkdown());
            _printForm.Show();
        }
    }
}
