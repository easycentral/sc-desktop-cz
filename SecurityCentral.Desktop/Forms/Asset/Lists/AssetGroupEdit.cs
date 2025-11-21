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
using System.Xml.Linq;

namespace SecurityCentral.Desktop.Forms.Asset.Lists
{
    public partial class AssetGroupEdit : Form
    {
        private int Id { get; set; } = 0;
        private readonly IAssetGroupRepository _repository;
        private AssetGroup Entity { get; set; } = new();
        //udalost pro zmenu dat
        public event EventHandler? DataChanged;
        public AssetGroupEdit(IAssetGroupRepository assetGroupRepository)
        {
            InitializeComponent();
            _repository = assetGroupRepository;
        }
        public void SetEntity(AssetGroup entity)
        {
            this.Entity = entity;
            txtName.Text = Entity.Name;
            txtDescription.Text = Entity.Description;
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
            Entity.Name = txtName.Text;
            Entity.Description = txtDescription.Text;
            if (Entity.Id == 0)
            {
                _repository.Add(Entity);
            }
            else
            {
                _repository.Update(Entity);
            }
            DataChanged?.Invoke(this, EventArgs.Empty);
            this.Close();
        }

    }
}
