using CrystalDecisions.CrystalReports.Engine;
using PolFactur.BD;
using PolFactur.Clases;
using PolFactur.Informes;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace PolFactur.Formularios
{
    public partial class FormVerFactura : Form
    {
        private int idFactura;
        private ReportDocument reporte;

        public FormVerFactura(int idFacturaRecibido)
        {
            InitializeComponent();
            idFactura = idFacturaRecibido;
        }

        private void FormVerFactura_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            try
            {
                this.WindowState = FormWindowState.Maximized;
                this.Text = "Vista previa de factura";

                FacturaBD facturaBD = new FacturaBD();

                DataTable dtCabecera = facturaBD.ObtenerCabeceraFactura(idFactura);
                DataTable dtLineas = facturaBD.ObtenerLineasFactura(idFactura);

                if (dtCabecera.Rows.Count == 0)
                {
                    MessageBox.Show("No se han encontrado datos de cabecera para esta factura.");
                    this.Close();
                    return;
                }

                if (dtLineas.Rows.Count == 0)
                {
                    MessageBox.Show("No se han encontrado líneas para esta factura.");
                    this.Close();
                    return;
                }

                Facturads ds = new Facturads();

                foreach (DataRow row in dtCabecera.Rows)
                {
                    ds.FacturaCabecera.ImportRow(row);
                }

                foreach (DataRow row in dtLineas.Rows)
                {
                    ds.FacturaLineas.ImportRow(row);
                }

                reporte = new ReportDocument();

                string rutaReporte = Path.Combine(Application.StartupPath, "Informes", "FacturaReport.rpt");

                if (!File.Exists(rutaReporte))
                {
                    MessageBox.Show("No se ha encontrado el informe:\n\n" + rutaReporte);
                    this.Close();
                    return;
                }

                reporte.Load(rutaReporte);

                reporte.Database.Tables["FacturaCabecera"]
                    .SetDataSource(ds.Tables["FacturaCabecera"]);

                reporte.Database.Tables["FacturaLineas"]
                    .SetDataSource(ds.Tables["FacturaLineas"]);

                crystalReportViewer1.ReportSource = reporte;
                crystalReportViewer1.Dock = DockStyle.Fill;
                crystalReportViewer1.ShowCloseButton = false;
                crystalReportViewer1.ShowGroupTreeButton = false;
                crystalReportViewer1.ShowParameterPanelButton = false;
                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;

                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido abrir la vista previa de la factura.\n\nDetalle: " + ex.Message);
                this.Close();
            }
        }

        private void FormVerFactura_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (reporte != null)
            {
                reporte.Close();
                reporte.Dispose();
            }
        }
    }
}