namespace pryDiFiniSucursalVentas
{
    public partial class frmSucursalVentas : Form
    {
        public frmSucursalVentas()
        {
            InitializeComponent();
        }

        private void dgvVentas_AllowUserToAddRowsChanged(object sender, EventArgs e)
        {
            dgvVentas.AllowUserToAddRows = true;
        }
    }
}
