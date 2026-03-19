namespace pryDiFiniSucursalVentas
{
    partial class frmSucursalVentas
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
            dgvVentas = new DataGridView();
            ColSucursal1 = new DataGridViewTextBoxColumn();
            colSucursal2 = new DataGridViewTextBoxColumn();
            colSucursal3 = new DataGridViewTextBoxColumn();
            colSucursal4 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Columns.AddRange(new DataGridViewColumn[] { ColSucursal1, colSucursal2, colSucursal3, colSucursal4 });
            dgvVentas.Location = new Point(136, 133);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.Size = new Size(439, 150);
            dgvVentas.TabIndex = 0;
            // 
            // ColSucursal1
            // 
            ColSucursal1.HeaderText = "Sucursal 1";
            ColSucursal1.Name = "ColSucursal1";
            // 
            // colSucursal2
            // 
            colSucursal2.HeaderText = "Sucursal 2";
            colSucursal2.Name = "colSucursal2";
            // 
            // colSucursal3
            // 
            colSucursal3.HeaderText = "Sucursal 3";
            colSucursal3.Name = "colSucursal3";
            // 
            // colSucursal4
            // 
            colSucursal4.HeaderText = "Sucursal 4";
            colSucursal4.Name = "colSucursal4";
            // 
            // frmSucursalVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvVentas);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "frmSucursalVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmSucursalVentas";
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvVentas;
        private DataGridViewTextBoxColumn ColSucursal1;
        private DataGridViewTextBoxColumn colSucursal2;
        private DataGridViewTextBoxColumn colSucursal3;
        private DataGridViewTextBoxColumn colSucursal4;
    }
}
