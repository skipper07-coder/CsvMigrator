namespace CsvMigrator
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvPatients = new DataGridView();
            dgvTreatments = new DataGridView();
            btnIngest = new Button();
            btnExportInvalid = new Button();
            btnValidate = new Button();
            btnLoadTreatments = new Button();
            btnLoadPatients = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTreatments).BeginInit();
            SuspendLayout();
            // 
            // dgvPatients
            // 
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Location = new Point(2, 3);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.RowHeadersWidth = 51;
            dgvPatients.Size = new Size(426, 359);
            dgvPatients.TabIndex = 0;
            dgvPatients.CellContentClick += dataGridView1_CellContentClick;
            // 
            // dgvTreatments
            // 
            dgvTreatments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTreatments.Location = new Point(434, 3);
            dgvTreatments.Name = "dgvTreatments";
            dgvTreatments.RowHeadersWidth = 51;
            dgvTreatments.Size = new Size(394, 359);
            dgvTreatments.TabIndex = 1;
            // 
            // btnIngest
            // 
            btnIngest.Location = new Point(716, 413);
            btnIngest.Name = "btnIngest";
            btnIngest.Size = new Size(94, 29);
            btnIngest.TabIndex = 2;
            btnIngest.Text = "Ingest";
            btnIngest.UseVisualStyleBackColor = true;
            btnIngest.Click += btnIngest_Click;
            // 
            // btnExportInvalid
            // 
            btnExportInvalid.Location = new Point(560, 413);
            btnExportInvalid.Name = "btnExportInvalid";
            btnExportInvalid.Size = new Size(117, 29);
            btnExportInvalid.TabIndex = 3;
            btnExportInvalid.Text = "Export Invalid";
            btnExportInvalid.UseVisualStyleBackColor = true;
            btnExportInvalid.Click += btnExportInvalid_Click;
            // 
            // btnValidate
            // 
            btnValidate.Location = new Point(386, 413);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(99, 29);
            btnValidate.TabIndex = 4;
            btnValidate.Text = "Validate";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += btnValidate_Click;
            // 
            // btnLoadTreatments
            // 
            btnLoadTreatments.Location = new Point(203, 413);
            btnLoadTreatments.Name = "btnLoadTreatments";
            btnLoadTreatments.Size = new Size(132, 29);
            btnLoadTreatments.TabIndex = 5;
            btnLoadTreatments.Text = "Load Treatments";
            btnLoadTreatments.UseVisualStyleBackColor = true;
            btnLoadTreatments.Click += btnLoadTreatments_Click;
            // 
            // btnLoadPatients
            // 
            btnLoadPatients.Location = new Point(25, 413);
            btnLoadPatients.Name = "btnLoadPatients";
            btnLoadPatients.Size = new Size(115, 29);
            btnLoadPatients.TabIndex = 6;
            btnLoadPatients.Text = "Load Patients";
            btnLoadPatients.UseVisualStyleBackColor = true;
            btnLoadPatients.Click += btnLoadPatients_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 450);
            Controls.Add(btnLoadPatients);
            Controls.Add(btnLoadTreatments);
            Controls.Add(btnValidate);
            Controls.Add(btnExportInvalid);
            Controls.Add(btnIngest);
            Controls.Add(dgvTreatments);
            Controls.Add(dgvPatients);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTreatments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvPatients;
        private DataGridView dgvTreatments;
        private Button btnIngest;
        private Button btnExportInvalid;
        private Button btnValidate;
        private Button btnLoadTreatments;
        private Button btnLoadPatients;
    }
}
