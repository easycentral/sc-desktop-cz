namespace SecurityCentral.Desktop.Forms.RiskAnalysis
{
    partial class RiskScenarioEdit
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            grpProbability = new GroupBox();
            btnSearch = new Button();
            lstProbabilities = new ComboBox();
            txtProbDescription = new TextBox();
            txtVulnerability = new TextBox();
            txtThreat = new TextBox();
            txtValue = new TextBox();
            txtVulnValue = new TextBox();
            txtThreatValue = new TextBox();
            txtAssetGroup = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label16 = new Label();
            label6 = new Label();
            grpImpact = new GroupBox();
            txtReput = new TextBox();
            numReput = new NumericUpDown();
            txtFin = new TextBox();
            numFin = new NumericUpDown();
            txtAvail = new TextBox();
            numAvail = new NumericUpDown();
            label11 = new Label();
            label10 = new Label();
            txtInteg = new TextBox();
            label9 = new Label();
            numInteg = new NumericUpDown();
            label8 = new Label();
            txtConf = new TextBox();
            label7 = new Label();
            numConf = new NumericUpDown();
            label12 = new Label();
            lstMethod = new ComboBox();
            label13 = new Label();
            txtRiskLevel = new TextBox();
            label14 = new Label();
            txtDescription = new TextBox();
            label15 = new Label();
            txtName = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            btnPrint = new Button();
            label17 = new Label();
            lstControls = new ListBox();
            btnControls = new Button();
            txtOveralImpact = new TextBox();
            grpProbability.SuspendLayout();
            grpImpact.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numReput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAvail).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInteg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numConf).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 147);
            label3.Name = "label3";
            label3.Size = new Size(117, 19);
            label3.TabIndex = 27;
            label3.Text = "Zranitelnost";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 114);
            label2.Name = "label2";
            label2.Size = new Size(63, 19);
            label2.TabIndex = 28;
            label2.Text = "Hrozba";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 81);
            label1.Name = "label1";
            label1.Size = new Size(99, 19);
            label1.TabIndex = 29;
            label1.Text = "Typ aktiva";
            // 
            // grpProbability
            // 
            grpProbability.Controls.Add(btnSearch);
            grpProbability.Controls.Add(lstProbabilities);
            grpProbability.Controls.Add(txtProbDescription);
            grpProbability.Controls.Add(txtVulnerability);
            grpProbability.Controls.Add(txtThreat);
            grpProbability.Controls.Add(txtValue);
            grpProbability.Controls.Add(txtVulnValue);
            grpProbability.Controls.Add(txtThreatValue);
            grpProbability.Controls.Add(txtAssetGroup);
            grpProbability.Controls.Add(label5);
            grpProbability.Controls.Add(label3);
            grpProbability.Controls.Add(label2);
            grpProbability.Controls.Add(label4);
            grpProbability.Controls.Add(label16);
            grpProbability.Controls.Add(label1);
            grpProbability.Location = new Point(12, 12);
            grpProbability.Name = "grpProbability";
            grpProbability.Size = new Size(1005, 304);
            grpProbability.TabIndex = 30;
            grpProbability.TabStop = false;
            grpProbability.Text = "Pravděpodobnost";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(891, 260);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(108, 38);
            btnSearch.TabIndex = 32;
            btnSearch.Text = "Vyhledat";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // lstProbabilities
            // 
            lstProbabilities.FormattingEnabled = true;
            lstProbabilities.Location = new Point(184, 35);
            lstProbabilities.Name = "lstProbabilities";
            lstProbabilities.Size = new Size(815, 27);
            lstProbabilities.TabIndex = 31;
            lstProbabilities.SelectedIndexChanged += lstProbabilities_SelectedIndexChanged;
            // 
            // txtProbDescription
            // 
            txtProbDescription.Location = new Point(31, 206);
            txtProbDescription.Multiline = true;
            txtProbDescription.Name = "txtProbDescription";
            txtProbDescription.ReadOnly = true;
            txtProbDescription.ScrollBars = ScrollBars.Both;
            txtProbDescription.Size = new Size(854, 92);
            txtProbDescription.TabIndex = 30;
            // 
            // txtVulnerability
            // 
            txtVulnerability.Location = new Point(184, 144);
            txtVulnerability.Name = "txtVulnerability";
            txtVulnerability.ReadOnly = true;
            txtVulnerability.Size = new Size(370, 26);
            txtVulnerability.TabIndex = 30;
            // 
            // txtThreat
            // 
            txtThreat.Location = new Point(184, 111);
            txtThreat.Name = "txtThreat";
            txtThreat.ReadOnly = true;
            txtThreat.Size = new Size(370, 26);
            txtThreat.TabIndex = 30;
            // 
            // txtValue
            // 
            txtValue.Location = new Point(927, 78);
            txtValue.Name = "txtValue";
            txtValue.ReadOnly = true;
            txtValue.Size = new Size(72, 26);
            txtValue.TabIndex = 30;
            // 
            // txtVulnValue
            // 
            txtVulnValue.Location = new Point(560, 144);
            txtVulnValue.Name = "txtVulnValue";
            txtVulnValue.ReadOnly = true;
            txtVulnValue.Size = new Size(72, 26);
            txtVulnValue.TabIndex = 30;
            // 
            // txtThreatValue
            // 
            txtThreatValue.Location = new Point(560, 111);
            txtThreatValue.Name = "txtThreatValue";
            txtThreatValue.ReadOnly = true;
            txtThreatValue.Size = new Size(72, 26);
            txtThreatValue.TabIndex = 30;
            // 
            // txtAssetGroup
            // 
            txtAssetGroup.Location = new Point(184, 78);
            txtAssetGroup.Name = "txtAssetGroup";
            txtAssetGroup.ReadOnly = true;
            txtAssetGroup.Size = new Size(370, 26);
            txtAssetGroup.TabIndex = 30;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 184);
            label5.Name = "label5";
            label5.Size = new Size(54, 19);
            label5.TabIndex = 27;
            label5.Text = "Popis";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 38);
            label4.Name = "label4";
            label4.Size = new Size(144, 19);
            label4.TabIndex = 29;
            label4.Text = "Pravděpodobnost";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(849, 85);
            label16.Name = "label16";
            label16.Size = new Size(72, 19);
            label16.TabIndex = 29;
            label16.Text = "Hodnota";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 37);
            label6.Name = "label6";
            label6.Size = new Size(90, 19);
            label6.TabIndex = 31;
            label6.Text = "Důvěrnost";
            // 
            // grpImpact
            // 
            grpImpact.Controls.Add(txtReput);
            grpImpact.Controls.Add(numReput);
            grpImpact.Controls.Add(txtFin);
            grpImpact.Controls.Add(numFin);
            grpImpact.Controls.Add(txtAvail);
            grpImpact.Controls.Add(txtOveralImpact);
            grpImpact.Controls.Add(numAvail);
            grpImpact.Controls.Add(label11);
            grpImpact.Controls.Add(label10);
            grpImpact.Controls.Add(txtInteg);
            grpImpact.Controls.Add(label9);
            grpImpact.Controls.Add(numInteg);
            grpImpact.Controls.Add(label8);
            grpImpact.Controls.Add(txtConf);
            grpImpact.Controls.Add(label7);
            grpImpact.Controls.Add(numConf);
            grpImpact.Controls.Add(label6);
            grpImpact.Location = new Point(12, 322);
            grpImpact.Name = "grpImpact";
            grpImpact.Size = new Size(1005, 448);
            grpImpact.TabIndex = 32;
            grpImpact.TabStop = false;
            grpImpact.Text = "Hodnocení dopadu";
            // 
            // txtReput
            // 
            txtReput.Location = new Point(184, 331);
            txtReput.Multiline = true;
            txtReput.Name = "txtReput";
            txtReput.Size = new Size(815, 68);
            txtReput.TabIndex = 33;
            // 
            // numReput
            // 
            numReput.Location = new Point(102, 331);
            numReput.Name = "numReput";
            numReput.Size = new Size(65, 26);
            numReput.TabIndex = 32;
            numReput.ValueChanged += ImpactValueChanged;
            // 
            // txtFin
            // 
            txtFin.Location = new Point(184, 257);
            txtFin.Multiline = true;
            txtFin.Name = "txtFin";
            txtFin.Size = new Size(815, 68);
            txtFin.TabIndex = 33;
            // 
            // numFin
            // 
            numFin.Location = new Point(102, 257);
            numFin.Name = "numFin";
            numFin.Size = new Size(65, 26);
            numFin.TabIndex = 32;
            numFin.ValueChanged += ImpactValueChanged;
            // 
            // txtAvail
            // 
            txtAvail.Location = new Point(184, 183);
            txtAvail.Multiline = true;
            txtAvail.Name = "txtAvail";
            txtAvail.Size = new Size(815, 68);
            txtAvail.TabIndex = 33;
            // 
            // numAvail
            // 
            numAvail.Location = new Point(102, 183);
            numAvail.Name = "numAvail";
            numAvail.Size = new Size(65, 26);
            numAvail.TabIndex = 32;
            numAvail.ValueChanged += ImpactValueChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 413);
            label11.Name = "label11";
            label11.Size = new Size(126, 19);
            label11.TabIndex = 31;
            label11.Text = "Celkový dopad";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 333);
            label10.Name = "label10";
            label10.Size = new Size(81, 19);
            label10.TabIndex = 31;
            label10.Text = "Reputace";
            // 
            // txtInteg
            // 
            txtInteg.Location = new Point(184, 109);
            txtInteg.Multiline = true;
            txtInteg.Name = "txtInteg";
            txtInteg.Size = new Size(815, 68);
            txtInteg.TabIndex = 33;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 259);
            label9.Name = "label9";
            label9.Size = new Size(72, 19);
            label9.TabIndex = 31;
            label9.Text = "Finance";
            // 
            // numInteg
            // 
            numInteg.Location = new Point(102, 109);
            numInteg.Name = "numInteg";
            numInteg.Size = new Size(65, 26);
            numInteg.TabIndex = 32;
            numInteg.ValueChanged += ImpactValueChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 185);
            label8.Name = "label8";
            label8.Size = new Size(99, 19);
            label8.TabIndex = 31;
            label8.Text = "Dostupnost";
            // 
            // txtConf
            // 
            txtConf.Location = new Point(184, 35);
            txtConf.Multiline = true;
            txtConf.Name = "txtConf";
            txtConf.Size = new Size(815, 68);
            txtConf.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 111);
            label7.Name = "label7";
            label7.Size = new Size(90, 19);
            label7.TabIndex = 31;
            label7.Text = "Integrita";
            // 
            // numConf
            // 
            numConf.Location = new Point(102, 35);
            numConf.Name = "numConf";
            numConf.Size = new Size(65, 26);
            numConf.TabIndex = 32;
            numConf.ValueChanged += ImpactValueChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(1023, 25);
            label12.Name = "label12";
            label12.Size = new Size(243, 19);
            label12.TabIndex = 33;
            label12.Text = "Metoda výpočtu míry rizika";
            // 
            // lstMethod
            // 
            lstMethod.FormattingEnabled = true;
            lstMethod.Items.AddRange(new object[] { "P x D", "H x Z x D" });
            lstMethod.Location = new Point(1023, 47);
            lstMethod.Name = "lstMethod";
            lstMethod.Size = new Size(243, 27);
            lstMethod.TabIndex = 34;
            lstMethod.SelectedIndexChanged += ImpactValueChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(1023, 97);
            label13.Name = "label13";
            label13.Size = new Size(108, 19);
            label13.TabIndex = 33;
            label13.Text = "Míra rizika";
            // 
            // txtRiskLevel
            // 
            txtRiskLevel.Location = new Point(1137, 90);
            txtRiskLevel.Name = "txtRiskLevel";
            txtRiskLevel.ReadOnly = true;
            txtRiskLevel.Size = new Size(129, 26);
            txtRiskLevel.TabIndex = 30;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(1023, 213);
            label14.Name = "label14";
            label14.Size = new Size(81, 19);
            label14.TabIndex = 33;
            label14.Text = "Poznámky";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(1023, 242);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(534, 183);
            txtDescription.TabIndex = 33;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(1023, 140);
            label15.Name = "label15";
            label15.Size = new Size(54, 19);
            label15.TabIndex = 33;
            label15.Text = "Název";
            // 
            // txtName
            // 
            txtName.Location = new Point(1023, 162);
            txtName.Name = "txtName";
            txtName.Size = new Size(534, 26);
            txtName.TabIndex = 35;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(1364, 724);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 40);
            btnSave.TabIndex = 101;
            btnSave.Text = "Uložit";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(1464, 724);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 40);
            btnCancel.TabIndex = 102;
            btnCancel.Text = "Zrušit";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(1449, 40);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(108, 38);
            btnPrint.TabIndex = 32;
            btnPrint.Text = "Tisk";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(1023, 457);
            label17.Name = "label17";
            label17.Size = new Size(162, 19);
            label17.TabIndex = 33;
            label17.Text = "Navržená opatření";
            // 
            // lstControls
            // 
            lstControls.FormattingEnabled = true;
            lstControls.ItemHeight = 19;
            lstControls.Location = new Point(1023, 479);
            lstControls.Name = "lstControls";
            lstControls.Size = new Size(534, 232);
            lstControls.TabIndex = 103;
            // 
            // btnControls
            // 
            btnControls.Location = new Point(1379, 438);
            btnControls.Name = "btnControls";
            btnControls.Size = new Size(178, 38);
            btnControls.TabIndex = 32;
            btnControls.Text = "Upravit opatření";
            btnControls.UseVisualStyleBackColor = true;
            btnControls.Click += btnControls_Click;
            // 
            // txtOveralImpact
            // 
            txtOveralImpact.Location = new Point(184, 410);
            txtOveralImpact.Name = "txtOveralImpact";
            txtOveralImpact.ReadOnly = true;
            txtOveralImpact.Size = new Size(72, 26);
            txtOveralImpact.TabIndex = 30;
            // 
            // RiskScenarioEdit
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1569, 782);
            Controls.Add(lstControls);
            Controls.Add(btnControls);
            Controls.Add(btnPrint);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(txtName);
            Controls.Add(lstMethod);
            Controls.Add(label17);
            Controls.Add(label14);
            Controls.Add(label15);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(grpImpact);
            Controls.Add(grpProbability);
            Controls.Add(txtRiskLevel);
            Controls.Add(txtDescription);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            Margin = new Padding(4);
            Name = "RiskScenarioEdit";
            Text = "Úprava rizikového scénáře";
            Load += RiskScenarioEdit_Load;
            grpProbability.ResumeLayout(false);
            grpProbability.PerformLayout();
            grpImpact.ResumeLayout(false);
            grpImpact.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numReput).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAvail).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInteg).EndInit();
            ((System.ComponentModel.ISupportInitialize)numConf).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox grpProbability;
        private TextBox txtVulnerability;
        private TextBox txtThreat;
        private TextBox txtAssetGroup;
        private ComboBox lstProbabilities;
        private Label label4;
        private Button btnSearch;
        private Label label5;
        private TextBox txtProbDescription;
        private Label label6;
        private GroupBox grpImpact;
        private TextBox txtReput;
        private NumericUpDown numReput;
        private TextBox txtFin;
        private NumericUpDown numFin;
        private TextBox txtAvail;
        private NumericUpDown numAvail;
        private Label label10;
        private TextBox txtInteg;
        private Label label9;
        private NumericUpDown numInteg;
        private Label label8;
        private TextBox txtConf;
        private Label label7;
        private NumericUpDown numConf;
        private Label label11;
        private TextBox txtVulnValue;
        private TextBox txtThreatValue;
        private Label label12;
        private ComboBox lstMethod;
        private Label label13;
        private TextBox txtRiskLevel;
        private Label label14;
        private TextBox txtDescription;
        private Label label15;
        private TextBox txtName;
        private Button btnSave;
        private Button btnCancel;
        private Button btnPrint;
        private TextBox txtValue;
        private Label label16;
        private Label label17;
        private ListBox lstControls;
        private Button btnControls;
        private TextBox txtOveralImpact;
    }
}