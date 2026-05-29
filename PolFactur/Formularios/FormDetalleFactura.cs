using System;
using System.Data;
using System.Windows.Forms;
using PolFactur.BD;
using PolFactur.Clases;

namespace PolFactur.Formularios
{
    public partial class FormDetalleFactura : Form
    {
        private int idFactura;

        public FormDetalleFactura(int idFacturaRecibido)
        {
            InitializeComponent();
            idFactura = idFacturaRecibido;
        }

        private void FormDetalleFactura_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            CargarDetalleFactura();
        }

        private void CargarDetalleFactura()
        {
            FacturaBD facturaBD = new FacturaBD();
            Factura factura = facturaBD.ObtenerFacturaPorId(idFactura);

            if (factura == null)
            {
                MessageBox.Show("No se encontró la factura.");
                this.Close();
                return;
            }

            lblNumero.Text = factura.NumeroFactura;
            lblFecha.Text = factura.Fecha.ToString("dd/MM/yyyy");
            lblTotal.Text = factura.Total.ToString("0.00") + " €";

            ClienteBD clienteBD = new ClienteBD();
            var clientes = clienteBD.ObtenerClientes();
            var cliente = clientes.Find(c => c.IdCliente == factura.IdCliente);

            if (cliente != null)
                lblCliente.Text = cliente.Nombre + " " + cliente.Apellidos;
            else
                lblCliente.Text = "Cliente no encontrado";

            DataTable dt = facturaBD.ObtenerLineasFactura(idFactura);
            dgvLineas.DataSource = dt;
            dgvLineas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            FormVerFactura visor = new FormVerFactura(idFactura);
            visor.ShowDialog();
        }
    }
}