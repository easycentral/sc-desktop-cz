using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecurityCentral.Desktop.Forms
{
    public partial class Print : Form
    {
        private string _content { get; set; }="";
        public Print()
        {
            InitializeComponent();
        }
        private void Print_Load(object sender, EventArgs e)
        {
            txtContent.Text = _content;
        }
        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtContent.Text))
            {
                Clipboard.SetText(txtContent.Text);
            }
        }
        public void SetContent(string content)
        {
            _content = content;
            if (txtContent != null)
            {
                txtContent.Text = _content;
            }
        }

    }
}
