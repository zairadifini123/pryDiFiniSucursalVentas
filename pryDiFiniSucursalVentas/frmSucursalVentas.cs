namespace pryDiFiniSucursalVentas
{
    public partial class frmSucursalVentas : Form
    {
        public frmSucursalVentas()
        {
            InitializeComponent();
        }

        int[,] Ventas = new int[5, 4];

        private void dgvVentas_AllowUserToAddRowsChanged(object sender, EventArgs e)
        {
            dgvVentas.AllowUserToAddRows = false;
        }

        private void frmSucursalVentas_Load(object sender, EventArgs e)
        {
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.EditingControlShowing += dgvVentas_EditingControlShowing;
            dgvVentas.Rows.Add(5);

            dgvVentas.Rows[0].HeaderCell.Value = "Producto 1";
            dgvVentas.Rows[1].HeaderCell.Value = "Producto 2";
            dgvVentas.Rows[2].HeaderCell.Value = "Producto 3";
            dgvVentas.Rows[3].HeaderCell.Value = "Producto 4";
            dgvVentas.Rows[4].HeaderCell.Value = "Producto 5";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvVentas_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox txt)
            {
                txt.KeyPress += (s, ev) =>
                {
                    if (!char.IsDigit(ev.KeyChar) && !char.IsControl(ev.KeyChar))
                    {
                        ev.Handled = true;
                    }

                    if (int.TryParse(txt.Text + ev.KeyChar, out int valor))
                    {
                        if (valor > 100)
                        {
                            ev.Handled = true;
                        }
                    }
                };
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            btnMostrar.Enabled = true;
            for (int i = 0; i < dgvVentas.Rows.Count; i++)
            {
                for (int j = 0; j < dgvVentas.Columns.Count; j++)
                {
                    if (dgvVentas.Rows[i].Cells[j].Value == null)
                    {
                        MessageBox.Show("Hay celdas vacías");
                        return;
                    }

                    int valor = Convert.ToInt32(dgvVentas.Rows[i].Cells[j].Value);

                    if (valor < 0 || valor > 100)
                    {
                        MessageBox.Show("Error");
                        return;
                    }

                    Ventas[i, j] = valor;
                }
            }

            MessageBox.Show("Datos guardados");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            lblVendidoPorSucursal.Visible = true;
            lstVendidoPorSucursal.Visible = true;
            lblVendidoPorProducto.Visible = true;
            lstVendidoPorProducto.Visible = true;
            lblResultadoSucursalMayor.Visible = true;
            lblProductoMasVendido.Visible = true;
            lblResultadoProductoMasVendido.Visible = true; 
            lblSucursalMayor.Visible = true; 
            int col1 = 0, col2 = 0, col3 = 0, col4 = 0;

            for (int i = 0; i < 5; i++)
            {
                col1 += Ventas[i, 0];
                col2 += Ventas[i, 1];
                col3 += Ventas[i, 2];
                col4 += Ventas[i, 3];
            }
            lstVendidoPorSucursal.Items.Add("Total vendido en la sucursal 1: " + col1);
            lstVendidoPorSucursal.Items.Add("Total vendido en la sucursal 2: " + col2);
            lstVendidoPorSucursal.Items.Add("Total vendido en la sucursal 3: " + col3);
            lstVendidoPorSucursal.Items.Add("Total vendido en la sucursal 4: " + col4);

            int fila1 = 0, fila2 = 0, fila3 = 0, fila4 = 0, fila5 = 0;

            for (int j = 0; j < 4; j++)
            {
                fila1 += Ventas[0, j];
                fila2 += Ventas[1, j];
                fila3 += Ventas[2, j];
                fila4 += Ventas[3, j];
                fila5 += Ventas[4, j];
            }

            lstVendidoPorProducto.Items.Add("Total vendido en el producto 1: " + fila1);
            lstVendidoPorProducto.Items.Add("Total vendido en el producto 2: " + fila2);
            lstVendidoPorProducto.Items.Add("Total vendido en el producto 3: " + fila3);
            lstVendidoPorProducto.Items.Add("Total vendido en el producto 4: " + fila4);
            lstVendidoPorProducto.Items.Add("Total vendido en el producto 5: " + fila5);


            int CantidadSucursalMayor = 0;
            int SucursalMayor = 0;

            for (int j = 0; j < 4; j++) 
            {
                int Total = 0;

                for (int i = 0; i < 5; i++) 
                {
                    Total += Ventas[i, j];
                }

                if (Total > CantidadSucursalMayor)
                {
                    CantidadSucursalMayor = Total;
                    SucursalMayor = j;
                }
            }

            lblResultadoSucursalMayor.Text = "La sucursal con mayores ventas es: "
            + (SucursalMayor + 1) + " con " + CantidadSucursalMayor + " de ventas.";

            int CantidadProductoMayor = 0;
            int ProductoMayor = 0;

            for (int i = 0; i < 5; i++)
            {
                int TotalProducto = 0;

                for (int j = 0; j < 4; j++)
                {
                    TotalProducto += Ventas[i, j];
                }

                if (TotalProducto > CantidadProductoMayor)
                {
                    CantidadProductoMayor = TotalProducto;
                    ProductoMayor = i;
                }
            }

            lblResultadoProductoMasVendido.Text = "El producto con mayores ventas es: "
            + (ProductoMayor + 1) + " con " + CantidadProductoMayor + " de ventas.";

        }
    }
}