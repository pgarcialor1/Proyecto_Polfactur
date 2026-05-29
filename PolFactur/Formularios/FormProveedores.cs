using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using PolFactur.BD;
using PolFactur.Clases;

namespace PolFactur.Formularios
{
    public partial class FormProveedores : Form
    {
        private List<Proveedor> listaProveedoresActual = new List<Proveedor>();
        private string rolUsuario = "Administrador";

        public FormProveedores()
        {
            InitializeComponent();
        }

        public FormProveedores(string rol)
        {
            InitializeComponent();
            rolUsuario = rol;
        }

        private void FormProveedores_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            CargarProveedores();
            ActualizarBotones();
        }

        private void CargarProveedores()
        {
            ProveedorBD proveedorBD = new ProveedorBD();

            if (chkMostrarInactivos.Checked)
                listaProveedoresActual = proveedorBD.ObtenerProveedoresInactivos();
            else
                listaProveedoresActual = proveedorBD.ObtenerProveedores();

            AplicarFiltro();
            ActualizarBotones();
        }

        private void AplicarFiltro()
        {
            string textoBusqueda = NormalizarTexto(txtBuscar.Text);

            List<Proveedor> listaFiltrada;

            if (textoBusqueda == "")
            {
                listaFiltrada = listaProveedoresActual;
            }
            else
            {
                listaFiltrada = listaProveedoresActual
                    .Where(p =>
                        NormalizarTexto(p.NombreEmpresa).Contains(textoBusqueda) ||
                        NormalizarTexto(p.Cif).Contains(textoBusqueda) ||
                        NormalizarTexto(p.Telefono).Contains(textoBusqueda) ||
                        NormalizarTexto(p.Email).Contains(textoBusqueda) ||
                        NormalizarTexto(p.Ciudad).Contains(textoBusqueda) ||
                        NormalizarTexto(p.Provincia).Contains(textoBusqueda) ||
                        NormalizarTexto(p.PersonaContacto).Contains(textoBusqueda)
                    )
                    .ToList();
            }

            dgvProveedores.DataSource = null;
            dgvProveedores.DataSource = listaFiltrada;

            FormatearTablaProveedores();
        }

        private void FormatearTablaProveedores()
        {
            if (dgvProveedores.Columns["IdProveedor"] != null)
                dgvProveedores.Columns["IdProveedor"].Visible = false;

            if (dgvProveedores.Columns["Activo"] != null)
                dgvProveedores.Columns["Activo"].Visible = false;

            if (dgvProveedores.Columns["NombreEmpresa"] != null)
                dgvProveedores.Columns["NombreEmpresa"].HeaderText = "Empresa";

            if (dgvProveedores.Columns["Cif"] != null)
                dgvProveedores.Columns["Cif"].HeaderText = "CIF";

            if (dgvProveedores.Columns["Telefono"] != null)
                dgvProveedores.Columns["Telefono"].HeaderText = "Teléfono";

            if (dgvProveedores.Columns["Email"] != null)
                dgvProveedores.Columns["Email"].HeaderText = "Email";

            if (dgvProveedores.Columns["Direccion"] != null)
                dgvProveedores.Columns["Direccion"].HeaderText = "Dirección";

            if (dgvProveedores.Columns["Ciudad"] != null)
                dgvProveedores.Columns["Ciudad"].HeaderText = "Ciudad";

            if (dgvProveedores.Columns["Provincia"] != null)
                dgvProveedores.Columns["Provincia"].HeaderText = "Provincia";

            if (dgvProveedores.Columns["CodigoPostal"] != null)
                dgvProveedores.Columns["CodigoPostal"].HeaderText = "Código Postal";

            if (dgvProveedores.Columns["PersonaContacto"] != null)
                dgvProveedores.Columns["PersonaContacto"].HeaderText = "Contacto";

            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProveedores.MultiSelect = false;
            dgvProveedores.ReadOnly = true;
            dgvProveedores.AllowUserToAddRows = false;
        }

        private void ActualizarBotones()
        {
            bool mostrandoInactivos = chkMostrarInactivos.Checked;
            bool esAdministrador = rolUsuario == "Administrador";

            if (mostrandoInactivos)
            {
                btnNuevo.Enabled = false;
                btnEditar.Enabled = false;
                btnVerProductos.Enabled = false;

                btnReactivar.Enabled = esAdministrador;
                btnEliminar.Enabled = esAdministrador;

                btnEliminar.Text = "Eliminar";
            }
            else
            {
                btnNuevo.Enabled = true;
                btnEditar.Enabled = true;
                btnVerProductos.Enabled = true;

                btnReactivar.Enabled = false;
                btnEliminar.Enabled = esAdministrador;

                btnEliminar.Text = "Desactivar";
            }

            AplicarEstiloBotonPrincipal(btnNuevo);
            AplicarEstiloBotonPrincipal(btnEditar);
            AplicarEstiloBotonPeligro(btnEliminar);
            AplicarEstiloBotonSecundario(btnReactivar);
            AplicarEstiloBotonSecundario(btnVerProductos);
        }

        private void AplicarEstiloBotonDeshabilitado(Button boton)
        {
            boton.BackColor = Color.Gainsboro;
            boton.ForeColor = Color.Gray;
            boton.FlatAppearance.BorderColor = Color.Silver;
        }

