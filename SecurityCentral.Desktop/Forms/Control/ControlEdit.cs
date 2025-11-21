using SecurityCentral.Data.Entities;
using SecurityCentral.Data.Repositories;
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
    public partial class ControlEdit : Form
    {
        private int Id { get; set; } = 0;
        private readonly IControlRepository _repository;
        private readonly IControlGroupRepository _groupRepository;
        private SecurityCentral.Data.Entities.Control Entity { get; set; } = new();
        public ControlEdit(IControlRepository repository, IControlGroupRepository groupRepository)
        {
            InitializeComponent();
            _repository = repository;
            _groupRepository = groupRepository;
        }

        public void SetEntity(SecurityCentral.Data.Entities.Control entity)
        {
            this.Entity = entity;
            txtName.Text = Entity.Name;
            txtDescription.Text = Entity.Description;
            txtCode.Text = Entity.Code;
            getGroups();
            if (entity.ControlGroup != null)
            {
                lstGroups.SelectedItem = entity.ControlGroup.Name;
            }
            else
            {
                lstGroups.SelectedIndex = 0;
            }
        }

        private void getGroups()
        {
            List<ControlGroup> groups = _groupRepository.GetAll().ToList();
            lstGroups.Items.Clear();
            int selectedIndex = 0;
            for (int i = 0; i < groups.Count; i++)
            {
                lstGroups.Items.Add(groups[i].Name);
                if (Entity.ControlGroupId == groups[i].Id) selectedIndex = i;
            }
            lstGroups.SelectedIndex = selectedIndex;
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Pole Název je povinné", "Chyba", MessageBoxButtons.OK);
                return;
            }
            if (txtCode.Text == "")
            {
                MessageBox.Show("Pole Kód je povinné", "Chyba", MessageBoxButtons.OK);
                return;
            }

            //ControlGroup group=new(Id,txtName.Text, txtDescription.Text);
            Entity.Name = txtName.Text;
            Entity.Description = txtDescription.Text;
            Entity.Code = txtCode.Text;

            if (Entity.Id == 0)
            {
                _repository.Add(Entity);
            }
            else
            {
                _repository.Update(Entity);
            }

            this.Close();

        }

        private void lstGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            Entity.ControlGroupId = _groupRepository.GetAll().ToList()[lstGroups.SelectedIndex].Id;
        }
    }
}
