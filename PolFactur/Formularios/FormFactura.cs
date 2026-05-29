using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using PolFactur.BD;
using PolFactur.Clases;

namespace PolFactur.Formularios
{
    public partial class FormFactura : Form
    {
        private List<FacturaLinea> listaLineas = new List<FacturaLinea>();

        public FormFactura()
        {
            InitializeComponent();
        }

        private void FormFactura_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            CargarClientes();
            CargarProductos();
            RefrescarGrid();
        }

        private void CargarClientes()
        {
            ClienteBD clienteBD = new ClienteBD();
            List<Cliente> clientes = clienteBD.ObtenerClientes();

            cmbClientes.DataSource = null;
            cmbClientes.DataSource = clientes;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "IdCliente";

            if (clientes.Count == 0)
                MessageBox.Show("No hay clientes activos. Debes crear un cliente antes de hacer una factura.");
        }

        private void CargarProductos()
        {
            ProductoBD productoBD = new ProductoBD();
            List<Producto> productos = productoBD.ObtenerProductos();

            cmbProductos.DataSource = null;
            cmbProductos.DataSource = productos;
            cmbProductos.DisplayMember = "NombreProducto";
            cmbProductos.ValueMember = "IdProducto";

            if (productos.Count == 0)
                MessageBox.Show("No hay productos activos. Debes crear un producto antes de hacer una factura.");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbClientes.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un cliente.");
                    return;
                }

                if (cmbProductos.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un producto.");
                    return;
                }

                int cantidad;

                if (!int.TryParse(txtCantidad.Text.Trim(), out cantidad))
                {
                    MessageBox.Show("La cantidad debe ser un número entero.");
                    txtCantidad.Focus();
                    return;
                }

                if (cantidad <= 0)
                {
                    MessageBox.Show("La cantidad debe ser mayor que 0.");
                    txtCantidad.Focus();
                    return;
                }

                Producto producto = (Producto)cmbProductos.SelectedItem;

                if (producto.Stock < cantidad)
                {
                    MessageBox.Show("No hay suficiente stock para este producto.\n\nStock disponible: " + producto.Stock);
                    return;
                }

                FacturaLinea lineaExistente = listaLineas.FirstOrDefault(l => l.IdProducto == producto.IdProducto);

                if (lineaExistente != null)
                {
                    int nuevaCantidad = lineaExistente.Cantidad + cantidad;

                    if (producto.Stock < nuevaCantidad)
                    {
                        MessageBox.Show("No hay suficiente stock para añadir más unidades.\n\nStock disponible: " + producto.Stock);
                        return;
                    }

                    lineaExistente.Cantidad = nuevaCantidad;
                    lineaExistente.TotalLinea = lineaExistente.Cantidad * lineaExistente.Precio;
                }
                else
                {
                    FacturaLinea linea = new FacturaLinea();
                    linea.IdProducto = producto.IdProducto;
                    linea.Cantidad = cantidad;
                    linea.Precio = producto.PrecioVenta;
                    linea.TotalLinea = cantidad * producto.PrecioVenta;

                    listaLineas.Add(linea);
                }

                cmbClientes.Enabled = false;
                RefrescarGrid();

                txtCantidad.Clear();
                txtCantidad.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido añadir la línea.\n\nDetalle: " + ex.Message);
            }
        }

        private void RefrescarGrid()
        {
            ProductoBD productoBD = new ProductoBD();
            List<Producto> productos = productoBD.ObtenerProductos();

            var listaMostrar = listaLineas.Select(l =>
            {
                Producto producto = productos.FirstOrDefault(p => p.IdProducto == l.IdProducto);

                return new
                {
                    IdProducto = l.IdProducto,
                    Producto = producto != null ? producto.NombreProducto : "Producto no encontrado",
                    Cantidad = l.Cantidad,
                    Precio = l.Precio,
                    TotalLinea = l.TotalLinea
                };
            }).ToList();

            dgvLineas.DataSource = null;
            dgvLineas.DataSource = listaMostrar;

            if (dgvLineas.Columns["IdProducto"] != null)
                dgvLineas.Columns["IdProducto"].Visible = false;

            if (dgvLineas.Columns["Producto"] != null)
                dgvLineas.Columns["Producto"].HeaderText = "Producto";

            if (dgvLineas.Columns["Cantidad"] != null)
                dgvLineas.Columns["Cantidad"].HeaderText = "Cantidad";

            if (dgvLineas.Columns["Precio"] != null)
            {
                dgvLineas.Columns["Precio"].HeaderText = "Precio";
                dgvLineas.Columns["Precio"].DefaultCellStyle.Format = "0.00 €";
            }

            if (dgvLineas.Columns["TotalLinea"] != null)
            {
                dgvLineas.Columns["TotalLinea"].HeaderText = "Total línea";
                dgvLineas.Columns["TotalLinea"].DefaultCellStyle.Format = "0.00 €";
            }

            dgvLineas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ActualizarTotal();

            if (listaLineas.Count == 0)
                cmbClientes.Enabled = true;
        }

        private void ActualizarTotal()
        {
            decimal total = listaLineas.Sum(l => l.TotalLinea);
            lblTotal.Text = total.ToString("0.00") + " €";
        }

        private void btnQuitarLinea_Click(object sender, EventArgs e)
        {
            if (dgvLineas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una línea.");
                return;
            }

            int idProducto = Convert.ToInt32(dgvLineas.CurrentRow.Cells["IdProducto"].Value);

            FacturaLinea linea = listaLineas.FirstOrDefault(l => l.IdProducto == idProducto);

            if (linea != null)
            {
                listaLineas.Remove(linea);
                RefrescarGrid();
            }
        }

        private bool ValidarFactura()
        {
            if (cmbClientes.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un cliente.");
                return false;
            }

            if (listaLineas.Count == 0)
            {
                MessageBox.Show("Añade al menos una línea a la factura.");
                return false;
            }

            decimal total = listaLineas.Sum(l => l.TotalLinea);

            if (total <= 0)
            {
                MessageBox.Show("El total de la factura debe ser mayor que 0.");
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFactura())
                    return;

                DialogResult respuesta = MessageBox.Show(
                    "¿Quieres guardar esta factura?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
                    return;

                FacturaBD facturaBD = new FacturaBD();
                ProductoBD productoBD = new ProductoBD();

                Factura factura = new Factura();
                factura.IdCliente = Convert.ToInt32(cmbClientes.SelectedValue);
                factura.Fecha = DateTime.Now;
                factura.Total = listaLineas.Sum(l => l.TotalLinea);
                factura.Activo = true;
                factura.NumeroFactura = facturaBD.ObtenerSiguienteNumeroFactura();

                int idFactura = facturaBD.InsertarFactura(factura);

                foreach (FacturaLinea linea in listaLineas)
                {
                    linea.IdFactura = idFactura;
                    facturaBD.InsertarLinea(linea);

                    productoBD.DescontarStock(linea.IdProducto, linea.Cantidad);
                }

                MessageBox.Show("Factura guardada correctamente.\n\nNúmero: " + factura.NumeroFactura);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido guardar la factura.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (listaLineas.Count > 0)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Hay líneas añadidas. ¿Seguro que quieres cerrar sin guardar?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta != DialogResult.Yes)
                    return;
            }

            this.Close();
        }
    }
}