        private void AplicarEstiloBotonPrincipal(Button boton)
        {
            if (!boton.Enabled)
            {
                AplicarEstiloBotonDeshabilitado(boton);
                return;
            }

            boton.BackColor = Color.FromArgb(1, 151, 254);
            boton.ForeColor = Color.White;
            boton.FlatAppearance.BorderSize = 0;
        }

        private void AplicarEstiloBotonSecundario(Button boton)
        {
            if (!boton.Enabled)
            {
                AplicarEstiloBotonDeshabilitado(boton);
                return;
            }

            boton.BackColor = Color.White;
            boton.ForeColor = Color.FromArgb(1, 151, 254);
            boton.FlatAppearance.BorderColor = Color.FromArgb(1, 151, 254);
        }

        private void AplicarEstiloBotonPeligro(Button boton)
        {
            if (!boton.Enabled)
            {
                AplicarEstiloBotonDeshabilitado(boton);
                return;
            }

            boton.BackColor = Color.White;
            boton.ForeColor = Color.FromArgb(160, 60, 60);
            boton.FlatAppearance.BorderColor = Color.FromArgb(160, 60, 60);
        }

        private Proveedor ObtenerProveedorSeleccionado()
        {
            if (dgvProveedores.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un proveedor.");
                return null;
            }

            return dgvProveedores.CurrentRow.DataBoundItem as Proveedor;
        }

        private string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return "";

            texto = texto.ToLower().Trim();

            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();

            foreach (char c in textoNormalizado)
            {
                UnicodeCategory categoria = CharUnicodeInfo.GetUnicodeCategory(c);

                if (categoria != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private void chkMostrarInactivos_CheckedChanged(object sender, EventArgs e)
        {
            CargarProveedores();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            AplicarFiltro();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FormNuevoProveedor f = new FormNuevoProveedor();

            if (f.ShowDialog() == DialogResult.OK)
                CargarProveedores();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Proveedor proveedor = ObtenerProveedorSeleccionado();

            if (proveedor == null)
                return;

            FormNuevoProveedor f = new FormNuevoProveedor(proveedor);

            if (f.ShowDialog() == DialogResult.OK)
                CargarProveedores();
        }

        private void btnVerProductos_Click(object sender, EventArgs e)
        {
            Proveedor proveedor = ObtenerProveedorSeleccionado();

            if (proveedor == null)
                return;

            FormProductos f = new FormProductos(rolUsuario, proveedor.IdProveedor, proveedor.NombreEmpresa);
            f.ShowDialog();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (rolUsuario == "Usuario")
            {
                MessageBox.Show("No tienes permisos para realizar esta acción.");
                return;
            }

            if (chkMostrarInactivos.Checked)
            {
                EliminarProveedorDefinitivamente();
            }
            else
            {
                DesactivarProveedor();
            }
        }

        private void DesactivarProveedor()
        {
            Proveedor proveedor = ObtenerProveedorSeleccionado();

            if (proveedor == null)
                return;

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres desactivar este proveedor?\n\n" +
                "El proveedor no se borrará de la base de datos, solo pasará a estar inactivo.",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    ProveedorBD proveedorBD = new ProveedorBD();
                    proveedorBD.DesactivarProveedor(proveedor.IdProveedor);

                    MessageBox.Show("Proveedor desactivado correctamente.");
                    CargarProveedores();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se ha podido desactivar el proveedor.\n\nDetalle: " + ex.Message);
                }
            }
        }

        private void EliminarProveedorDefinitivamente()
        {
            Proveedor proveedor = ObtenerProveedorSeleccionado();

            if (proveedor == null)
                return;

            try
            {
                ProveedorBD proveedorBD = new ProveedorBD();

                if (proveedorBD.ProveedorTieneProductos(proveedor.IdProveedor))
                {
                    MessageBox.Show(
                        "No se puede eliminar definitivamente este proveedor porque tiene productos asociados.\n\n" +
                        "Aunque esté inactivo, se mantiene en la base de datos para conservar la relación con sus productos.",
                        "Eliminación no permitida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Seguro que quieres eliminar definitivamente este proveedor?\n\n" +
                    "Esta acción borrará el registro de la base de datos y no se podrá deshacer.",
                    "Confirmar eliminación definitiva",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    proveedorBD.EliminarProveedorDefinitivo(proveedor.IdProveedor);

                    MessageBox.Show("Proveedor eliminado definitivamente.");
                    CargarProveedores();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido eliminar definitivamente el proveedor.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnReactivar_Click(object sender, EventArgs e)
        {
            if (rolUsuario == "Usuario")
            {
                MessageBox.Show("No tienes permisos para reactivar proveedores.");
                return;
            }

            Proveedor proveedor = ObtenerProveedorSeleccionado();

            if (proveedor == null)
                return;

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres reactivar este proveedor?",
                "Confirmar reactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    ProveedorBD proveedorBD = new ProveedorBD();
                    proveedorBD.ReactivarProveedor(proveedor.IdProveedor);

                    MessageBox.Show("Proveedor reactivado correctamente.");
                    CargarProveedores();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se ha podido reactivar el proveedor.\n\nDetalle: " + ex.Message);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}