using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using PolFactur.BD;
using PolFactur.Clases;

namespace PolFactur.Formularios
{
    public partial class FormNuevoProducto : Form
    {
        private Producto productoEditar;
        private bool esEdicion;

        public FormNuevoProducto()
        {
            InitializeComponent();
            esEdicion = false;
        }

        public FormNuevoProducto(Producto producto)
        {
            InitializeComponent();
            productoEditar = producto;
            esEdicion = true;
        }

        private void FormNuevoProducto_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            CargarProveedores();

            if (esEdicion)
            {
                cmbProveedor.SelectedValue = productoEditar.IdProveedor;
                txtNombreProducto.Text = productoEditar.NombreProducto;
                txtDescripcion.Text = productoEditar.Descripcion;
                txtPrecioCompra.Text = productoEditar.PrecioCompra.ToString("0.00");
                txtPrecioVenta.Text = productoEditar.PrecioVenta.ToString("0.00");
                txtStock.Text = productoEditar.Stock.ToString();
                chkActivo.Checked = productoEditar.Activo;

                this.Text = "Editar Producto";
            }
            else
            {
                chkActivo.Checked = true;
            }
        }

        private void CargarProveedores()
        {
            ProveedorBD proveedorBD = new ProveedorBD();
            List<Proveedor> listaProveedores = proveedorBD.ObtenerProveedores();

            cmbProveedor.DataSource = null;
            cmbProveedor.DataSource = listaProveedores;
            cmbProveedor.DisplayMember = "NombreEmpresa";
            cmbProveedor.ValueMember = "IdProveedor";
        }

        private bool ValidarDatos(out decimal precioCompra, out decimal precioVenta, out int stock)
        {
            precioCompra = 0;
            precioVenta = 0;
            stock = 0;

            if (cmbProveedor.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un proveedor.");
                cmbProveedor.Focus();
                return false;
            }

            if (txtNombreProducto.Text.Trim() == "")
            {
                MessageBox.Show("Introduce el nombre del producto.");
                txtNombreProducto.Focus();
                return false;
            }

            string textoPrecioCompra = txtPrecioCompra.Text.Trim().Replace(",", ".");
            string textoPrecioVenta = txtPrecioVenta.Text.Trim().Replace(",", ".");

            if (!decimal.TryParse(textoPrecioCompra, NumberStyles.Any, CultureInfo.InvariantCulture, out precioCompra))
            {
                MessageBox.Show("El precio de compra no es válido.");
                txtPrecioCompra.Focus();
                return false;
            }

            if (!decimal.TryParse(textoPrecioVenta, NumberStyles.Any, CultureInfo.InvariantCulture, out precioVenta))
            {
                MessageBox.Show("El precio de venta no es válido.");
                txtPrecioVenta.Focus();
                return false;
            }

            if (precioCompra < 0)
            {
                MessageBox.Show("El precio de compra no puede ser negativo.");
                txtPrecioCompra.Focus();
                return false;
            }

            if (precioVenta <= 0)
            {
                MessageBox.Show("El precio de venta debe ser mayor que 0.");
                txtPrecioVenta.Focus();
                return false;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out stock))
            {
                MessageBox.Show("El stock debe ser un número entero.");
                txtStock.Focus();
                return false;
            }

            if (stock < 0)
            {
                MessageBox.Show("El stock no puede ser negativo.");
                txtStock.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal precioCompra;
                decimal precioVenta;
                int stock;

                if (!ValidarDatos(out precioCompra, out precioVenta, out stock))
                    return;

                Producto producto = new Producto();

                if (esEdicion)
                    producto.IdProducto = productoEditar.IdProducto;

                producto.IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue);
                producto.NombreProducto = txtNombreProducto.Text.Trim();
                producto.Descripcion = txtDescripcion.Text.Trim();
                producto.PrecioCompra = precioCompra;
                producto.PrecioVenta = precioVenta;
                producto.Stock = stock;
                producto.Activo = chkActivo.Checked;

                ProductoBD productoBD = new ProductoBD();

                if (esEdicion)
                {
                    productoBD.ActualizarProducto(producto);
                    MessageBox.Show("Producto actualizado correctamente.");
                }
                else
                {
                    productoBD.InsertarProducto(producto);
                    MessageBox.Show("Producto guardado correctamente.");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido guardar el producto.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}