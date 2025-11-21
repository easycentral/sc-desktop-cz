namespace SecurityCentral.Desktop.Forms.RiskAnalysis
{
    partial class ProbabilityEdit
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
            label2 = new Label();
            lstThreats = new ComboBox();
            lstVulns = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            numThreat = new NumericUpDown();
            numVulnerability = new NumericUpDown();
            label5 = new Label();
            numValue = new NumericUpDown();
            label6 = new Label();
            txtDescription = new TextBox();
            textBox1 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            lstAssetGroups = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numThreat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numVulnerability).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numValue).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(63, 19);
            label1.TabIndex = 0;
            label1.Text = "Hrozba";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 42);
            label2.Name = "label2";
            label2.Size = new Size(117, 19);
            label2.TabIndex = 1;
            label2.Text = "Zranitelnost";
            // 
            // lstThreats
            // 
            lstThreats.FormattingEnabled = true;
            lstThreats.Location = new Point(141, 6);
            lstThreats.Name = "lstThreats";
            lstThreats.Size = new Size(352, 27);
            lstThreats.TabIndex = 10;
            // 
            // lstVulns
            // 
            lstVulns.FormattingEnabled = true;
            lstVulns.Location = new Point(141, 39);
            lstVulns.Name = "lstVulns";
            lstVulns.Size = new Size(352, 27);
            lstVulns.TabIndex = 30;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(520, 9);
            label3.Name = "label3";
            label3.Size = new Size(72, 19);
            label3.TabIndex = 3;
            label3.Text = "Hodnota";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(520, 42);
            label4.Name = "label4";
            label4.Size = new Size(72, 19);
            label4.TabIndex = 3;
            label4.Text = "Hodnota";
            // 
            // numThreat
            // 
            numThreat.Location = new Point(598, 7);
            numThreat.Name = "numThreat";
            numThreat.Size = new Size(99, 26);
            numThreat.TabIndex = 20;
            // 
            // numVulnerability
            // 
            numVulnerability.Location = new Point(598, 40);
            numVulnerability.Name = "numVulnerability";
            numVulnerability.Size = new Size(99, 26);
            numVulnerability.TabIndex = 40;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(520, 92);
            label5.Name = "label5";
            label5.Size = new Size(63, 19);
            label5.TabIndex = 1;
            label5.Text = "Úroveň";
            // 
            // numValue
            // 
            numValue.Location = new Point(598, 90);
            numValue.Name = "numValue";
            numValue.Size = new Size(99, 26);
            numValue.TabIndex = 60;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 140);
            label6.Name = "label6";
            label6.Size = new Size(54, 19);
            label6.TabIndex = 1;
            label6.Text = "Popis";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(12, 162);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Both;
            txtDescription.Size = new Size(685, 109);
            txtDescription.TabIndex = 70;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 303);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Both;
            textBox1.Size = new Size(685, 109);
            textBox1.TabIndex = 80;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 281);
            label7.Name = "label7";
            label7.Size = new Size(81, 19);
            label7.TabIndex = 7;
            label7.Text = "Poznámka";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 92);
            label8.Name = "label8";
            label8.Size = new Size(126, 19);
            label8.TabIndex = 1;
            label8.Text = "Skupina aktiv";
            // 
            // lstAssetGroups
            // 
            lstAssetGroups.FormattingEnabled = true;
            lstAssetGroups.Location = new Point(141, 89);
            lstAssetGroups.Name = "lstAssetGroups";
            lstAssetGroups.Size = new Size(352, 27);
            lstAssetGroups.TabIndex = 50;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(503, 418);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 40);
            btnSave.TabIndex = 90;
            btnSave.Text = "Uložit";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(603, 418);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 40);
            btnCancel.TabIndex = 100;
            btnCancel.Text = "Zrušit";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ProbabilityEdit
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(708, 468);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(textBox1);
            Controls.Add(label7);
            Controls.Add(txtDescription);
            Controls.Add(numValue);
            Controls.Add(numVulnerability);
            Controls.Add(numThreat);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lstAssetGroups);
            Controls.Add(lstVulns);
            Controls.Add(lstThreats);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label8);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "ProbabilityEdit";
            Text = "Úprava pravděpodobnosti";
            ((System.ComponentModel.ISupportInitialize)numThreat).EndInit();
            ((System.ComponentModel.ISupportInitialize)numVulnerability).EndInit();
            ((System.ComponentModel.ISupportInitialize)numValue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox lstThreats;
        private ComboBox lstVulns;
        private Label label3;
        private Label label4;
        private NumericUpDown numThreat;
        private NumericUpDown numVulnerability;
        private Label label5;
        private NumericUpDown numValue;
        private Label label6;
        private TextBox txtDescription;
        private TextBox textBox1;
        private Label label7;
        private Label label8;
        private ComboBox lstAssetGroups;
        private Button btnSave;
        private Button btnCancel;
    }
}