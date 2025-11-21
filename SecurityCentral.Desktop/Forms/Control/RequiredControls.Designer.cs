namespace SecurityCentral.Desktop.Forms.Control
{
    partial class RequiredControls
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
            lstControls = new ListBox();
            btnRemoveFilter = new Button();
            txtFilter = new TextBox();
            label5 = new Label();
            label2 = new Label();
            lstScenarios = new ListBox();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtControlGroup = new TextBox();
            txtControlDescription = new TextBox();
            label6 = new Label();
            label7 = new Label();
            txtScenarioComment = new TextBox();
            btnReportAll = new Button();
            ReportOne = new Button();
            btnReportDetail = new Button();
            txtControl = new TextBox();
            SuspendLayout();
            // 
            // lstControls
            // 
            lstControls.FormattingEnabled = true;
            lstControls.ItemHeight = 19;
            lstControls.Location = new Point(8, 144);
            lstControls.Name = "lstControls";
            lstControls.Size = new Size(613, 479);
            lstControls.TabIndex = 3;
            lstControls.SelectedIndexChanged += lstControls_SelectedIndexChanged;
            // 
            // btnRemoveFilter
            // 
            btnRemoveFilter.Location = new Point(595, 112);
            btnRemoveFilter.Name = "btnRemoveFilter";
            btnRemoveFilter.Size = new Size(26, 26);
            btnRemoveFilter.TabIndex = 11;
            btnRemoveFilter.Text = "X";
            btnRemoveFilter.UseVisualStyleBackColor = true;
            btnRemoveFilter.Click += btnRemoveFilter_Click;
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(68, 112);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(521, 26);
            txtFilter.TabIndex = 10;
            txtFilter.TextChanged += txtFilter_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 115);
            label5.Name = "label5";
            label5.Size = new Size(54, 19);
            label5.TabIndex = 8;
            label5.Text = "Filtr";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 84);
            label2.Name = "label2";
            label2.Size = new Size(180, 19);
            label2.TabIndex = 9;
            label2.Text = "Požadovaná opatření";
            // 
            // lstScenarios
            // 
            lstScenarios.FormattingEnabled = true;
            lstScenarios.ItemHeight = 19;
            lstScenarios.Location = new Point(642, 333);
            lstScenarios.Name = "lstScenarios";
            lstScenarios.Size = new Size(565, 156);
            lstScenarios.TabIndex = 3;
            lstScenarios.SelectedIndexChanged += lstScenarios_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(642, 84);
            label1.Name = "label1";
            label1.Size = new Size(153, 19);
            label1.TabIndex = 9;
            label1.Text = "Vybrané opatření";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(642, 188);
            label3.Name = "label3";
            label3.Size = new Size(54, 19);
            label3.TabIndex = 9;
            label3.Text = "Popis";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(642, 155);
            label4.Name = "label4";
            label4.Size = new Size(72, 19);
            label4.TabIndex = 9;
            label4.Text = "Skupina";
            // 
            // txtControlGroup
            // 
            txtControlGroup.Location = new Point(720, 152);
            txtControlGroup.Name = "txtControlGroup";
            txtControlGroup.ReadOnly = true;
            txtControlGroup.Size = new Size(487, 26);
            txtControlGroup.TabIndex = 12;
            // 
            // txtControlDescription
            // 
            txtControlDescription.Location = new Point(642, 210);
            txtControlDescription.Multiline = true;
            txtControlDescription.Name = "txtControlDescription";
            txtControlDescription.ReadOnly = true;
            txtControlDescription.Size = new Size(566, 79);
            txtControlDescription.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(642, 311);
            label6.Name = "label6";
            label6.Size = new Size(153, 19);
            label6.TabIndex = 9;
            label6.Text = "Rizikové scénáře";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(642, 502);
            label7.Name = "label7";
            label7.Size = new Size(81, 19);
            label7.TabIndex = 9;
            label7.Text = "Komentář";
            // 
            // txtScenarioComment
            // 
            txtScenarioComment.Location = new Point(642, 524);
            txtScenarioComment.Multiline = true;
            txtScenarioComment.Name = "txtScenarioComment";
            txtScenarioComment.ReadOnly = true;
            txtScenarioComment.Size = new Size(565, 98);
            txtScenarioComment.TabIndex = 12;
            // 
            // btnReportAll
            // 
            btnReportAll.Location = new Point(410, 12);
            btnReportAll.Name = "btnReportAll";
            btnReportAll.Size = new Size(211, 38);
            btnReportAll.TabIndex = 13;
            btnReportAll.Text = "Report - souhrn všech";
            btnReportAll.UseVisualStyleBackColor = true;
            btnReportAll.Click += btnReportAll_Click;
            // 
            // ReportOne
            // 
            ReportOne.Location = new Point(877, 12);
            ReportOne.Name = "ReportOne";
            ReportOne.Size = new Size(162, 38);
            ReportOne.TabIndex = 13;
            ReportOne.Text = "Report - souhrn";
            ReportOne.UseVisualStyleBackColor = true;
            // 
            // btnReportDetail
            // 
            btnReportDetail.Location = new Point(1045, 12);
            btnReportDetail.Name = "btnReportDetail";
            btnReportDetail.Size = new Size(162, 38);
            btnReportDetail.TabIndex = 13;
            btnReportDetail.Text = "Report - detail";
            btnReportDetail.UseVisualStyleBackColor = true;
            // 
            // txtControl
            // 
            txtControl.Location = new Point(642, 112);
            txtControl.Name = "txtControl";
            txtControl.ReadOnly = true;
            txtControl.Size = new Size(566, 26);
            txtControl.TabIndex = 12;
            // 
            // RequiredControls
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 634);
            Controls.Add(btnReportDetail);
            Controls.Add(ReportOne);
            Controls.Add(btnReportAll);
            Controls.Add(txtScenarioComment);
            Controls.Add(txtControlDescription);
            Controls.Add(txtControl);
            Controls.Add(txtControlGroup);
            Controls.Add(btnRemoveFilter);
            Controls.Add(txtFilter);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(lstScenarios);
            Controls.Add(lstControls);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MinimizeBox = false;
            Name = "RequiredControls";
            Text = "RequiredControls";
            Load += RequiredControls_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstControls;
        private Button btnRemoveFilter;
        private TextBox txtFilter;
        private Label label5;
        private Label label2;
        private ListBox lstScenarios;
        private Label label1;
        private Label label3;
        private Label label4;
        private TextBox txtControlGroup;
        private TextBox txtControlDescription;
        private Label label6;
        private Label label7;
        private TextBox txtScenarioComment;
        private Button btnReportAll;
        private Button ReportOne;
        private Button btnReportDetail;
        private TextBox txtControl;
    }
}