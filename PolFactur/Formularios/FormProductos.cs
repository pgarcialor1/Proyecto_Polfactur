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
    public partial class FormProductos : Form
    {
        private List<Producto> listaProductosActual = new List<Producto>();
        private string rolUsuario = "Administrador";
        private bool filtrarPorProveedor = false;
        private int idProveedorFiltro = 0;
        private string nombreProveedorFiltro = "";

        public FormProductos()
        {
            InitializeComponent();
        }

        public FormProductos(string rol)
        {
            InitializeComponent();
            rolUsuario = rol;
        }

        public FormProductos(string rol, int idProveedor, string nombreProveedor)
        {
            InitializeComponent();

            rolUsuario = rol;
            idProveedorFiltro = idProveedor;
            nombreProveedorFiltro = nombreProveedor;
            filtrarPorProveedor = true;
        }

        private void FormProductos_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            CargarProductos();
            ActualizarBotones();
        }

        private void CargarProductos()
        {
            ProductoBD productoBD = new ProductoBD();

            if (chkMostrarInactivos.Checked)
                listaProductosActual = productoBD.ObtenerProductosInactivos();
            else
                listaProductosActual = productoBD.ObtenerProductos();

            if (filtrarPorProveedor)
            {
                listaProductosActual = listaProductosActual
                    .Where(p => p.IdProveedor == idProveedorFiltro)
                    .ToList();

                lblTitulo.Text = "Productos del proveedor: " + nombreProveedorFiltro;
            }
            else
            {
                lblTitulo.Text = "Gestión de productos";
            }

            AplicarFiltro();
            ActualizarBotones();
        }

        private void AplicarFiltro()
        {
            string textoBusqueda = NormalizarTexto(txtBuscar.Text);

            List<Producto> listaFiltrada;

            if (textoBusqueda == "")
            {
                listaFiltrada = listaProductosActual;
            }
            else
            {
                listaFiltrada = listaProductosActual
                    .Where(p =>
                        NormalizarTexto(p.NombreProducto).Contains(textoBusqueda) ||
                        NormalizarTexto(p.Proveedor).Contains(textoBusqueda) ||
                        NormalizarTexto(p.Descripcion).Contains(textoBusqueda) ||
                        NormalizarTexto(p.PrecioVenta.ToString()).Contains(textoBusqueda) ||
                        NormalizarTexto(p.Stock.ToString()).Contains(textoBusqueda)
                    )
                    .ToList();
            }

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = listaFiltrada;

            FormatearTablaProductos();
        }

        private void FormatearTablaProductos()
        {
            if (dgvProductos.Columns["IdProducto"] != null)
                dgvProductos.Columns["IdProducto"].Visible = false;

            if (dgvProductos.Columns["IdProveedor"] != null)
                dgvProductos.Columns["IdProveedor"].Visible = false;

            if (dgvProductos.Columns["Activo"] != null)
                dgvProductos.Columns["Activo"].Visible = false;

            if (dgvProductos.Columns["NombreProducto"] != null)
            {
                dgvProductos.Columns["NombreProducto"].HeaderText = "Nombre";
                dgvProductos.Columns["NombreProducto"].DisplayIndex = 0;
            }

            if (dgvProductos.Columns["Proveedor"] != null)
            {
                dgvProductos.Columns["Proveedor"].HeaderText = "Proveedor";
                dgvProductos.Columns["Proveedor"].DisplayIndex = 1;
            }

            if (dgvProductos.Columns["Descripcion"] != null)
            {
                dgvProductos.Columns["Descripcion"].HeaderText = "Descripción";
                dgvProductos.Columns["Descripcion"].DisplayIndex = 2;
            }

            if (dgvProductos.Columns["PrecioCompra"] != null)
            {
                dgvProductos.Columns["PrecioCompra"].HeaderText = "Precio compra";
                dgvProductos.Columns["PrecioCompra"].DefaultCellStyle.Format = "0.00 €";
                dgvProductos.Columns["PrecioCompra"].DisplayIndex = 3;
            }

            if (dgvProductos.Columns["PrecioVenta"] != null)
            {
                dgvProductos.Columns["PrecioVenta"].HeaderText = "Precio venta";
                dgvProductos.Columns["PrecioVenta"].DefaultCellStyle.Format = "0.00 €";
                dgvProductos.Columns["PrecioVenta"].DisplayIndex = 4;
            }

            if (dgvProductos.Columns["Stock"] != null)
            {
                dgvProductos.Columns["Stock"].HeaderText = "Stock";
                dgvProductos.Columns["Stock"].DisplayIndex = 5;
            }

            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
        }

        private void ActualizarBotones()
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

        private Producto ObtenerProductoSeleccionado()
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un producto.");
                return null;
            }

            return dgvProductos.CurrentRow.DataBoundItem as Producto;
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
            CargarProductos();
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
            FormNuevoProducto f = new FormNuevoProducto();

            if (f.ShowDialog() == DialogResult.OK)
            {
                CargarProductos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Producto producto = ObtenerProductoSeleccionado();

            if (producto == null)
                return;

            FormNuevoProducto f = new FormNuevoProducto(producto);

            if (f.ShowDialog() == DialogResult.OK)
            {
                CargarProductos();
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
                EliminarProductoDefinitivamente();
            }
            else
            {
                DesactivarProducto();
            }
        }

        private void DesactivarProducto()
        {
            Producto producto = ObtenerProductoSeleccionado();

            if (producto == null)
                return;

            DialogResult r = MessageBox.Show(
                "¿Seguro que quieres desactivar este producto?\n\n" +
                "El producto no se borrará de la base de datos, solo pasará a estar inactivo.",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                try
                {
                    ProductoBD productoBD = new ProductoBD();
                    productoBD.DesactivarProducto(producto.IdProducto);

                    MessageBox.Show("Producto desactivado correctamente.");
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se ha podido desactivar el producto.\n\nDetalle: " + ex.Message);
                }
            }
        }

        private void EliminarProductoDefinitivamente()
        {
            Producto producto = ObtenerProductoSeleccionado();

            if (producto == null)
                return;

            try
            {
                ProductoBD productoBD = new ProductoBD();

                if (producto.Stock > 0)
                {
                    MessageBox.Show(
                        "No se puede eliminar definitivamente este producto porque todavía tiene stock.\n\n" +
                        "Para eliminarlo, el stock debe ser 0.",
                        "Eliminación no permitida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (productoBD.ProductoTieneFacturas(producto.IdProducto))
                {
                    MessageBox.Show(
                        "No se puede eliminar definitivamente este producto porque aparece en una o varias facturas.\n\n" +
                        "Aunque esté inactivo, se mantiene en la base de datos para conservar el historial de facturación.",
                        "Eliminación no permitida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult r = MessageBox.Show(
                    "¿Seguro que quieres eliminar definitivamente este producto?\n\n" +
                    "Esta acción borrará el registro de la base de datos y no se podrá deshacer.",
                    "Confirmar eliminación definitiva",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (r == DialogResult.Yes)
                {
                    productoBD.EliminarProductoDefinitivo(producto.IdProducto);

                    MessageBox.Show("Producto eliminado definitivamente.");
                    CargarProductos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido eliminar definitivamente el producto.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnReactivar_Click(object sender, EventArgs e)
        {
            if (rolUsuario == "Usuario")
            {
                MessageBox.Show("No tienes permisos para reactivar productos.");
                return;
            }

            Producto producto = ObtenerProductoSeleccionado();

            if (producto == null)
                return;

            DialogResult r = MessageBox.Show(
                "¿Seguro que quieres reactivar este producto?",
                "Confirmar reactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                try
                {
                    ProductoBD productoBD = new ProductoBD();
                    productoBD.ReactivarProducto(producto.IdProducto);

                    MessageBox.Show("Producto reactivado correctamente.");
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al reactivar el producto:\n\n" + ex.Message);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}