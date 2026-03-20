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
            lblTitulo = new Label();
            btnCargar = new Button();
            btnSalir = new Button();
            btnMostrar = new Button();
            lstVendidoPorSucursal = new ListBox();
            lblVendidoPorSucursal = new Label();
            lblVendidoPorProducto = new Label();
            lstVendidoPorProducto = new ListBox();
            lblSucursalMayor = new Label();
            lblResultadoSucursalMayor = new Label();
            lblProductoMasVendido = new Label();
            lblResultadoProductoMasVendido = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Columns.AddRange(new DataGridViewColumn[] { ColSucursal1, colSucursal2, colSucursal3, colSucursal4 });
            dgvVentas.Location = new Point(12, 61);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.Size = new Size(444, 150);
            dgvVentas.TabIndex = 0;
            dgvVentas.EditingControlShowing += dgvVentas_EditingControlShowing;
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
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(88, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(283, 25);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Control de ventas por sucursal";
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(372, 231);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(84, 23);
            btnCargar.TabIndex = 2;
            btnCargar.Text = "Cargar";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(12, 231);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(140, 23);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnMostrar
            // 
            btnMostrar.Enabled = false;
            btnMostrar.Location = new Point(283, 231);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(83, 23);
            btnMostrar.TabIndex = 4;
            btnMostrar.Text = "Mostrar";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // lstVendidoPorSucursal
            // 
            lstVendidoPorSucursal.FormattingEnabled = true;
            lstVendidoPorSucursal.Location = new Point(12, 314);
            lstVendidoPorSucursal.Name = "lstVendidoPorSucursal";
            lstVendidoPorSucursal.Size = new Size(201, 79);
            lstVendidoPorSucursal.TabIndex = 5;
            lstVendidoPorSucursal.Visible = false;
            // 
            // lblVendidoPorSucursal
            // 
            lblVendidoPorSucursal.AutoSize = true;
            lblVendidoPorSucursal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVendidoPorSucursal.Location = new Point(12, 282);
            lblVendidoPorSucursal.Name = "lblVendidoPorSucursal";
            lblVendidoPorSucursal.Size = new Size(201, 21);
            lblVendidoPorSucursal.TabIndex = 6;
            lblVendidoPorSucursal.Text = "Total vendido por sucursal";
            lblVendidoPorSucursal.Visible = false;
            // 
            // lblVendidoPorProducto
            // 
            lblVendidoPorProducto.AutoSize = true;
            lblVendidoPorProducto.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVendidoPorProducto.Location = new Point(255, 282);
            lblVendidoPorProducto.Name = "lblVendidoPorProducto";
            lblVendidoPorProducto.Size = new Size(212, 21);
            lblVendidoPorProducto.TabIndex = 7;
            lblVendidoPorProducto.Text = "Total vendido por producto";
            lblVendidoPorProducto.Visible = false;
            // 
            // lstVendidoPorProducto
            // 
            lstVendidoPorProducto.FormattingEnabled = true;
            lstVendidoPorProducto.Location = new Point(255, 314);
            lstVendidoPorProducto.Name = "lstVendidoPorProducto";
            lstVendidoPorProducto.Size = new Size(201, 79);
            lstVendidoPorProducto.TabIndex = 8;
            lstVendidoPorProducto.Visible = false;
            // 
            // lblSucursalMayor
            // 
            lblSucursalMayor.AutoSize = true;
            lblSucursalMayor.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSucursalMayor.Location = new Point(12, 413);
            lblSucursalMayor.Name = "lblSucursalMayor";
            lblSucursalMayor.Size = new Size(233, 21);
            lblSucursalMayor.TabIndex = 9;
            lblSucursalMayor.Text = "Sucursal con mayor venta total";
            lblSucursalMayor.Visible = false;
            // 
            // lblResultadoSucursalMayor
            // 
            lblResultadoSucursalMayor.AutoSize = true;
            lblResultadoSucursalMayor.Location = new Point(12, 451);
            lblResultadoSucursalMayor.Name = "lblResultadoSucursalMayor";
            lblResultadoSucursalMayor.Size = new Size(150, 15);
            lblResultadoSucursalMayor.TabIndex = 10;
            lblResultadoSucursalMayor.Text = "lblResultadoSucursalMayor";
            lblResultadoSucursalMayor.Visible = false;
            // 
            // lblProductoMasVendido
            // 
            lblProductoMasVendido.AutoSize = true;
            lblProductoMasVendido.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductoMasVendido.Location = new Point(12, 484);
            lblProductoMasVendido.Name = "lblProductoMasVendido";
            lblProductoMasVendido.Size = new Size(175, 21);
            lblProductoMasVendido.TabIndex = 11;
            lblProductoMasVendido.Text = "Producto mas vendido";
            lblProductoMasVendido.Visible = false;
            // 
            // lblResultadoProductoMasVendido
            // 
            lblResultadoProductoMasVendido.AutoSize = true;
            lblResultadoProductoMasVendido.Location = new Point(12, 524);
            lblResultadoProductoMasVendido.Name = "lblResultadoProductoMasVendido";
            lblResultadoProductoMasVendido.Size = new Size(186, 15);
            lblResultadoProductoMasVendido.TabIndex = 12;
            lblResultadoProductoMasVendido.Text = "lblResultadoProductoMasVendido";
            lblResultadoProductoMasVendido.Visible = false;
            // 
            // frmSucursalVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(467, 660);
            Controls.Add(lblResultadoProductoMasVendido);
            Controls.Add(lblProductoMasVendido);
            Controls.Add(lblResultadoSucursalMayor);
            Controls.Add(lblSucursalMayor);
            Controls.Add(lstVendidoPorProducto);
            Controls.Add(lblVendidoPorProducto);
            Controls.Add(lblVendidoPorSucursal);
            Controls.Add(lstVendidoPorSucursal);
            Controls.Add(btnMostrar);
            Controls.Add(btnSalir);
            Controls.Add(btnCargar);
            Controls.Add(lblTitulo);
            Controls.Add(dgvVentas);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "frmSucursalVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmSucursalVentas";
            Load += frmSucursalVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvVentas;
        private DataGridViewTextBoxColumn ColSucursal1;
        private DataGridViewTextBoxColumn colSucursal2;
        private DataGridViewTextBoxColumn colSucursal3;
        private DataGridViewTextBoxColumn colSucursal4;
        private Label lblTitulo;
        private Button btnCargar;
        private Button btnSalir;
        private Button btnMostrar;
        private ListBox lstVendidoPorSucursal;
        private Label lblVendidoPorSucursal;
        private Label lblVendidoPorProducto;
        private ListBox lstVendidoPorProducto;
        private Label lblSucursalMayor;
        private Label lblResultadoSucursalMayor;
        private Label lblProductoMasVendido;
        private Label lblResultadoProductoMasVendido;
    }
}
