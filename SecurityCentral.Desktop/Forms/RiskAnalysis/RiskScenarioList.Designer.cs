namespace SecurityCentral.Desktop.Forms.RiskAnalysis
{
    partial class RiskScenarioList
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
            btnDelete = new Button();
            btnNew = new Button();
            btnEdit = new Button();
            lstItems = new ListBox();
            lblHeader = new Label();
            btnTableReport = new Button();
            SuspendLayout();
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1311, 128);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(108, 38);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Smazat";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(12, 12);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(166, 38);
            btnNew.TabIndex = 11;
            btnNew.Text = "Nová položka";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(1311, 84);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(108, 38);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "Upravit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // lstItems
            // 
            lstItems.FormattingEnabled = true;
            lstItems.ItemHeight = 19;
            lstItems.Location = new Point(12, 84);
            lstItems.Name = "lstItems";
            lstItems.Size = new Size(1293, 593);
            lstItems.TabIndex = 9;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(15, 58);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(0, 19);
            lblHeader.TabIndex = 8;
            // 
            // btnTableReport
            // 
            btnTableReport.Location = new Point(184, 12);
            btnTableReport.Name = "btnTableReport";
            btnTableReport.Size = new Size(166, 38);
            btnTableReport.TabIndex = 11;
            btnTableReport.Text = "Report - tabulka";
            btnTableReport.UseVisualStyleBackColor = true;
            btnTableReport.Click += btnTableReport_Click;
            // 
            // RiskScenarioList
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1431, 686);
            Controls.Add(btnDelete);
            Controls.Add(btnTableReport);
            Controls.Add(btnNew);
            Controls.Add(btnEdit);
            Controls.Add(lstItems);
            Controls.Add(lblHeader);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "RiskScenarioList";
            Text = "Rizikové scénáře";
            Load += RiskScenarioList_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDelete;
        private Button btnNew;
        private Button btnEdit;
        private ListBox lstItems;
        private Label lblHeader;
        private Button btnTableReport;
    }
}