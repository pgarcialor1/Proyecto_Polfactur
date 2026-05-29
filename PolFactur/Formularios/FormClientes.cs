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
    public partial class FormClientes : Form
    {
        private List<Cliente> listaClientesActual = new List<Cliente>();
        private string rolUsuario = "Administrador";

        public FormClientes()
        {
            InitializeComponent();
        }

        public FormClientes(string rol)
        {
            InitializeComponent();
            rolUsuario = rol;
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            CargarClientes();
            ActualizarEstadoBotones();
        }

        private void CargarClientes()
        {
            ClienteBD clienteBD = new ClienteBD();

            if (chkMostrarInactivos.Checked)
                listaClientesActual = clienteBD.ObtenerClientesInactivos();
            else
                listaClientesActual = clienteBD.ObtenerClientes();

            AplicarFiltro();
            ActualizarEstadoBotones();
        }

        private void AplicarFiltro()
        {
            string textoBusqueda = NormalizarTexto(txtBuscar.Text);

            List<Cliente> listaFiltrada;

            if (textoBusqueda == "")
            {
                listaFiltrada = listaClientesActual;
            }
            else
            {
                listaFiltrada = listaClientesActual
                    .Where(c =>
                        NormalizarTexto(c.Nombre).Contains(textoBusqueda) ||
                        NormalizarTexto(c.Apellidos).Contains(textoBusqueda) ||
                        NormalizarTexto(c.DniNif).Contains(textoBusqueda) ||
                        NormalizarTexto(c.Telefono).Contains(textoBusqueda) ||
                        NormalizarTexto(c.Email).Contains(textoBusqueda) ||
                        NormalizarTexto(c.Ciudad).Contains(textoBusqueda) ||
                        NormalizarTexto(c.Provincia).Contains(textoBusqueda)
                    )
                    .ToList();
            }

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = listaFiltrada;

            FormatearTablaClientes();
        }

        private void FormatearTablaClientes()
        {
            if (dgvClientes.Columns["IdCliente"] != null)
                dgvClientes.Columns["IdCliente"].Visible = false;

            if (dgvClientes.Columns["Activo"] != null)
                dgvClientes.Columns["Activo"].Visible = false;

            if (dgvClientes.Columns["Nombre"] != null)
                dgvClientes.Columns["Nombre"].HeaderText = "Nombre";

            if (dgvClientes.Columns["Apellidos"] != null)
                dgvClientes.Columns["Apellidos"].HeaderText = "Apellidos";

            if (dgvClientes.Columns["DniNif"] != null)
                dgvClientes.Columns["DniNif"].HeaderText = "DNI/NIF";

            if (dgvClientes.Columns["Telefono"] != null)
                dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";

            if (dgvClientes.Columns["Email"] != null)
                dgvClientes.Columns["Email"].HeaderText = "Email";

            if (dgvClientes.Columns["Direccion"] != null)
                dgvClientes.Columns["Direccion"].HeaderText = "Dirección";

            if (dgvClientes.Columns["Ciudad"] != null)
                dgvClientes.Columns["Ciudad"].HeaderText = "Ciudad";

            if (dgvClientes.Columns["Provincia"] != null)
                dgvClientes.Columns["Provincia"].HeaderText = "Provincia";

            if (dgvClientes.Columns["CodigoPostal"] != null)
                dgvClientes.Columns["CodigoPostal"].HeaderText = "Código Postal";

            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
        }

        private void ActualizarEstadoBotones()
        {
            bool mostrandoInactivos = chkMostrarInactivos.Checked;
            bool esAdministrador = rolUsuario == "Administrador";

            if (mostrandoInactivos)
            {
                btnNuevo.Enabled = false;
                btnEditar.Enabled = false;

                btnReactivar.Enabled = esAdministrador;
                btnEliminar.Enabled = esAdministrador;

                btnEliminar.Text = "Eliminar";
            }
            else
            {
                btnNuevo.Enabled = true;
                btnEditar.Enabled = true;

                btnReactivar.Enabled = false;
                btnEliminar.Enabled = esAdministrador;

                btnEliminar.Text = "Desactivar";
            }

            AplicarEstiloBotonPrincipal(btnNuevo);
            AplicarEstiloBotonPrincipal(btnEditar);
            AplicarEstiloBotonPeligro(btnEliminar);
            AplicarEstiloBotonSecundario(btnReactivar);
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

        private Cliente ObtenerClienteSeleccionado()
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un cliente.");
                return null;
            }

            return dgvClientes.CurrentRow.DataBoundItem as Cliente;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FormNuevoCliente formNuevoCliente = new FormNuevoCliente();

            if (formNuevoCliente.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Cliente clienteSeleccionado = ObtenerClienteSeleccionado();

            if (clienteSeleccionado == null)
                return;

            FormNuevoCliente formEditar = new FormNuevoCliente(clienteSeleccionado);

            if (formEditar.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
            }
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
                EliminarClienteDefinitivamente();
            }
            else
            {
                DesactivarCliente();
            }
        }

        private void DesactivarCliente()
        {
            Cliente clienteSeleccionado = ObtenerClienteSeleccionado();

            if (clienteSeleccionado == null)
                return;

            DialogResult resultado = MessageBox.Show(
                "¿Seguro que quieres desactivar este cliente?\n\n" +
                "El cliente no se borrará de la base de datos, solo pasará a estar inactivo.",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    ClienteBD clienteBD = new ClienteBD();
                    clienteBD.DesactivarCliente(clienteSeleccionado.IdCliente);

                    MessageBox.Show("Cliente desactivado correctamente.");
                    CargarClientes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se ha podido desactivar el cliente.\n\nDetalle: " + ex.Message);
                }
            }
        }

        private void EliminarClienteDefinitivamente()
        {
            Cliente clienteSeleccionado = ObtenerClienteSeleccionado();

            if (clienteSeleccionado == null)
                return;

            try
            {
                ClienteBD clienteBD = new ClienteBD();

                if (clienteBD.ClienteTieneFacturas(clienteSeleccionado.IdCliente))
                {
                    MessageBox.Show(
                        "No se puede eliminar definitivamente este cliente porque tiene facturas asociadas.\n\n" +
                        "Aunque esté inactivo, se mantiene en la base de datos para conservar el historial de facturación.",
                        "Eliminación no permitida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult resultado = MessageBox.Show(
                    "¿Seguro que quieres eliminar definitivamente este cliente?\n\n" +
                    "Esta acción borrará el registro de la base de datos y no se podrá deshacer.",
                    "Confirmar eliminación definitiva",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    clienteBD.EliminarClienteDefinitivo(clienteSeleccionado.IdCliente);

                    MessageBox.Show("Cliente eliminado definitivamente.");
                    CargarClientes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido eliminar definitivamente el cliente.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnReactivar_Click(object sender, EventArgs e)
        {
            if (rolUsuario == "Usuario")
            {
                MessageBox.Show("No tienes permisos para reactivar clientes.");
                return;
            }

            Cliente clienteSeleccionado = ObtenerClienteSeleccionado();

            if (clienteSeleccionado == null)
                return;

            DialogResult resultado = MessageBox.Show(
                "¿Seguro que quieres reactivar este cliente?",
                "Confirmar reactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    ClienteBD clienteBD = new ClienteBD();
                    clienteBD.ReactivarCliente(clienteSeleccionado.IdCliente);

                    MessageBox.Show("Cliente reactivado correctamente.");
                    CargarClientes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al reactivar el cliente:\n\n" + ex.Message);
                }
            }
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
            CargarClientes();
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

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}