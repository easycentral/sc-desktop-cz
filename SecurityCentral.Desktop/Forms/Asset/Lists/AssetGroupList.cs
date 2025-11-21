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

namespace SecurityCentral.Desktop.Forms.Asset.Lists
{
    public partial class AssetGroupList : Form
    {
        private readonly IAssetGroupRepository _repository;
        private List<AssetGroup> items { get; set; } = new List<AssetGroup>();

        private List<ColumnDefinition> columns { get; set; }
        private AssetGroupEdit? _editForm;
        public AssetGroupList(IAssetGroupRepository assetGroupRepository)
        {
            InitializeComponent();
            _repository = assetGroupRepository;
            columns = new();
            columns.Add(new("Name", 40, "Název"));
            //columns.Add(new("Description", 60, "Popis"));
            lblHeader.Text = StringFormatter.GetHeaderString(columns);

        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            Edit(new AssetGroup());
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
        private void AssetGroupList_Load(object sender, EventArgs e)
        {
            columns = new();
            columns.Add(new("Name", 20, "Název"));
            columns.Add(new("Description", 60, "Popis"));
            lblHeader.Text = StringFormatter.GetHeaderString(columns);
            GetData();
        }
        // Toto je obslužná metoda události
        private void OnDataChanged(object? sender, EventArgs e)
        {
            GetData();
        }
        private void Edit(AssetGroup entity)
        {
            if (_editForm != null)
            {
                _editForm.Close();
                _editForm = null;
            }
            _editForm = new AssetGroupEdit(_repository);
            _editForm.SetEntity(entity);
            _editForm.DataChanged += OnDataChanged; // Přihlášení k události
            _editForm.FormClosed += (s, e) => { _editForm = null; }; // Uvolnění reference po zavření formuláře
            _editForm.Show();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            Edit(items[lstItems.SelectedIndex]);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            var item = items[lstItems.SelectedIndex];
            var result = MessageBox.Show($"Opravdu chcete smazat skupinu '{item.Name}'?", "Potvrzení smazání", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _repository.Delete(item.Id);
                    GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Chyba při mazání: {ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
    }
}
