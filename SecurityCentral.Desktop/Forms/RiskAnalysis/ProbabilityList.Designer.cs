namespace SecurityCentral.Desktop.Forms.RiskAnalysis
{
    partial class ProbabilityList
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
            label1 = new Label();
            lstAssetGroups = new ComboBox();
            btnDelete = new Button();
            btnNew = new Button();
            btnEdit = new Button();
            lstItems = new ListBox();
            lblHeader = new Label();
            lstThreats = new ComboBox();
            label2 = new Label();
            lstVulns = new ComboBox();
            label3 = new Label();
            btnReport = new Button();
            btnDetailReport = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(255, 20);
            label1.Name = "label1";
            label1.Size = new Size(99, 19);
            label1.TabIndex = 23;
            label1.Text = "Typ aktiva";
            // 
            // lstAssetGroups
            // 
            lstAssetGroups.FormattingEnabled = true;
            lstAssetGroups.Location = new Point(372, 17);
            lstAssetGroups.Name = "lstAssetGroups";
            lstAssetGroups.Size = new Size(276, 27);
            lstAssetGroups.TabIndex = 22;
            lstAssetGroups.SelectedIndexChanged += lstAssetGroups_SelectedIndexChanged;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(928, 197);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(108, 38);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "Smazat";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(12, 10);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(166, 38);
            btnNew.TabIndex = 20;
            btnNew.Text = "Nová položka";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(928, 153);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(108, 38);
            btnEdit.TabIndex = 21;
            btnEdit.Text = "Upravit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // lstItems
            // 
            lstItems.FormattingEnabled = true;
            lstItems.ItemHeight = 19;
            lstItems.Location = new Point(12, 153);
            lstItems.Name = "lstItems";
            lstItems.Size = new Size(910, 346);
            lstItems.TabIndex = 18;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(15, 127);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(0, 19);
            lblHeader.TabIndex = 17;
            // 
            // lstThreats
            // 
            lstThreats.FormattingEnabled = true;
            lstThreats.Location = new Point(372, 50);
            lstThreats.Name = "lstThreats";
            lstThreats.Size = new Size(276, 27);
            lstThreats.TabIndex = 22;
            lstThreats.SelectedIndexChanged += lstThreats_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(255, 53);
            label2.Name = "label2";
            label2.Size = new Size(63, 19);
            label2.TabIndex = 23;
            label2.Text = "Hrozba";
            // 
            // lstVulns
            // 
            lstVulns.FormattingEnabled = true;
            lstVulns.Location = new Point(372, 83);
            lstVulns.Name = "lstVulns";
            lstVulns.Size = new Size(276, 27);
            lstVulns.TabIndex = 22;
            lstVulns.SelectedIndexChanged += lstVulns_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(255, 86);
            label3.Name = "label3";
            label3.Size = new Size(117, 19);
            label3.TabIndex = 23;
            label3.Text = "Zranitelnost";
            // 
            // btnReport
            // 
            btnReport.Location = new Point(676, 10);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(106, 38);
            btnReport.TabIndex = 20;
            btnReport.Text = "Report";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // btnDetailReport
            // 
            btnDetailReport.Location = new Point(788, 10);
            btnDetailReport.Name = "btnDetailReport";
            btnDetailReport.Size = new Size(142, 38);
            btnDetailReport.TabIndex = 20;
            btnDetailReport.Text = "Detail report";
            btnDetailReport.UseVisualStyleBackColor = true;
            btnDetailReport.Click += btnDetailReport_Click;
            // 
            // ProbabilityList
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1042, 510);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lstVulns);
            Controls.Add(lstThreats);
            Controls.Add(lstAssetGroups);
            Controls.Add(btnDelete);
            Controls.Add(btnDetailReport);
            Controls.Add(btnReport);
            Controls.Add(btnNew);
            Controls.Add(btnEdit);
            Controls.Add(lstItems);
            Controls.Add(lblHeader);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "ProbabilityList";
            Text = "Seznam pravděpodobností";
            Load += ProbabilityList_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox lstAssetGroups;
        private Button btnDelete;
        private Button btnNew;
        private Button btnEdit;
        private ListBox lstItems;
        private Label lblHeader;
        private ComboBox lstThreats;
        private Label label2;
        private ComboBox lstVulns;
        private Label label3;
        private Button btnReport;
        private Button btnDetailReport;
    }
}