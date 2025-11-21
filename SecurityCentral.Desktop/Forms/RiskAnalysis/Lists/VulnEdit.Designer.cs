namespace SecurityCentral.Desktop.Forms.RiskAnalysis.Lists
{
    partial class VulnEdit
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
            lstTypes = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            label2 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            txtDescription = new TextBox();
            txtCode = new TextBox();
            txtName = new TextBox();
            SuspendLayout();
            // 
            // lstTypes
            // 
            lstTypes.FormattingEnabled = true;
            lstTypes.Location = new Point(12, 26);
            lstTypes.Name = "lstTypes";
            lstTypes.Size = new Size(730, 27);
            lstTypes.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(548, 245);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 40);
            btnSave.TabIndex = 50;
            btnSave.Text = "Uložit";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(648, 245);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 40);
            btnCancel.TabIndex = 60;
            btnCancel.Text = "Zrušit";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 140);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(54, 19);
            label2.TabIndex = 58;
            label2.Text = "Popis";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 8);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(36, 19);
            label4.TabIndex = 59;
            label4.Text = "Typ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 52);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(36, 19);
            label3.TabIndex = 60;
            label3.Text = "Kód";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 96);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(54, 19);
            label1.TabIndex = 61;
            label1.Text = "Název";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(12, 158);
            txtDescription.Margin = new Padding(4, 3, 4, 3);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(730, 81);
            txtDescription.TabIndex = 40;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(12, 70);
            txtCode.Margin = new Padding(4, 3, 4, 3);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(730, 26);
            txtCode.TabIndex = 20;
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 114);
            txtName.Margin = new Padding(4, 3, 4, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(730, 26);
            txtName.TabIndex = 30;
            // 
            // VulnEdit
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 296);
            Controls.Add(lstTypes);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(txtDescription);
            Controls.Add(txtCode);
            Controls.Add(txtName);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "VulnEdit";
            Text = "Úprava zranitelnosti";
            Load += VulnEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox lstTypes;
        private Button btnSave;
        private Button btnCancel;
        private Label label2;
        private Label label4;
        private Label label3;
        private Label label1;
        private TextBox txtDescription;
        private TextBox txtCode;
        private TextBox txtName;
    }
}