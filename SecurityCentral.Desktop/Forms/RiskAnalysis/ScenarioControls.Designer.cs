namespace SecurityCentral.Desktop.Forms.RiskAnalysis
{
    partial class ScenarioControls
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
            txtRiskScenarioId = new TextBox();
            txtRiskScenarioName = new TextBox();
            label2 = new Label();
            lstControls = new ListBox();
            label3 = new Label();
            lstSelectedControls = new ListBox();
            label4 = new Label();
            txtNote = new TextBox();
            btnSaveNote = new Button();
            btnAdd = new Button();
            btnRemove = new Button();
            txtFilter = new TextBox();
            label5 = new Label();
            btnRemoveFilter = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(144, 19);
            label1.TabIndex = 0;
            label1.Text = "Rizikový scénář";
            // 
            // txtRiskScenarioId
            // 
            txtRiskScenarioId.Location = new Point(162, 6);
            txtRiskScenarioId.Name = "txtRiskScenarioId";
            txtRiskScenarioId.ReadOnly = true;
            txtRiskScenarioId.Size = new Size(77, 26);
            txtRiskScenarioId.TabIndex = 1;
            // 
            // txtRiskScenarioName
            // 
            txtRiskScenarioName.Location = new Point(245, 6);
            txtRiskScenarioName.Name = "txtRiskScenarioName";
            txtRiskScenarioName.ReadOnly = true;
            txtRiskScenarioName.Size = new Size(566, 26);
            txtRiskScenarioName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 57);
            label2.Name = "label2";
            label2.Size = new Size(162, 19);
            label2.TabIndex = 0;
            label2.Text = "Dostupná opatření";
            // 
            // lstControls
            // 
            lstControls.FormattingEnabled = true;
            lstControls.ItemHeight = 19;
            lstControls.Location = new Point(12, 117);
            lstControls.Name = "lstControls";
            lstControls.Size = new Size(461, 346);
            lstControls.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(579, 92);
            label3.Name = "label3";
            label3.Size = new Size(153, 19);
            label3.TabIndex = 0;
            label3.Text = "Vybraná opatření";
            // 
            // lstSelectedControls
            // 
            lstSelectedControls.FormattingEnabled = true;
            lstSelectedControls.ItemHeight = 19;
            lstSelectedControls.Location = new Point(579, 117);
            lstSelectedControls.Name = "lstSelectedControls";
            lstSelectedControls.Size = new Size(461, 194);
            lstSelectedControls.TabIndex = 2;
            lstSelectedControls.SelectedIndexChanged += lstSelectedControls_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(579, 327);
            label4.Name = "label4";
            label4.Size = new Size(81, 19);
            label4.TabIndex = 0;
            label4.Text = "Poznámka";
            // 
            // txtNote
            // 
            txtNote.Location = new Point(579, 349);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.ScrollBars = ScrollBars.Both;
            txtNote.Size = new Size(461, 69);
            txtNote.TabIndex = 3;
            // 
            // btnSaveNote
            // 
            btnSaveNote.Location = new Point(866, 431);
            btnSaveNote.Name = "btnSaveNote";
            btnSaveNote.Size = new Size(174, 32);
            btnSaveNote.TabIndex = 4;
            btnSaveNote.Text = "Uložit komentář";
            btnSaveNote.UseVisualStyleBackColor = true;
            btnSaveNote.Click += btnSaveNote_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(479, 117);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 31);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "-->";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(479, 154);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 31);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "<--";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(72, 85);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(369, 26);
            txtFilter.TabIndex = 6;
            txtFilter.TextChanged += txtFilter_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 88);
            label5.Name = "label5";
            label5.Size = new Size(54, 19);
            label5.TabIndex = 0;
            label5.Text = "Filtr";
            // 
            // btnRemoveFilter
            // 
            btnRemoveFilter.Location = new Point(447, 85);
            btnRemoveFilter.Name = "btnRemoveFilter";
            btnRemoveFilter.Size = new Size(26, 26);
            btnRemoveFilter.TabIndex = 7;
            btnRemoveFilter.Text = "X";
            btnRemoveFilter.UseVisualStyleBackColor = true;
            btnRemoveFilter.Click += btnRemoveFilter_Click;
            // 
            // ScenarioControls
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 472);
            Controls.Add(btnRemoveFilter);
            Controls.Add(txtFilter);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(btnSaveNote);
            Controls.Add(txtNote);
            Controls.Add(lstSelectedControls);
            Controls.Add(lstControls);
            Controls.Add(txtRiskScenarioName);
            Controls.Add(txtRiskScenarioId);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            Margin = new Padding(4);
            Name = "ScenarioControls";
            Text = "ScenarioControls";
            Load += ScenarioControls_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtRiskScenarioId;
        private TextBox txtRiskScenarioName;
        private Label label2;
        private ListBox lstControls;
        private Label label3;
        private ListBox lstSelectedControls;
        private Label label4;
        private TextBox txtNote;
        private Button btnSaveNote;
        private Button btnAdd;
        private Button btnRemove;
        private TextBox txtFilter;
        private Label label5;
        private Button btnRemoveFilter;
    }
}