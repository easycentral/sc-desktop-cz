using Microsoft.VisualBasic;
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
    public partial class ControlGroupEdit : Form
    {
        private int Id { get; set; } = 0;
        private readonly IControlGroupRepository _groupRepository;
        private ControlGroup Entity { get; set; } = new();
        //udalost pro zmenu dat
        public event EventHandler? DataChanged;

        public ControlGroupEdit(IControlGroupRepository groupRepository)
        {
            InitializeComponent();
            _groupRepository = groupRepository;
            
        }

        public void SetEntity(ControlGroup entity)
        {
            this.Entity = entity;
            txtName.Text = Entity.Name;
            txtDescription.Text = Entity.Description;
            //if (id == 0) return;
            //ControlGroup? Item = _groupRepository.GetById(id);
            //if (Item != null)
            //{
            //    txtName.Text = Item.Name;
            //    txtDescription.Text = Item.Description;
            //}
            //else Id = 0;
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text=="")
            {
                MessageBox.Show("Pole Název je povinné", "Chyba", MessageBoxButtons.OK);
                return;
            }
            //ControlGroup group=new(Id,txtName.Text, txtDescription.Text);
            Entity.Name=txtName.Text;
            Entity.Description=txtDescription.Text;

            if (Entity.Id == 0)
            {
                _groupRepository.Add(Entity);
            }
            else
            {
                _groupRepository.Update(Entity);
            }
            DataChanged?.Invoke(this, EventArgs.Empty);
            this.Close();
            
        }
    }
}
