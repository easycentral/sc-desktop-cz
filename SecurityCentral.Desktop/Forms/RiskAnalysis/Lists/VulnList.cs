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
    public partial class VulnList : Form
    {
        private readonly IVulnerabilityRepository _repository;
        private readonly IVulnerabilityTypeRepository _typeRepository;
        private List<Vulnerability> Items { get; set; } = new();
        private List<VulnerabilityType> types { get; set; } = new();

        private List<ColumnDefinition> columns { get; set; }
        private VulnEdit? _editForm;
        public VulnList(IVulnerabilityRepository vulnerabilityRepository, IVulnerabilityTypeRepository vulnerabilityTypeRepository)
        {
            InitializeComponent();
            _repository = vulnerabilityRepository;
            _typeRepository = vulnerabilityTypeRepository;
            columns = new();
            columns.Add(new("Code", 10, "Kód"));
            columns.Add(new("Name", 60, "Název"));
            //columns.Add(new("Description", 60, "Popis"));
            lblHeader.Text = StringFormatter.GetHeaderString(columns);

        }

        private void lstTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetData();

        }
        private void VulnList_Load(object sender, EventArgs e)
        {
            GetTypes();
        }

        private void GetData()
        {
            Items = _repository.GetAll().ToList();
            if (lstTypes.SelectedIndex > 0)
            {
                int typeId = types[lstTypes.SelectedIndex - 1].Id;
                Items = Items.Where(x => x.VulnerabilityTypeId == typeId).ToList();
            }
            lstItems.Items.Clear();
            for (int i = 0; i < Items.Count; i++)
            {
                lstItems.Items.Add(StringFormatter.ToTableString(Items[i], columns));
            }
            lstItems.SelectedIndex = -1;
            lstItems.Refresh();

        }

        private void GetTypes()
        {
            types = _typeRepository.GetAll().ToList();
            lstTypes.Items.Clear();
            lstTypes.Items.Add("--- Všechny typy ---");
            for (int i = 0; i < types.Count; i++)
            {
                lstTypes.Items.Add(types[i].Name);
            }
            lstTypes.SelectedIndex = 0;
            lstTypes.Refresh();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            Edit(Items[lstItems.SelectedIndex]);
        }

        private void Edit(Vulnerability entity)
        {
            if (_editForm != null && !_editForm.IsDisposed)
            {
                _editForm.Activate();
                return;
            }

            _editForm = new VulnEdit(_repository, _typeRepository);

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
            if (MessageBox.Show("Opravdu smazat vybranou zranitelnost?", "Potvrzení", MessageBoxButtons.YesNo) == DialogResult.No) return;
            try
            {
                _repository.Delete(Items[lstItems.SelectedIndex].Id);
                GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zranitelnost se nepodařilo smazat. Je používána v jiných částech aplikace.", "Chyba", MessageBoxButtons.OK);
            }

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Edit(new Vulnerability());

        }
    }
}
