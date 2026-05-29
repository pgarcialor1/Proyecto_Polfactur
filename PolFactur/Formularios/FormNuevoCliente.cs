using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using PolFactur.BD;
using PolFactur.Clases;

namespace PolFactur.Formularios
{
    public partial class FormNuevoCliente : Form
    {
        private Cliente clienteEditar;
        private bool esEdicion;

        public FormNuevoCliente()
        {
            InitializeComponent();
            esEdicion = false;
        }

        public FormNuevoCliente(Cliente cliente)
        {
            InitializeComponent();
            clienteEditar = cliente;
            esEdicion = true;
        }

        private void FormNuevoCliente_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            if (esEdicion)
            {
                txtDniNif.Text = clienteEditar.DniNif;
                txtNombre.Text = clienteEditar.Nombre;
                txtApellidos.Text = clienteEditar.Apellidos;
                txtEmail.Text = clienteEditar.Email;
                txtTelefono.Text = clienteEditar.Telefono;
                txtDireccion.Text = clienteEditar.Direccion;
                txtCiudad.Text = clienteEditar.Ciudad;
                txtProvincia.Text = clienteEditar.Provincia;
                txtCodigoPostal.Text = clienteEditar.CodigoPostal;

                this.Text = "Editar Cliente";
            }
        }

        private bool ValidarDatos()
        {
            if (txtDniNif.Text.Trim() == "")
            {
                MessageBox.Show("Introduce el DNI/NIF del cliente.");
                txtDniNif.Focus();
                return false;
            }

            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Introduce el nombre del cliente.");
                txtNombre.Focus();
                return false;
            }

            if (txtApellidos.Text.Trim() == "")
            {
                MessageBox.Show("Introduce los apellidos del cliente.");
                txtApellidos.Focus();
                return false;
            }

            if (txtTelefono.Text.Trim() != "" && !Regex.IsMatch(txtTelefono.Text.Trim(), @"^[0-9]{9}$"))
            {
                MessageBox.Show("El teléfono debe tener 9 números.");
                txtTelefono.Focus();
                return false;
            }

            if (txtEmail.Text.Trim() != "" && !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("El email no tiene un formato válido.");
                txtEmail.Focus();
                return false;
            }

            if (txtCodigoPostal.Text.Trim() != "" && !Regex.IsMatch(txtCodigoPostal.Text.Trim(), @"^[0-9]{5}$"))
            {
                MessageBox.Show("El código postal debe tener 5 números.");
                txtCodigoPostal.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarDatos())
                    return;

                Cliente cliente = new Cliente();

                if (esEdicion)
                    cliente.IdCliente = clienteEditar.IdCliente;

                cliente.DniNif = txtDniNif.Text.Trim();
                cliente.Nombre = txtNombre.Text.Trim();
                cliente.Apellidos = txtApellidos.Text.Trim();
                cliente.Email = txtEmail.Text.Trim();
                cliente.Telefono = txtTelefono.Text.Trim();
                cliente.Direccion = txtDireccion.Text.Trim();
                cliente.Ciudad = txtCiudad.Text.Trim();
                cliente.Provincia = txtProvincia.Text.Trim();
                cliente.CodigoPostal = txtCodigoPostal.Text.Trim();

                ClienteBD clienteBD = new ClienteBD();

                if (esEdicion)
                {
                    clienteBD.ActualizarCliente(cliente);
                    MessageBox.Show("Cliente actualizado correctamente.");
                }
                else
                {
                    clienteBD.InsertarCliente(cliente);
                    MessageBox.Show("Cliente guardado correctamente.");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido guardar el cliente.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}