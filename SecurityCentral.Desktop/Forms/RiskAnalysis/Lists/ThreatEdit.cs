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

namespace SecurityCentral.Desktop.Forms.RiskAnalysis.Lists
{
    public partial class ThreatEdit : Form
    {
        private int Id { get; set; } = 0;
        private readonly IThreatRepository _repository;
        private readonly IThreatTypeRepository _typeRepository;
        private Threat Entity { get; set; } = new();
        public ThreatEdit(IThreatRepository threatRepository, IThreatTypeRepository threatTypeRepository)
        {
            InitializeComponent();
            _repository = threatRepository;
            _typeRepository = threatTypeRepository;
            GetTypes();

        }

        public void SetEntity(Threat entity)
        {
            this.Entity = entity;
            txtName.Text = Entity.Name;
            txtDescription.Text = Entity.Description;
            txtCode.Text = Entity.Code;
            if (entity.ThreatType != null)
            {
                lstTypes.SelectedItem = entity.ThreatType.Name;
            }
            else
            {
                lstTypes.SelectedIndex = 0;
            }
        }

        private void GetTypes()
        {
            List<ThreatType> groups = _typeRepository.GetAll().ToList();
            lstTypes.Items.Clear();
            int selectedIndex = 0;
            for (int i = 0; i < groups.Count; i++)
            {
                lstTypes.Items.Add(groups[i].Name);
                if (Entity.ThreatTypeId == groups[i].Id) selectedIndex = i;
            }
            lstTypes.SelectedIndex = selectedIndex;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Pole Název je povinné", "Chyba", MessageBoxButtons.OK);
                return;
            }
            //ControlGroup group=new(Id,txtName.Text, txtDescription.Text);
            Entity.Name = txtName.Text;
            Entity.Description = txtDescription.Text;
            Entity.Code = txtCode.Text;
            if (lstTypes.SelectedIndex >= 0)
            {
                Entity.ThreatTypeId = _typeRepository.GetAll().ToList()[lstTypes.SelectedIndex].Id;
            }
            else
            {
                MessageBox.Show("Není vybrán typ", "Chyba", MessageBoxButtons.OK);
                return;
            }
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
