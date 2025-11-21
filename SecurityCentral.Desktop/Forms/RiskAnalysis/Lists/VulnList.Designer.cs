namespace SecurityCentral.Desktop.Forms.RiskAnalysis.Lists
{
    partial class VulnList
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
            lstTypes = new ComboBox();
            btnDelete = new Button();
            btnNew = new Button();
            btnEdit = new Button();
            lstItems = new ListBox();
            lblHeader = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(255, 20);
            label1.Name = "label1";
            label1.Size = new Size(45, 19);
            label1.TabIndex = 23;
            label1.Text = "Typ:";
            // 
            // lstTypes
            // 
            lstTypes.FormattingEnabled = true;
            lstTypes.Location = new Point(306, 17);
            lstTypes.Name = "lstTypes";
            lstTypes.Size = new Size(431, 27);
            lstTypes.TabIndex = 22;
            lstTypes.SelectedIndexChanged += lstTypes_SelectedIndexChanged;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(743, 135);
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
            btnEdit.Location = new Point(743, 91);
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
            lstItems.Location = new Point(12, 91);
            lstItems.Name = "lstItems";
            lstItems.Size = new Size(725, 346);
            lstItems.TabIndex = 18;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(15, 65);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(0, 19);
            lblHeader.TabIndex = 17;
            // 
            // VulnList
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(861, 446);
            Controls.Add(label1);
            Controls.Add(lstTypes);
            Controls.Add(btnDelete);
            Controls.Add(btnNew);
            Controls.Add(btnEdit);
            Controls.Add(lstItems);
            Controls.Add(lblHeader);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "VulnList";
            Text = "Seznam zranitelností";
            Load += VulnList_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox lstTypes;
        private Button btnDelete;
        private Button btnNew;
        private Button btnEdit;
        private ListBox lstItems;
        private Label lblHeader;
    }
}