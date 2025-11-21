using SecurityCentral.Data.Repositories;
using SecurityCentral.Desktop.Utils;
using System;
using SecurityCentral.Data.Entities;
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
    public partial class ScenarioControls : Form
    {
        private readonly IScenarioControlRepository _repository;
        private readonly IControlRepository _controlRepository;
        public event EventHandler? DataChanged;
        private List<ColumnDefinition> ControlColumns { get; set; }
        private List<SecurityCentral.Data.Entities.Control> controlsAvailable = new();
        private List<ScenarioControl> scenarioControls = new();
        public int ScenarioId { get; set; } = 0;
        public string ScenarioName { get; set; } = "";
        public ScenarioControls(IScenarioControlRepository scenarioControlRepository,
                                IControlRepository controlRepository)
        {
            InitializeComponent();
            _repository = scenarioControlRepository;
            _controlRepository = controlRepository;
            ControlColumns = new();
            ControlColumns.Add(new("Code", 10, "Code"));
            ControlColumns.Add(new("Name", 45, "Název"));


        }

        private void ScenarioControls_Load(object sender, EventArgs e)
        {
            GetData();
            txtRiskScenarioName.Text = ScenarioName;
            txtRiskScenarioId.Text = ScenarioId.ToString();

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }

        private void GetData()
        {
            scenarioControls = _repository.GetAllbyRiskScenario(ScenarioId).ToList();
            var assignedControlIds = scenarioControls.Select(sc => sc.ControlId).ToList();
            controlsAvailable = _controlRepository.GetAll().Where(c => !assignedControlIds.Contains(c.Id))
                                                           .Where(c => (c.Code.Contains(txtFilter.Text) ||
                                                                     c.Name.Contains(txtFilter.Text)))
                                                           .ToList();
            lstControls.Items.Clear();
            foreach (var c in controlsAvailable)
            {
                lstControls.Items.Add(StringFormatter.ToTableString(c, ControlColumns));
            }
            lstSelectedControls.Items.Clear();
            foreach (var sc in scenarioControls)
            {
                lstSelectedControls.Items.Add(StringFormatter.ToTableString(sc.Control, ControlColumns));
            }
        }

        private void btnRemoveFilter_Click(object sender, EventArgs e)
        {
            txtFilter.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (lstControls.SelectedIndex < 0) return;
            var controlToAdd = controlsAvailable[lstControls.SelectedIndex];
            var scenarioControl = new ScenarioControl(0, ScenarioId, controlToAdd.Id, "");
            _repository.Add(scenarioControl);
            DataChanged?.Invoke(this, EventArgs.Empty);
            GetData();

        }

        private void lstSelectedControls_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSelectedControls.SelectedIndex < 0)
            {
                txtNote.Text = "";
                txtNote.Enabled = false;
                btnSaveNote.Enabled = false;
            }
            else
            {
                var sc = scenarioControls[lstSelectedControls.SelectedIndex];
                txtNote.Text = sc.Note;
                txtNote.Enabled = true;
                btnSaveNote.Enabled = true;
            }
        }

        private void btnSaveNote_Click(object sender, EventArgs e)
        {
            if (lstSelectedControls.SelectedIndex < 0) return;
            var sc = scenarioControls[lstSelectedControls.SelectedIndex];
            sc.Note = txtNote.Text;
            _repository.Update(sc);
            DataChanged?.Invoke(this, EventArgs.Empty);
            GetData();
            lstSelectedControls.SelectedIndex = -1;
            txtNote.Text = "";
            txtNote.Enabled = false;
            btnSaveNote.Enabled = false;

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstSelectedControls.SelectedIndex < 0) return;
            var sc = scenarioControls[lstSelectedControls.SelectedIndex];
            _repository.Delete(sc.Id);
            DataChanged?.Invoke(this, EventArgs.Empty);
            GetData();
            lstSelectedControls.SelectedIndex = -1;
            txtNote.Text = "";
            txtNote.Enabled = false;
            btnSaveNote.Enabled = false;

        }
    }
}
