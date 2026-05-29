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
    public partial class FormFacturas : Form
    {
        private List<Factura> listaFacturasActual = new List<Factura>();
        private List<Factura> listaFacturasMostradas = new List<Factura>();
        private string rolUsuario = "Administrador";
        private bool filtroFechaAplicado = false;

        public FormFacturas()
        {
            InitializeComponent();
        }

        public FormFacturas(string rol)
        {
            InitializeComponent();
            rolUsuario = rol;
        }

        private void FormFacturas_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);

            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;

            CargarTodasLasFacturas();
        }

        private void CargarTodasLasFacturas()
        {
            FacturaBD facturaBD = new FacturaBD();
            listaFacturasActual = facturaBD.ObtenerFacturas();
            filtroFechaAplicado = false;

            AplicarFiltroFacturas();
            ConfigurarTabla();
            ActualizarBotonesEstado();
        }

        private void CargarFacturasPorFecha()
        {
            FacturaBD facturaBD = new FacturaBD();
            listaFacturasActual = facturaBD.ObtenerFacturasPorFecha(dtpDesde.Value, dtpHasta.Value);
            filtroFechaAplicado = true;

            AplicarFiltroFacturas();
            ConfigurarTabla();
            ActualizarBotonesEstado();
        }

        private void ConfigurarTabla()
        {
            dgvFacturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.MultiSelect = false;
            dgvFacturas.ReadOnly = true;
            dgvFacturas.AllowUserToAddRows = false;
        }

        private void AplicarFiltroFacturas()
        {
            string textoBusqueda = NormalizarTexto(txtBuscar.Text);

            if (textoBusqueda == "")
            {
                listaFacturasMostradas = listaFacturasActual;
            }
            else
            {
                listaFacturasMostradas = listaFacturasActual
                    .Where(f =>
                        NormalizarTexto(f.NumeroFactura).Contains(textoBusqueda) ||
                        NormalizarTexto(f.Cliente).Contains(textoBusqueda) ||
                        NormalizarTexto(f.Estado).Contains(textoBusqueda) ||
                        NormalizarTexto(f.Total.ToString()).Contains(textoBusqueda)
                    )
                    .ToList();
            }

            dgvFacturas.DataSource = null;
            dgvFacturas.DataSource = listaFacturasMostradas;

            FormatearTablaFacturas();
            ActualizarResumenFacturas();
        }

        private void ActualizarResumenFacturas()
        {
            int totalFacturas = listaFacturasMostradas.Count;

            int totalEmitidas = listaFacturasMostradas.Count(f => f.Estado == "Emitida");
            int totalPagadas = listaFacturasMostradas.Count(f => f.Estado == "Pagada");
            int totalAnuladas = listaFacturasMostradas.Count(f => f.Estado == "Anulada");

            decimal totalFacturado = listaFacturasMostradas
                .Where(f => f.Estado != "Anulada")
                .Sum(f => f.Total);

            decimal totalRecaudado = listaFacturasMostradas
                .Where(f => f.Estado == "Pagada")
                .Sum(f => f.Total);

            decimal totalPendiente = listaFacturasMostradas
                .Where(f => f.Estado == "Emitida")
                .Sum(f => f.Total);

            decimal totalAnulado = listaFacturasMostradas
                .Where(f => f.Estado == "Anulada")
                .Sum(f => f.Total);

            lblResumenTotal.Text = "Total facturas: " + totalFacturas;
            lblResumenEmitidas.Text = "Emitidas: " + totalEmitidas;
            lblResumenPagadas.Text = "Pagadas: " + totalPagadas;
            lblResumenAnuladas.Text = "Anuladas: " + totalAnuladas;

            lblResumenFacturado.Text = "Total facturado: " + totalFacturado.ToString("0.00 €");
            lblResumenRecaudado.Text = "Recaudado: " + totalRecaudado.ToString("0.00 €");
            lblResumenPendiente.Text = "Pendiente cobro: " + totalPendiente.ToString("0.00 €");
            lblResumenAnulado.Text = "Importe anulado: " + totalAnulado.ToString("0.00 €");
        }

        private void FormatearTablaFacturas()
        {
            if (dgvFacturas.Columns["IdFactura"] != null)
                dgvFacturas.Columns["IdFactura"].Visible = false;

            if (dgvFacturas.Columns["IdCliente"] != null)
                dgvFacturas.Columns["IdCliente"].Visible = false;

            if (dgvFacturas.Columns["Activo"] != null)
                dgvFacturas.Columns["Activo"].Visible = false;

            if (dgvFacturas.Columns["NumeroFactura"] != null)
                dgvFacturas.Columns["NumeroFactura"].HeaderText = "Número";

            if (dgvFacturas.Columns["Cliente"] != null)
                dgvFacturas.Columns["Cliente"].HeaderText = "Cliente";

            if (dgvFacturas.Columns["Fecha"] != null)
            {
                dgvFacturas.Columns["Fecha"].HeaderText = "Fecha";
                dgvFacturas.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvFacturas.Columns["Total"] != null)
            {
                dgvFacturas.Columns["Total"].HeaderText = "Total";
                dgvFacturas.Columns["Total"].DefaultCellStyle.Format = "0.00 €";
            }

            if (dgvFacturas.Columns["Estado"] != null)
                dgvFacturas.Columns["Estado"].HeaderText = "Estado";
        }

        private void ActualizarBotonesEstado()
        {
            btnMarcarPagada.Enabled = false;
            btnAnular.Enabled = false;
            btnCambiarEmitida.Enabled = false;

            if (dgvFacturas.CurrentRow != null)
            {
                Factura facturaSeleccionada = dgvFacturas.CurrentRow.DataBoundItem as Factura;

                if (facturaSeleccionada != null)
                {
                    if (facturaSeleccionada.Estado == "Emitida")
                    {
                        btnMarcarPagada.Enabled = true;
                        btnAnular.Enabled = true;
                        btnCambiarEmitida.Enabled = false;
                    }
                    else if (facturaSeleccionada.Estado == "Pagada")
                    {
                        btnMarcarPagada.Enabled = false;
                        btnAnular.Enabled = true;
                        btnCambiarEmitida.Enabled = true;
                    }
                    else if (facturaSeleccionada.Estado == "Anulada")
                    {
                        btnMarcarPagada.Enabled = false;
                        btnAnular.Enabled = false;
                        btnCambiarEmitida.Enabled = true;
                    }
                }
            }

            if (rolUsuario == "Usuario")
            {
                btnAnular.Enabled = false;
                btnCambiarEmitida.Enabled = false;
            }

            AplicarEstiloBotonPrincipal(btnNueva);
            AplicarEstiloBotonPrincipal(btnVerDetalle);
            AplicarEstiloBotonSecundario(btnMarcarPagada);
            AplicarEstiloBotonPeligro(btnAnular);
            AplicarEstiloBotonSecundario(btnCambiarEmitida);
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

        private Factura ObtenerFacturaSeleccionada()
        {
            if (dgvFacturas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una factura.");
                return null;
            }

            return dgvFacturas.CurrentRow.DataBoundItem as Factura;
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

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha desde no puede ser mayor que la fecha hasta.");
                return;
            }

            CargarFacturasPorFecha();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroFacturas();
            ActualizarBotonesEstado();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            AplicarFiltroFacturas();
            ActualizarBotonesEstado();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            AplicarFiltroFacturas();
            ActualizarBotonesEstado();
        }

        private void dgvFacturas_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarBotonesEstado();
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            FormFactura formFactura = new FormFactura();
            formFactura.ShowDialog();

            if (filtroFechaAplicado)
                CargarFacturasPorFecha();
            else
                CargarTodasLasFacturas();
        }

        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            Factura facturaSeleccionada = ObtenerFacturaSeleccionada();

            if (facturaSeleccionada == null)
                return;

            FormDetalleFactura detalle = new FormDetalleFactura(facturaSeleccionada.IdFactura);
            detalle.ShowDialog();

            if (filtroFechaAplicado)
                CargarFacturasPorFecha();
            else
                CargarTodasLasFacturas();
        }

        private void btnMarcarPagada_Click(object sender, EventArgs e)
        {
            Factura facturaSeleccionada = ObtenerFacturaSeleccionada();

            if (facturaSeleccionada == null)
                return;

            if (facturaSeleccionada.Estado == "Pagada")
            {
                MessageBox.Show("Esta factura ya está marcada como pagada.");
                return;
            }

            if (facturaSeleccionada.Estado == "Anulada")
            {
                MessageBox.Show("No se puede marcar como pagada una factura anulada.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Quieres marcar esta factura como pagada?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                FacturaBD facturaBD = new FacturaBD();
                facturaBD.MarcarFacturaComoPagada(facturaSeleccionada.IdFactura);

                MessageBox.Show("Factura marcada como pagada.");

                if (filtroFechaAplicado)
                    CargarFacturasPorFecha();
                else
                    CargarTodasLasFacturas();
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (rolUsuario == "Usuario")
            {
                MessageBox.Show("No tienes permisos para anular facturas.");
                return;
            }

            Factura facturaSeleccionada = ObtenerFacturaSeleccionada();

            if (facturaSeleccionada == null)
                return;

            if (facturaSeleccionada.Estado == "Anulada")
            {
                MessageBox.Show("Esta factura ya está anulada.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres anular esta factura?\n\nSe devolverá el stock de los productos.",
                "Confirmar anulación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    FacturaBD facturaBD = new FacturaBD();
                    ProductoBD productoBD = new ProductoBD();

                    List<FacturaLinea> lineas = facturaBD.ObtenerLineasFacturaStock(facturaSeleccionada.IdFactura);

                    foreach (FacturaLinea linea in lineas)
                    {
                        productoBD.SumarStock(linea.IdProducto, linea.Cantidad);
                    }

                    facturaBD.AnularFactura(facturaSeleccionada.IdFactura);

                    MessageBox.Show("Factura anulada correctamente y stock devuelto.");

                    if (filtroFechaAplicado)
                        CargarFacturasPorFecha();
                    else
                        CargarTodasLasFacturas();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se ha podido anular la factura.\n\nDetalle: " + ex.Message);
                }
            }
        }

        private void btnCambiarEmitida_Click(object sender, EventArgs e)
        {
            if (rolUsuario == "Usuario")
            {
                MessageBox.Show("No tienes permisos para cambiar facturas a emitida.");
                return;
            }

            Factura facturaSeleccionada = ObtenerFacturaSeleccionada();

            if (facturaSeleccionada == null)
                return;

            if (facturaSeleccionada.Estado == "Emitida")
            {
                MessageBox.Show("Esta factura ya está en estado emitida.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Quieres cambiar esta factura al estado emitida?",
                "Confirmar cambio de estado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    FacturaBD facturaBD = new FacturaBD();
                    ProductoBD productoBD = new ProductoBD();

                    if (facturaSeleccionada.Estado == "Anulada")
                    {
                        List<FacturaLinea> lineas = facturaBD.ObtenerLineasFacturaStock(facturaSeleccionada.IdFactura);

                        foreach (FacturaLinea linea in lineas)
                        {
                            int stockActual = productoBD.ObtenerStock(linea.IdProducto);

                            if (stockActual < linea.Cantidad)
                            {
                                MessageBox.Show(
                                    "No se puede cambiar a emitida porque no hay stock suficiente en uno de los productos.\n\n" +
                                    "Stock actual: " + stockActual + "\n" +
                                    "Cantidad necesaria: " + linea.Cantidad
                                );

                                return;
                            }
                        }

                        foreach (FacturaLinea linea in lineas)
                        {
                            productoBD.DescontarStock(linea.IdProducto, linea.Cantidad);
                        }
                    }

                    facturaBD.CambiarFacturaAEmitida(facturaSeleccionada.IdFactura);

                    MessageBox.Show("Factura cambiada a emitida correctamente.");

                    if (filtroFechaAplicado)
                        CargarFacturasPorFecha();
                    else
                        CargarTodasLasFacturas();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se ha podido cambiar el estado de la factura.\n\nDetalle: " + ex.Message);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}