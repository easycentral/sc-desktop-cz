using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
using SecurityCentral.Desktop.Forms.Control;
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
    public partial class ThreatTypeList : Form
    {
        private readonly IThreatTypeRepository _repository;
        private List<ThreatType> items { get; set; } = new List<ThreatType>();
        private List<ColumnDefinition> columns { get; set; }
        private ThreatTypeEdit? _editForm;

        public ThreatTypeList(IThreatTypeRepository threatTypeRepository)
        {
            InitializeComponent();
            _repository = threatTypeRepository;
            columns = new();
            columns.Add(new("Name", 80, "Název"));
            //columns.Add(new("Description", 60, "Popis"));
            lblHeader.Text = StringFormatter.GetHeaderString(columns);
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

        private void Edit(ThreatType entity)
        {
            if (_editForm != null && !_editForm.IsDisposed)
            {
                _editForm.Activate();
                return;
            }

            _editForm = new ThreatTypeEdit(_repository);

            _editForm.FormClosed += (s, args) =>
            {

                GetData();

            };
            _editForm.MdiParent = this.MdiParent;
            _editForm.SetEntity(entity);

            _editForm.Show();
        }

        private void ThreatTypeList_Load(object sender, EventArgs e)
        {
            GetData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            if (MessageBox.Show("Opravdu smazat?", "Smazat", MessageBoxButtons.YesNo) == DialogResult.No) return;
            _repository.Delete(items[lstItems.SelectedIndex].Id);
            GetData();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Edit(new ThreatType());
        }
    }
}
