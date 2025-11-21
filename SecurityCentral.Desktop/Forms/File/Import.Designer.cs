namespace SecurityCentral.Desktop.Forms.File
{
    partial class Import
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
            lstImportType = new ComboBox();
            btnImport = new Button();
            txtData = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 19);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(108, 19);
            label1.TabIndex = 0;
            label1.Text = "Typ importu";
            // 
            // lstImportType
            // 
            lstImportType.FormattingEnabled = true;
            lstImportType.Location = new Point(130, 16);
            lstImportType.Name = "lstImportType";
            lstImportType.Size = new Size(423, 27);
            lstImportType.TabIndex = 1;
            // 
            // btnImport
            // 
            btnImport.Location = new Point(579, 8);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(154, 40);
            btnImport.TabIndex = 2;
            btnImport.Text = "Spustit import";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // txtData
            // 
            txtData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtData.Location = new Point(15, 94);
            txtData.Multiline = true;
            txtData.Name = "txtData";
            txtData.ScrollBars = ScrollBars.Both;
            txtData.Size = new Size(1191, 596);
            txtData.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 72);
            label2.Name = "label2";
            label2.Size = new Size(45, 19);
            label2.TabIndex = 4;
            label2.Text = "Data";
            // 
            // Import
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1218, 702);
            Controls.Add(label2);
            Controls.Add(txtData);
            Controls.Add(btnImport);
            Controls.Add(lstImportType);
            Controls.Add(label1);
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            Margin = new Padding(4);
            Name = "Import";
            Text = "Import";
            Load += Import_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox lstImportType;
        private Button btnImport;
        private TextBox txtData;
        private Label label2;
    }
}