using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using PolFactur.BD;
using PolFactur.Clases;

namespace PolFactur.Formularios
{
    public partial class FormNuevoProveedor : Form
    {
        private Proveedor proveedorEditar;
        private bool esEdicion;

        public FormNuevoProveedor()
        {
            InitializeComponent();
            esEdicion = false;
        }

        public FormNuevoProveedor(Proveedor proveedor)
        {
            InitializeComponent();
            proveedorEditar = proveedor;
            esEdicion = true;
        }

        private void FormNuevoProveedor_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            if (esEdicion)
            {
                txtNombreEmpresa.Text = proveedorEditar.NombreEmpresa;
                txtCif.Text = proveedorEditar.Cif;
                txtTelefono.Text = proveedorEditar.Telefono;
                txtEmail.Text = proveedorEditar.Email;
                txtDireccion.Text = proveedorEditar.Direccion;
                txtCiudad.Text = proveedorEditar.Ciudad;
                txtProvincia.Text = proveedorEditar.Provincia;
                txtCodigoPostal.Text = proveedorEditar.CodigoPostal;
                txtPersonaContacto.Text = proveedorEditar.PersonaContacto;

                this.Text = "Editar Proveedor";
            }
        }

        private bool ValidarDatos()
        {
            if (txtNombreEmpresa.Text.Trim() == "")
            {
                MessageBox.Show("Introduce el nombre de la empresa.");
                txtNombreEmpresa.Focus();
                return false;
            }

            if (txtCif.Text.Trim() == "")
            {
                MessageBox.Show("Introduce el CIF del proveedor.");
                txtCif.Focus();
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

                Proveedor proveedor = new Proveedor();

                if (esEdicion)
                    proveedor.IdProveedor = proveedorEditar.IdProveedor;

                proveedor.NombreEmpresa = txtNombreEmpresa.Text.Trim();
                proveedor.Cif = txtCif.Text.Trim();
                proveedor.Telefono = txtTelefono.Text.Trim();
                proveedor.Email = txtEmail.Text.Trim();
                proveedor.Direccion = txtDireccion.Text.Trim();
                proveedor.Ciudad = txtCiudad.Text.Trim();
                proveedor.Provincia = txtProvincia.Text.Trim();
                proveedor.CodigoPostal = txtCodigoPostal.Text.Trim();
                proveedor.PersonaContacto = txtPersonaContacto.Text.Trim();

                ProveedorBD proveedorBD = new ProveedorBD();

                if (esEdicion)
                {
                    proveedorBD.ActualizarProveedor(proveedor);
                    MessageBox.Show("Proveedor actualizado correctamente.");
                }
                else
                {
                    proveedorBD.InsertarProveedor(proveedor);
                    MessageBox.Show("Proveedor guardado correctamente.");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido guardar el proveedor.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}