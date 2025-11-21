using Microsoft.VisualBasic;
using SecurityCentral.Desktop.Components;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SecurityCentral.Desktop.Components;
using SecurityCentral.Desktop.Data;
using Microsoft.Extensions.DependencyInjection;

namespace SecurityCentral.Desktop.Forms.File
{
    public partial class Import : Form
    {
        private readonly IServiceProvider _serviceProvider;

        List<ListItem> ImportTypeList = new();
        public Import(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {

            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    switch (ImportTypeList[lstImportType.SelectedIndex].Value)
                    {
                        case 1:
                            {

                                var importService = scope.ServiceProvider.GetRequiredService<ImportControls>();
                                                               
                                string result = importService.ImportData(txtData.Text);
                                
                                if (result == "OK") MessageBox.Show("Data byla úspěšně naimportována.", "Úspěch", MessageBoxButtons.OK);
                                else MessageBox.Show(result, "Chyba importu", MessageBoxButtons.OK);
                                break;
                            }
                            case 2:
                            {
                                var importService = scope.ServiceProvider.GetRequiredService<ImportProbabilities>();
                                string result = importService.ImportData(txtData.Text);
                                if (result == "OK") MessageBox.Show("Data byla úspěšně naimportována.", "Úspěch", MessageBoxButtons.OK);
                                else MessageBox.Show(result, "Chyba importu", MessageBoxButtons.OK);
                                break;
                            }
                        default:
                            {
                                MessageBox.Show("Není vybrán typ importu.", "Chyba", MessageBoxButtons.OK);
                                break;
                            }
                    }
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Import selhal: {ex.Message}");
                }
            } 

            
        }

        private void Import_Load(object sender, EventArgs e)
        {
            ImportTypeList.Clear();
            ImportTypeList.Add(new ListItem(1,"Opatření"));
            ImportTypeList.Add(new ListItem(2, "Pravděpodobnosti"));

            lstImportType.Items.Clear();
            for (int i=0;i < ImportTypeList.Count; i++)
            {
                lstImportType.Items.Add(ImportTypeList[i].Text);
            }
        }
    }
}
