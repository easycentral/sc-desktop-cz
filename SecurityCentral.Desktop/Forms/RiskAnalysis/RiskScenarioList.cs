using Microsoft.EntityFrameworkCore;
using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
using SecurityCentral.Desktop.Components;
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
    public partial class RiskScenarioList : Form
    {
        private readonly IRiskScenarioRepository _repository;
        private readonly IProbabilityRepository _probabilityRepository;
        private readonly IScenarioControlRepository _scenarioControlRepository;
        private readonly IControlRepository _controlRepository;
        private List<RiskScenario> items { get; set; } = new List<RiskScenario>();
        private List<ColumnDefinition> columns { get; set; }
        private RiskScenarioEdit? _editForm;
        public RiskScenarioList(IRiskScenarioRepository riskScenarioRepository,
                                IProbabilityRepository probabilityRepository,
                                IScenarioControlRepository scenarioControlRepository,
                                IControlRepository controlRepository)
        {
            InitializeComponent();
            _repository = riskScenarioRepository;
            _probabilityRepository = probabilityRepository;
            _scenarioControlRepository = scenarioControlRepository;
            _controlRepository = controlRepository;
            columns = new();
            columns.Add(new("Id", 10, "ID"));
            columns.Add(new("RiskLevel", 10, "Míra"));
            columns.Add(new("Name", 80, "Název"));

            lblHeader.Text = StringFormatter.GetHeaderString(columns);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Edit(new RiskScenario());


        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            Edit(items[lstItems.SelectedIndex]);
        }
        private void Edit(RiskScenario entity)
        {
            if (_editForm != null && !_editForm.IsDisposed)
            {
                _editForm.Activate();
                return;
            }
            _editForm = new RiskScenarioEdit(_repository, _probabilityRepository, _scenarioControlRepository, _controlRepository);
            _editForm.FormClosed += (s, args) =>
            {
                GetData();
            };

            _editForm.MdiParent = this.MdiParent;
            _editForm.Show();
            _editForm.SetEntity(entity);
        }

        private void GetData()
        {
            items = _repository.GetAll().Include(s=>s.Probability).ToList();
            lstItems.Items.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                lstItems.Items.Add(StringFormatter.ToTableString(items[i], columns));
            }

        }

        private void RiskScenarioList_Load(object sender, EventArgs e)
        {
            GetData();
        }

        private void btnTableReport_Click(object sender, EventArgs e)
        {
            Print printForm = new Print();
            printForm.MdiParent = this.MdiParent;
            ReportRiskScenarios report = new();
            report.RiskScenarios = items;
            printForm.SetContent(report.ToMarkdown());
            printForm.Show();
            

        }
    }
}
