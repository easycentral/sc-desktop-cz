using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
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

namespace SecurityCentral.Desktop.Forms.RiskAnalysis.Lists
{
    public partial class VulnTypeList : Form
    {
        private readonly IVulnerabilityTypeRepository _repository;
        private List<VulnerabilityType> items { get; set; } = new();
        private List<ColumnDefinition> columns { get; set; }
        private VulnTypeEdit? _editForm;
        public VulnTypeList(IVulnerabilityTypeRepository vulnerabilityTypeRepository)
        {
            InitializeComponent();
            _repository = vulnerabilityTypeRepository;
            columns = new();
            columns.Add(new("Name", 80, "Název"));
            //columns.Add(new("Description", 60, "Popis"));
            lblHeader.Text = StringFormatter.GetHeaderString(columns);
        }

        private void VulnTypeList_Load(object sender, EventArgs e)
        {
            GetData();
        }

        private void GetData()
        {
            items = _repository.GetAll().ToList();
            lstItems.Items.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                lstItems.Items.Add(StringFormatter.ToTableString(items[i], columns));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            Edit(items[lstItems.SelectedIndex]);
        }

        private void Edit(VulnerabilityType entity)
        {
            if (_editForm != null && !_editForm.IsDisposed)
            {
                _editForm.Activate();
                return;
            }
            _editForm = new VulnTypeEdit(_repository);
            _editForm.FormClosed += (s, args) =>
            {
                GetData();
                _editForm = null;
            };
            _editForm.DataChanged += (s, args) =>
            {
                GetData();
            };
            _editForm.MdiParent = this.MdiParent;
            _editForm.SetEntity(entity);
            _editForm.Show();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Edit(new VulnerabilityType());

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            var item = items[lstItems.SelectedIndex];
            var result = MessageBox.Show($"Opravdu smazat typ zranitelnosti '{item.Name}'?", "Smazat", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _repository.Delete(item.Id);
                    GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Chyba při mazání: {ex.Message}", "Chyba", MessageBoxButtons.OK);
                }
            }
        }
    }

}
