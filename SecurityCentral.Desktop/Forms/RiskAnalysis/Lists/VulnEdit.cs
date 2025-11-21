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
    public partial class VulnEdit : Form
    {
        private int Id { get; set; } = 0;
        private readonly IVulnerabilityRepository _repository;
        private readonly IVulnerabilityTypeRepository _typeRepository;
        private Vulnerability _entity { get; set; } = new();
        public VulnEdit(IVulnerabilityRepository vulnerabilityRepository, IVulnerabilityTypeRepository vulnerabilityTypeRepository)
        {
            InitializeComponent();
            _repository = vulnerabilityRepository;
            _typeRepository = vulnerabilityTypeRepository;
            GetTypes();
        }

        public void SetEntity(Vulnerability entity)
        {
            _entity = entity;
            txtName.Text = _entity.Name;
            txtDescription.Text = _entity.Description;
            txtCode.Text = _entity.Code;
            if (entity.VulnerabilityType != null)
            {
                lstTypes.SelectedItem = entity.VulnerabilityType.Name;
            }
            else
            {
                lstTypes.SelectedIndex = 0;
            }
        }

        private void GetTypes()
        {
            List<VulnerabilityType> groups = _typeRepository.GetAll().ToList();
            lstTypes.Items.Clear();
            int selectedIndex = 0;
            for (int i = 0; i < groups.Count; i++)
            {
                lstTypes.Items.Add(groups[i].Name);
                if (_entity.VulnerabilityTypeId == groups[i].Id) selectedIndex = i;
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
            _entity.Name = txtName.Text;
            _entity.Description = txtDescription.Text;
            _entity.Code = txtCode.Text;
            if (lstTypes.SelectedIndex >= 0)
            {
                _entity.VulnerabilityTypeId = _typeRepository.GetAll().ToList()[lstTypes.SelectedIndex].Id;
            }
            else
            {
                MessageBox.Show("Není vybrán typ", "Chyba", MessageBoxButtons.OK);
                return;
            }
            if (_entity.Id == 0)
            {
                _repository.Add(_entity);
            }
            else
            {
                _repository.Update(_entity);
            }
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void VulnEdit_Load(object sender, EventArgs e)
        {
            GetTypes();


        }
    }
}
