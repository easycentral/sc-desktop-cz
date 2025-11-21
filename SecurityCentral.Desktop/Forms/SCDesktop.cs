using Microsoft.Extensions.DependencyInjection;
using SecurityCentral.Desktop.Forms.Asset.Lists;
using SecurityCentral.Desktop.Forms.Control;
using SecurityCentral.Desktop.Forms.File;
using SecurityCentral.Desktop.Forms.RiskAnalysis;
using SecurityCentral.Desktop.Forms.RiskAnalysis.Lists;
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

    public partial class SCDesktop : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private ControlGroupList? _controlGroupListForm;
        private ControlList? _controlListForm;
        private ThreatTypeList? _threatTypeListForm;
        private VulnTypeList? _vulnTypeListForm;
        private ThreatList? _threatListForm;
        private VulnList? _vulnListForm;
        private Import? _importForm;
        private AssetGroupList? _assetGroupListForm;
        private ProbabilityList? _probabilityListForm;
        private Print? _printForm;
        private RiskScenarioList? _riskScenarioListForm;
        private RequiredControls? _requiredControlsForm;

        public SCDesktop(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        public Print? OpenPrintForm()
        {
            if (_printForm != null && !_printForm.IsDisposed)
            {
                _printForm.Activate();
                return _printForm;
            }
            _printForm = new Print();
            _printForm.MdiParent = this;
            _printForm.Show();
            return _printForm;
        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuControlGroup_Click(object sender, EventArgs e)
        {
            // Pokud je formulář se seznamem již otevřen, aktivujeme ho a vrátíme se
            if (_controlGroupListForm != null && !_controlGroupListForm.IsDisposed)
            {
                _controlGroupListForm.Activate();
                return;
            }
            // Vytvoříme scope pro formulář se seznamem
            var scope = _serviceProvider.CreateScope();
            _controlGroupListForm = scope.ServiceProvider.GetRequiredService<ControlGroupList>();
            // Zaznamenáme si scope a předáme ho formuláři se seznamem
            _controlGroupListForm.FormClosed += (s, args) => scope.Dispose();
            //ControlGroupList frm = _serviceProvider.GetRequiredService<ControlGroupList>();

            _controlGroupListForm.MdiParent = this;
            _controlGroupListForm.Show();
        }

        private void mnuControls_Click(object sender, EventArgs e)
        {
            if (_controlListForm != null && !_controlListForm.IsDisposed)
            {
                _controlListForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _controlListForm = scope.ServiceProvider.GetRequiredService<ControlList>();
            _controlListForm.FormClosed += (s, args) => scope.Dispose();
            _controlListForm.MdiParent = this;
            _controlListForm.Show();
        }


        private void mnuThreatTypes_Click(object sender, EventArgs e)
        {
            if (_threatTypeListForm != null && !_threatTypeListForm.IsDisposed)
            {
                _threatTypeListForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _threatTypeListForm = scope.ServiceProvider.GetRequiredService<ThreatTypeList>();
            _threatTypeListForm.FormClosed += (s, args) => scope.Dispose();
            _threatTypeListForm.MdiParent = this;
            _threatTypeListForm.Show();
        }

        private void mnuVulnerabilityTypes_Click(object sender, EventArgs e)
        {
            if (_vulnTypeListForm != null && !_vulnTypeListForm.IsDisposed)
            {
                _vulnTypeListForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _vulnTypeListForm = scope.ServiceProvider.GetRequiredService<VulnTypeList>();
            _vulnTypeListForm.FormClosed += (s, args) => scope.Dispose();
            _vulnTypeListForm.MdiParent = this;
            _vulnTypeListForm.Show();

        }


        private void mnuThreats_Click(object sender, EventArgs e)
        {
            if (_threatListForm != null && !_threatListForm.IsDisposed)
            {
                _threatListForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _threatListForm = scope.ServiceProvider.GetRequiredService<ThreatList>();
            _threatListForm.FormClosed += (s, args) => scope.Dispose();
            _threatListForm.MdiParent = this;
            _threatListForm.Show();
        }

        private void mnuVulnerabilities_Click(object sender, EventArgs e)
        {
            if (_vulnListForm != null && !_vulnListForm.IsDisposed)
            {
                _vulnListForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _vulnListForm = scope.ServiceProvider.GetRequiredService<VulnList>();
            _vulnListForm.FormClosed += (s, args) => scope.Dispose();
            _vulnListForm.MdiParent = this;
            _vulnListForm.Show();

        }

        private void mnuImport_Click(object sender, EventArgs e)
        {
            if (_importForm != null && !_importForm.IsDisposed)
            {
                _importForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _importForm = scope.ServiceProvider.GetRequiredService<Import>();
            _importForm.FormClosed += (s, args) => scope.Dispose();
            _importForm.MdiParent = this;
            _importForm.Show();

        }

        private void mnuAssetGroups_Click(object sender, EventArgs e)
        {
            if (_assetGroupListForm != null && !_assetGroupListForm.IsDisposed)
            {
                _assetGroupListForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _assetGroupListForm = scope.ServiceProvider.GetRequiredService<AssetGroupList>();
            _assetGroupListForm.FormClosed += (s, args) => scope.Dispose();
            _assetGroupListForm.MdiParent = this;
            _assetGroupListForm.Show();
        }

        private void mnuProbability_Click(object sender, EventArgs e)
        {
            if (_probabilityListForm != null && !_probabilityListForm.IsDisposed)
            {
                _probabilityListForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _probabilityListForm = scope.ServiceProvider.GetRequiredService<ProbabilityList>();
            _probabilityListForm.FormClosed += (s, args) => scope.Dispose();
            _probabilityListForm.MdiParent = this;
            _probabilityListForm.Show();

        }

        private void mnuRiskScenario_Click(object sender, EventArgs e)
        {
            if (_riskScenarioListForm != null && !_riskScenarioListForm.IsDisposed)
            {
                _riskScenarioListForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _riskScenarioListForm = scope.ServiceProvider.GetRequiredService<RiskScenarioList>();
            _riskScenarioListForm.FormClosed += (s, args) => scope.Dispose();
            _riskScenarioListForm.MdiParent = this;
            _riskScenarioListForm.Show();

        }

        private void mnuRequiredControls_Click(object sender, EventArgs e)
        {
            if (_requiredControlsForm != null && !_requiredControlsForm.IsDisposed)
            {
                _requiredControlsForm.Activate();
                return;
            }
            var scope = _serviceProvider.CreateScope();
            _requiredControlsForm = scope.ServiceProvider.GetRequiredService<RequiredControls>();
            _requiredControlsForm.FormClosed += (s, args) => scope.Dispose();
            _requiredControlsForm.MdiParent = this;
            _requiredControlsForm.Show();

        }
    }
}
