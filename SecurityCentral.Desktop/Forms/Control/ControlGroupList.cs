using Microsoft.Extensions.DependencyInjection;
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
using static System.Formats.Asn1.AsnWriter;

namespace SecurityCentral.Desktop.Forms.Control
{
    public partial class ControlGroupList : Form
    {
        //private readonly IServiceProvider _serviceProvider;
        private readonly IControlGroupRepository _repository;
        private List<ControlGroup> items { get; set; } = new List<ControlGroup>();

        private List<ColumnDefinition> columns { get; set; }
        private ControlGroupEdit? _editForm;
        public ControlGroupList(IControlGroupRepository controlGroupRepository)
        {
            InitializeComponent();
            _repository = controlGroupRepository;
            columns = new();
            columns.Add(new("Name", 20, "Název"));
            columns.Add(new("Description", 60, "Popis"));
            lblHeader.Text = StringFormatter.GetHeaderString(columns);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Edit(new ControlGroup());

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

        private void ControlGroupList_Load(object sender, EventArgs e)
        {
            GetData();

        }


        // Toto je obslužná metoda události
        //private void OnDataChanged(object? sender, EventArgs e)
        //{
        //    // Zde zavoláme metodu pro aktualizaci
        //    GetData();
        //}

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            Edit(items[lstItems.SelectedIndex]);

        }

        private void Edit(ControlGroup entity)
        {
            if (_editForm != null && !_editForm.IsDisposed)
            {
                _editForm.Activate();
                return;
            }

            _editForm = new ControlGroupEdit(_repository);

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
            if (MessageBox.Show("Opravdu smazat?", "Smazat", MessageBoxButtons.YesNo) == DialogResult.No) return;
            _repository.Delete(items[lstItems.SelectedIndex].Id);
            GetData();
        }
    }
}
