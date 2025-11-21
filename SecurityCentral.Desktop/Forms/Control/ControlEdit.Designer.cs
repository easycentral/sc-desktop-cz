namespace SecurityCentral.Desktop.Forms.Control
{
    partial class ControlEdit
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
            btnSave = new Button();
            btnCancel = new Button();
            label2 = new Label();
            label1 = new Label();
            txtDescription = new TextBox();
            txtName = new TextBox();
            txtCode = new TextBox();
            label3 = new Label();
            label4 = new Label();
            lstGroups = new ComboBox();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Location = new Point(549, 246);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 40);
            btnSave.TabIndex = 45;
            btnSave.Text = "Uložit";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(649, 246);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 40);
            btnCancel.TabIndex = 46;
            btnCancel.Text = "Zrušit";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 141);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 41;
            label2.Text = "Popis";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 97);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 42;
            label1.Text = "Název";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(13, 159);
            txtDescription.Margin = new Padding(4, 3, 4, 3);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(730, 81);
            txtDescription.TabIndex = 44;
            // 
            // txtName
            // 
            txtName.Location = new Point(13, 115);
            txtName.Margin = new Padding(4, 3, 4, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(730, 23);
            txtName.TabIndex = 43;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(13, 71);
            txtCode.Margin = new Padding(4, 3, 4, 3);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(730, 23);
            txtCode.TabIndex = 43;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 53);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 42;
            label3.Text = "Kód";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 9);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 42;
            label4.Text = "Skupina";
            // 
            // lstGroups
            // 
            lstGroups.FormattingEnabled = true;
            lstGroups.Location = new Point(13, 27);
            lstGroups.Name = "lstGroups";
            lstGroups.Size = new Size(730, 23);
            lstGroups.TabIndex = 47;
            lstGroups.SelectedIndexChanged += lstGroups_SelectedIndexChanged;
            // 
            // ControlEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 298);
            Controls.Add(lstGroups);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(txtDescription);
            Controls.Add(txtCode);
            Controls.Add(txtName);
            Name = "ControlEdit";
            Text = "ControlEdit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private Button btnCancel;
        private Label label2;
        private Label label1;
        private TextBox txtDescription;
        private TextBox txtName;
        private TextBox txtCode;
        private Label label3;
        private Label label4;
        private ComboBox lstGroups;
    }
}