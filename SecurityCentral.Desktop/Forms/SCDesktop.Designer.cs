namespace SecurityCentral.Desktop.Forms
{
    partial class SCDesktop
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mnuMain = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuImport = new ToolStripMenuItem();
            mnuFileExit = new ToolStripMenuItem();
            mnuAsset = new ToolStripMenuItem();
            mnuAssetLists = new ToolStripMenuItem();
            mnuAssetGroups = new ToolStripMenuItem();
            mnuRiskAnalysis = new ToolStripMenuItem();
            mnuProbability = new ToolStripMenuItem();
            mnuRiskScenario = new ToolStripMenuItem();
            mnuRALists = new ToolStripMenuItem();
            mnuThreats = new ToolStripMenuItem();
            mnuThreatTypes = new ToolStripMenuItem();
            mnuVulnerabilities = new ToolStripMenuItem();
            mnuVulnerabilityTypes = new ToolStripMenuItem();
            mnuControl = new ToolStripMenuItem();
            mnuControlGroup = new ToolStripMenuItem();
            mnuControls = new ToolStripMenuItem();
            nápovědaToolStripMenuItem = new ToolStripMenuItem();
            oAplikaciToolStripMenuItem = new ToolStripMenuItem();
            mnuRequiredControls = new ToolStripMenuItem();
            mnuMain.SuspendLayout();
            SuspendLayout();
            // 
            // mnuMain
            // 
            mnuMain.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            mnuMain.ImageScalingSize = new Size(20, 20);
            mnuMain.Items.AddRange(new ToolStripItem[] { mnuFile, mnuAsset, mnuRiskAnalysis, mnuControl, nápovědaToolStripMenuItem });
            mnuMain.Location = new Point(0, 0);
            mnuMain.Name = "mnuMain";
            mnuMain.Size = new Size(1242, 27);
            mnuMain.TabIndex = 1;
            mnuMain.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuImport, mnuFileExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(75, 23);
            mnuFile.Text = "&Soubor";
            // 
            // mnuImport
            // 
            mnuImport.Name = "mnuImport";
            mnuImport.Size = new Size(177, 24);
            mnuImport.Text = "&Import";
            mnuImport.Click += mnuImport_Click;
            // 
            // mnuFileExit
            // 
            mnuFileExit.Name = "mnuFileExit";
            mnuFileExit.ShortcutKeys = Keys.Alt | Keys.X;
            mnuFileExit.Size = new Size(177, 24);
            mnuFileExit.Text = "&Konec";
            mnuFileExit.Click += mnuFileExit_Click;
            // 
            // mnuAsset
            // 
            mnuAsset.DropDownItems.AddRange(new ToolStripItem[] { mnuAssetLists });
            mnuAsset.Name = "mnuAsset";
            mnuAsset.Size = new Size(75, 23);
            mnuAsset.Text = "&Aktiva";
            // 
            // mnuAssetLists
            // 
            mnuAssetLists.DropDownItems.AddRange(new ToolStripItem[] { mnuAssetGroups });
            mnuAssetLists.Name = "mnuAssetLists";
            mnuAssetLists.Size = new Size(159, 24);
            mnuAssetLists.Text = "Čí&selníky";
            // 
            // mnuAssetGroups
            // 
            mnuAssetGroups.Name = "mnuAssetGroups";
            mnuAssetGroups.Size = new Size(195, 24);
            mnuAssetGroups.Text = "&Skupiny aktiv";
            mnuAssetGroups.Click += mnuAssetGroups_Click;
            // 
            // mnuRiskAnalysis
            // 
            mnuRiskAnalysis.DropDownItems.AddRange(new ToolStripItem[] { mnuProbability, mnuRiskScenario, mnuRALists });
            mnuRiskAnalysis.Name = "mnuRiskAnalysis";
            mnuRiskAnalysis.Size = new Size(129, 23);
            mnuRiskAnalysis.Text = "&Risk analýza";
            // 
            // mnuProbability
            // 
            mnuProbability.Name = "mnuProbability";
            mnuProbability.Size = new Size(222, 24);
            mnuProbability.Text = "&Pravděpodobnosti";
            mnuProbability.Click += mnuProbability_Click;
            // 
            // mnuRiskScenario
            // 
            mnuRiskScenario.Name = "mnuRiskScenario";
            mnuRiskScenario.Size = new Size(222, 24);
            mnuRiskScenario.Text = "&Rizikové scénáře";
            mnuRiskScenario.Click += mnuRiskScenario_Click;
            // 
            // mnuRALists
            // 
            mnuRALists.DropDownItems.AddRange(new ToolStripItem[] { mnuThreats, mnuThreatTypes, mnuVulnerabilities, mnuVulnerabilityTypes });
            mnuRALists.Name = "mnuRALists";
            mnuRALists.Size = new Size(222, 24);
            mnuRALists.Text = "Čí&selníky";
            // 
            // mnuThreats
            // 
            mnuThreats.Name = "mnuThreats";
            mnuThreats.Size = new Size(240, 24);
            mnuThreats.Text = "&Hrozby";
            mnuThreats.Click += mnuThreats_Click;
            // 
            // mnuThreatTypes
            // 
            mnuThreatTypes.Name = "mnuThreatTypes";
            mnuThreatTypes.Size = new Size(240, 24);
            mnuThreatTypes.Text = "&Typy hrozeb";
            mnuThreatTypes.Click += mnuThreatTypes_Click;
            // 
            // mnuVulnerabilities
            // 
            mnuVulnerabilities.Name = "mnuVulnerabilities";
            mnuVulnerabilities.Size = new Size(240, 24);
            mnuVulnerabilities.Text = "&Zranitelnosti";
            mnuVulnerabilities.Click += mnuVulnerabilities_Click;
            // 
            // mnuVulnerabilityTypes
            // 
            mnuVulnerabilityTypes.Name = "mnuVulnerabilityTypes";
            mnuVulnerabilityTypes.Size = new Size(240, 24);
            mnuVulnerabilityTypes.Text = "Ty&py zranitelností";
            mnuVulnerabilityTypes.Click += mnuVulnerabilityTypes_Click;
            // 
            // mnuControl
            // 
            mnuControl.DropDownItems.AddRange(new ToolStripItem[] { mnuControls, mnuControlGroup, mnuRequiredControls });
            mnuControl.Name = "mnuControl";
            mnuControl.Size = new Size(93, 23);
            mnuControl.Text = "&Opatření";
            // 
            // mnuControlGroup
            // 
            mnuControlGroup.Name = "mnuControlGroup";
            mnuControlGroup.Size = new Size(249, 24);
            mnuControlGroup.Text = "&Skupiny opatření";
            mnuControlGroup.Click += mnuControlGroup_Click;
            // 
            // mnuControls
            // 
            mnuControls.Name = "mnuControls";
            mnuControls.Size = new Size(249, 24);
            mnuControls.Text = "&Opatření";
            mnuControls.Click += mnuControls_Click;
            // 
            // nápovědaToolStripMenuItem
            // 
            nápovědaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { oAplikaciToolStripMenuItem });
            nápovědaToolStripMenuItem.Name = "nápovědaToolStripMenuItem";
            nápovědaToolStripMenuItem.Size = new Size(93, 23);
            nápovědaToolStripMenuItem.Text = "&Nápověda";
            // 
            // oAplikaciToolStripMenuItem
            // 
            oAplikaciToolStripMenuItem.Name = "oAplikaciToolStripMenuItem";
            oAplikaciToolStripMenuItem.Size = new Size(168, 24);
            oAplikaciToolStripMenuItem.Text = "O aplikaci";
            // 
            // mnuRequiredControls
            // 
            mnuRequiredControls.Name = "mnuRequiredControls";
            mnuRequiredControls.Size = new Size(249, 24);
            mnuRequiredControls.Text = "&Požadovaná opatření";
            mnuRequiredControls.Click += mnuRequiredControls_Click;
            // 
            // SCDesktop
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1242, 677);
            Controls.Add(mnuMain);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            IsMdiContainer = true;
            MainMenuStrip = mnuMain;
            Margin = new Padding(4);
            Name = "SCDesktop";
            Text = "SCDesktop";
            mnuMain.ResumeLayout(false);
            mnuMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnuMain;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuFileExit;
        private ToolStripMenuItem mnuAsset;
        private ToolStripMenuItem mnuRiskAnalysis;
        private ToolStripMenuItem mnuControl;
        private ToolStripMenuItem mnuControlGroup;
        private ToolStripMenuItem mnuControls;
        private ToolStripMenuItem nápovědaToolStripMenuItem;
        private ToolStripMenuItem oAplikaciToolStripMenuItem;
        private ToolStripMenuItem mnuRALists;
        private ToolStripMenuItem mnuThreats;
        private ToolStripMenuItem mnuThreatTypes;
        private ToolStripMenuItem mnuVulnerabilities;
        private ToolStripMenuItem mnuVulnerabilityTypes;
        private ToolStripMenuItem mnuImport;
        private ToolStripMenuItem mnuAssetLists;
        private ToolStripMenuItem mnuAssetGroups;
        private ToolStripMenuItem mnuProbability;
        private ToolStripMenuItem mnuRiskScenario;
        private ToolStripMenuItem mnuRequiredControls;
    }
}