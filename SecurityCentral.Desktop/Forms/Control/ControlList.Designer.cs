namespace SecurityCentral.Desktop.Forms.Control
{
    partial class ControlList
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
            lstGroups = new ComboBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(743, 131);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(108, 38);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Smazat";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(12, 6);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(166, 38);
            btnNew.TabIndex = 6;
            btnNew.Text = "Nová položka";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(743, 87);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(108, 38);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "Upravit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // lstItems
            // 
            lstItems.FormattingEnabled = true;
            lstItems.ItemHeight = 19;
            lstItems.Location = new Point(12, 87);
            lstItems.Name = "lstItems";
            lstItems.Size = new Size(725, 346);
            lstItems.TabIndex = 4;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(15, 61);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(0, 19);
            lblHeader.TabIndex = 3;
            // 
            // lstGroups
            // 
            lstGroups.FormattingEnabled = true;
            lstGroups.Location = new Point(306, 13);
            lstGroups.Name = "lstGroups";
            lstGroups.Size = new Size(431, 27);
            lstGroups.TabIndex = 8;
            lstGroups.SelectedIndexChanged += lstGroups_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(219, 16);
            label1.Name = "label1";
            label1.Size = new Size(81, 19);
            label1.TabIndex = 9;
            label1.Text = "Skupina:";
            // 
            // ControlList
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 445);
            Controls.Add(label1);
            Controls.Add(lstGroups);
            Controls.Add(btnDelete);
            Controls.Add(btnNew);
            Controls.Add(btnEdit);
            Controls.Add(lstItems);
            Controls.Add(lblHeader);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            Margin = new Padding(4);
            Name = "ControlList";
            Text = "Seznam opatření";
            Load += Form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDelete;
        private Button btnNew;
        private Button btnEdit;
        private ListBox lstItems;
        private Label lblHeader;
        private ComboBox lstGroups;
        private Label label1;
    }
}