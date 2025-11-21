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

namespace SecurityCentral.Desktop.Forms.Control
{
    public partial class ControlList : Form
    {
        private readonly IControlRepository _repository;
        private readonly IControlGroupRepository _groupRepository;
        private List<SecurityCentral.Data.Entities.Control> Items { get; set; } = new List<SecurityCentral.Data.Entities.Control>();
        private List<ControlGroup> controlGroups { get; set; } = new List<ControlGroup>();

        private List<ColumnDefinition> columns { get; set; }
        private ControlEdit? _editForm;
        public ControlList(IControlRepository controlRepository, IControlGroupRepository groupRepository)
        {
            InitializeComponent();
            _repository = controlRepository;
            columns = new();
            columns.Add(new("Code", 10, "Kód"));
            columns.Add(new("Name", 20, "Název"));
            columns.Add(new("Description", 60, "Popis"));
            lblHeader.Text = StringFormatter.GetHeaderString(columns);
            _groupRepository = groupRepository;
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            if (controlGroups.Count == 0)
            {
                MessageBox.Show("Nejdříve vytvořte skupinu opatření.", "Chyba", MessageBoxButtons.OK);
                return;
            }
            if (lstGroups.SelectedIndex > 0)
            {
                int groupId = controlGroups[lstGroups.SelectedIndex - 1].Id;
                SecurityCentral.Data.Entities.Control newControl = new SecurityCentral.Data.Entities.Control();
                newControl.ControlGroupId = groupId;
                newControl.ControlGroup = controlGroups[lstGroups.SelectedIndex - 1];
                Edit(newControl);
            }
            else
            {
                Edit(new SecurityCentral.Data.Entities.Control());
            }
                
        }
        private void GetData()
        {
            Items = _repository.GetAll().ToList();
            if (lstGroups.SelectedIndex > 0)
            {
                int groupId = controlGroups[lstGroups.SelectedIndex - 1].Id;
                Items = Items.Where(i => i.ControlGroupId == groupId).ToList();
            }
            lstItems.Items.Clear();
            for (int i = 0; i < Items.Count; i++)
            {
                lstItems.Items.Add(StringFormatter.ToTableString(Items[i], columns));
            }
            lstItems.SelectedIndex = -1;
            lstItems.Refresh();

        }

        private void GetGroups()
        {
            controlGroups = _groupRepository.GetAll().ToList();
            lstGroups.Items.Clear();
            lstGroups.Items.Add("--- Všechny skupiny ---");
            for (int i = 0; i < controlGroups.Count; i++)
            {
                lstGroups.Items.Add(controlGroups[i].Name);
            }
            lstGroups.SelectedIndex = 0;
            lstGroups.Refresh();
        }

        private void Form_Load(object sender, EventArgs e)
        {
            GetGroups();
            GetData();

        }




        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;
            Edit(Items[lstItems.SelectedIndex]);

        }

        private void Edit(SecurityCentral.Data.Entities.Control entity)
        {
            if (_editForm != null && !_editForm.IsDisposed)
            {
                _editForm.Activate();
                return;
            }

            _editForm = new ControlEdit(_repository, _groupRepository);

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
            _repository.Delete(Items[lstItems.SelectedIndex].Id);
            GetData();
        }

        private void lstGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetData();
        }
    }
}
