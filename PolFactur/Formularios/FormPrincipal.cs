using PolFactur.BD;
using PolFactur.Clases;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PolFactur.Formularios
{
    public partial class FormPrincipal : Form
    {
        private string usuarioActual = "Administrador";
        private string rolActual = "Administrador";
        private bool cerrandoSesion = false;

        public FormPrincipal(string usuario, string rol)
        {
            InitializeComponent();
            usuarioActual = usuario;
            rolActual = rol;
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            CargarLogo();
            ActualizarStatusStrip();
            ConfigurarPermisosMenu();
            CargarResumen();
        }

        private void ConfigurarPermisosMenu()
        {
            usuariosToolStripMenuItem.Visible = rolActual == "Administrador";
        }

        private void CargarLogo()
        {
            try
            {
                string rutaLogo = Path.Combine(Application.StartupPath, "Recursos", "logo_polfactur.png");

                if (File.Exists(rutaLogo))
                {
                    pictureBoxLogo.ImageLocation = rutaLogo;
                    pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
                    lblTituloPrincipal.Visible = false;
                }
                else
                {
                    pictureBoxLogo.Visible = false;
                    lblTituloPrincipal.Visible = true;
                }
            }
            catch
            {
                pictureBoxLogo.Visible = false;
                lblTituloPrincipal.Visible = true;
            }
        }

        private void ActualizarStatusStrip()
        {
            lblStatusUsuario.Text = "Usuario: " + usuarioActual + " | Rol: " + rolActual;
            lblStatusBD.Text = "Base de datos: Conectada";
            lblStatusFecha.Text = "Fecha: " + DateTime.Today.ToString("dd/MM/yyyy");
        }

        private void CargarResumen()
        {
            try
            {
                ClienteBD clienteBD = new ClienteBD();
                ProductoBD productoBD = new ProductoBD();
                FacturaBD facturaBD = new FacturaBD();

                int clientesActivos = clienteBD.ObtenerClientes().Count;
                int productosActivos = productoBD.ObtenerProductos().Count;

                DateTime inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                DateTime finMes = DateTime.Today;

                var facturasMes = facturaBD.ObtenerFacturasPorFecha(inicioMes, finMes);

                int numeroFacturasMes = facturasMes.Count;
                decimal totalFacturadoMes = facturasMes
                    .Where(f => f.Estado != "Anulada")
                    .Sum(f => f.Total);

                lblClientesActivos.Text = clientesActivos.ToString();
                lblProductosActivos.Text = productosActivos.ToString();
                lblFacturasMes.Text = numeroFacturasMes.ToString();
                lblTotalMes.Text = totalFacturadoMes.ToString("0.00") + " €";

                lblStatusBD.Text = "Base de datos: Conectada";
            }
            catch (Exception ex)
            {
                lblStatusBD.Text = "Base de datos: Error";
                MessageBox.Show("No se ha podido cargar el resumen.\n\nDetalle: " + ex.Message);
            }
        }

        private void AbrirClientes()
        {
            FormClientes formClientes = new FormClientes(rolActual);
            formClientes.ShowDialog();
            CargarResumen();
        }

        private void AbrirProveedores()
        {
            FormProveedores f = new FormProveedores(rolActual);
            f.ShowDialog();
            CargarResumen();
        }

        private void AbrirProductos()
        {
            FormProductos f = new FormProductos(rolActual);
            f.ShowDialog();
            CargarResumen();
        }

        private void AbrirFacturas()
        {
            FormFacturas f = new FormFacturas(rolActual);
            f.ShowDialog();
            CargarResumen();
        }

        private void AbrirUsuarios()
        {
            if (rolActual != "Administrador")
            {
                MessageBox.Show("No tienes permisos para gestionar usuarios.");
                return;
            }

            FormUsuarios f = new FormUsuarios(usuarioActual, rolActual);
            f.ShowDialog();
        }

        private void CerrarSesion()
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                cerrandoSesion = true;
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirClientes();
        }

        private void proveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirProveedores();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirProductos();
        }

        private void facturasToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AbrirFacturas();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirUsuarios();
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CerrarSesion();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirClientes();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            AbrirProveedores();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirProductos();
        }

        private void btnFacturas_Click(object sender, EventArgs e)
        {
            AbrirFacturas();
        }

        private void btnActualizarResumen_Click(object sender, EventArgs e)
        {
            ActualizarStatusStrip();
            ConfigurarPermisosMenu();
            CargarResumen();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cerrandoSesion = false;
            this.Close();
        }

        private void FormPrincipal_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            if (!cerrandoSesion)
            {
                Application.Exit();
            }
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void lblStatusUsuario_Click(object sender, EventArgs e)
        {

        }
    }
}