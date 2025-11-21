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
    public partial class VulnTypeEdit : Form
    {
        private int Id { get; set; } = 0;
        private readonly IVulnerabilityTypeRepository _repository;
        private VulnerabilityType _entity { get; set; } = new();
        //udalost pro zmenu dat
        public event EventHandler? DataChanged;
        public VulnTypeEdit(IVulnerabilityTypeRepository vulnerabilityTypeRepository)
        {
            InitializeComponent();
            _repository = vulnerabilityTypeRepository;
        }
        public void SetEntity(VulnerabilityType entity)
        {
            this._entity = entity;
            txtName.Text = _entity.Name;
            txtDescription.Text = _entity.Description;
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
            if (_entity.Id == 0)
            {
                _repository.Add(_entity);
            }
            else
            {
                _repository.Update(_entity);
            }
            DataChanged?.Invoke(this, EventArgs.Empty);
            this.Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
