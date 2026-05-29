namespace PolFactur.Formularios
{
    partial class FormFacturas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvFacturas = new System.Windows.Forms.DataGridView();
            this.btnNueva = new System.Windows.Forms.Button();
            this.btnVerDetalle = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblDesde = new System.Windows.Forms.Label();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnMarcarPagada = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.btnCambiarEmitida = new System.Windows.Forms.Button();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblResumenTotal = new System.Windows.Forms.Label();
            this.lblResumenEmitidas = new System.Windows.Forms.Label();
            this.lblResumenPagadas = new System.Windows.Forms.Label();
            this.lblResumenAnuladas = new System.Windows.Forms.Label();
            this.lblResumenFacturado = new System.Windows.Forms.Label();
            this.lblResumenRecaudado = new System.Windows.Forms.Label();
            this.lblResumenPendiente = new System.Windows.Forms.Label();
            this.lblResumenAnulado = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblTitulo.Location = new System.Drawing.Point(24, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(256, 37);
            this.lblTitulo.TabIndex = 16;
            this.lblTitulo.Text = "Gestión de facturas";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblBuscar.Location = new System.Drawing.Point(28, 82);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(49, 15);
            this.lblBuscar.TabIndex = 12;
            this.lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Location = new System.Drawing.Point(85, 78);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(360, 23);
            this.txtBuscar.TabIndex = 13;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(465, 75);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(95, 30);
            this.btnBuscar.TabIndex = 14;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.DimGray;
            this.btnLimpiar.Location = new System.Drawing.Point(575, 75);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(95, 30);
            this.btnLimpiar.TabIndex = 15;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDesde.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblDesde.Location = new System.Drawing.Point(28, 125);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(45, 15);
            this.lblDesde.TabIndex = 4;
            this.lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(85, 121);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(140, 23);
            this.dtpDesde.TabIndex = 6;
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHasta.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblHasta.Location = new System.Drawing.Point(250, 125);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(43, 15);
            this.lblHasta.TabIndex = 5;
            this.lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(305, 121);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(140, 23);
            this.dtpHasta.TabIndex = 7;
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.BackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnFiltrar.FlatAppearance.BorderSize = 0;
            this.btnFiltrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFiltrar.ForeColor = System.Drawing.Color.White;
            this.btnFiltrar.Location = new System.Drawing.Point(465, 117);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(95, 30);
            this.btnFiltrar.TabIndex = 8;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // lblResumenTotal
            // 
            this.lblResumenTotal.AutoSize = true;
            this.lblResumenTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumenTotal.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumenTotal.Location = new System.Drawing.Point(28, 158);
            this.lblResumenTotal.Name = "lblResumenTotal";
            this.lblResumenTotal.Size = new System.Drawing.Size(98, 15);
            this.lblResumenTotal.TabIndex = 17;
            this.lblResumenTotal.Text = "Total facturas: 0";
            // 
            // lblResumenEmitidas
            // 
            this.lblResumenEmitidas.AutoSize = true;
            this.lblResumenEmitidas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumenEmitidas.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumenEmitidas.Location = new System.Drawing.Point(170, 158);
            this.lblResumenEmitidas.Name = "lblResumenEmitidas";
            this.lblResumenEmitidas.Size = new System.Drawing.Size(68, 15);
            this.lblResumenEmitidas.TabIndex = 18;
            this.lblResumenEmitidas.Text = "Emitidas: 0";
            // 
            // lblResumenPagadas
            // 
            this.lblResumenPagadas.AutoSize = true;
            this.lblResumenPagadas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumenPagadas.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumenPagadas.Location = new System.Drawing.Point(285, 158);
            this.lblResumenPagadas.Name = "lblResumenPagadas";
            this.lblResumenPagadas.Size = new System.Drawing.Size(69, 15);
            this.lblResumenPagadas.TabIndex = 19;
            this.lblResumenPagadas.Text = "Pagadas: 0";
            // 
            // lblResumenAnuladas
            // 
            this.lblResumenAnuladas.AutoSize = true;
            this.lblResumenAnuladas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumenAnuladas.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumenAnuladas.Location = new System.Drawing.Point(400, 158);
            this.lblResumenAnuladas.Name = "lblResumenAnuladas";
            this.lblResumenAnuladas.Size = new System.Drawing.Size(74, 15);
            this.lblResumenAnuladas.TabIndex = 20;
            this.lblResumenAnuladas.Text = "Anuladas: 0";
            // 
            // lblResumenFacturado
            // 
            this.lblResumenFacturado.AutoSize = true;
            this.lblResumenFacturado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumenFacturado.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumenFacturado.Location = new System.Drawing.Point(28, 181);
            this.lblResumenFacturado.Name = "lblResumenFacturado";
            this.lblResumenFacturado.Size = new System.Drawing.Size(118, 15);
            this.lblResumenFacturado.TabIndex = 21;
            this.lblResumenFacturado.Text = "Total facturado: 0 €";
            // 
            // lblResumenRecaudado
            // 
            this.lblResumenRecaudado.AutoSize = true;
            this.lblResumenRecaudado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumenRecaudado.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumenRecaudado.Location = new System.Drawing.Point(250, 181);
            this.lblResumenRecaudado.Name = "lblResumenRecaudado";
            this.lblResumenRecaudado.Size = new System.Drawing.Size(112, 15);
            this.lblResumenRecaudado.TabIndex = 22;
            this.lblResumenRecaudado.Text = "Recaudado: 0 €";
            // 
            // lblResumenPendiente
            // 
            this.lblResumenPendiente.AutoSize = true;
            this.lblResumenPendiente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumenPendiente.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumenPendiente.Location = new System.Drawing.Point(430, 181);
            this.lblResumenPendiente.Name = "lblResumenPendiente";
            this.lblResumenPendiente.Size = new System.Drawing.Size(127, 15);
            this.lblResumenPendiente.TabIndex = 23;
            this.lblResumenPendiente.Text = "Pendiente cobro: 0 €";
            // 
            // lblResumenAnulado
            // 
            this.lblResumenAnulado.AutoSize = true;
            this.lblResumenAnulado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumenAnulado.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumenAnulado.Location = new System.Drawing.Point(650, 181);
            this.lblResumenAnulado.Name = "lblResumenAnulado";
            this.lblResumenAnulado.Size = new System.Drawing.Size(107, 15);
            this.lblResumenAnulado.TabIndex = 24;
            this.lblResumenAnulado.Text = "Importe anulado: 0 €";
            // 
            // dgvFacturas
            // 
            this.dgvFacturas.AllowUserToAddRows = false;
            this.dgvFacturas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFacturas.BackgroundColor = System.Drawing.Color.White;
            this.dgvFacturas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFacturas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvFacturas.ColumnHeadersHeight = 38;
            this.dgvFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvFacturas.EnableHeadersVisualStyles = false;
            this.dgvFacturas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.dgvFacturas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvFacturas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvFacturas.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvFacturas.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.dgvFacturas.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvFacturas.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvFacturas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.dgvFacturas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvFacturas.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.dgvFacturas.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvFacturas.Location = new System.Drawing.Point(27, 210);
            this.dgvFacturas.MultiSelect = false;
            this.dgvFacturas.Name = "dgvFacturas";
            this.dgvFacturas.ReadOnly = true;
            this.dgvFacturas.RowHeadersVisible = false;
            this.dgvFacturas.RowHeadersWidth = 62;
            this.dgvFacturas.RowTemplate.Height = 34;
            this.dgvFacturas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFacturas.Size = new System.Drawing.Size(920, 340);
            this.dgvFacturas.TabIndex = 0;
            this.dgvFacturas.SelectionChanged += new System.EventHandler(this.dgvFacturas_SelectionChanged);
            // 
            // btnNueva
            // 
            this.btnNueva.BackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnNueva.FlatAppearance.BorderSize = 0;
            this.btnNueva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNueva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNueva.ForeColor = System.Drawing.Color.White;
            this.btnNueva.Location = new System.Drawing.Point(970, 210);
            this.btnNueva.Name = "btnNueva";
            this.btnNueva.Size = new System.Drawing.Size(145, 40);
            this.btnNueva.TabIndex = 1;
            this.btnNueva.Text = "Nueva";
            this.btnNueva.UseVisualStyleBackColor = false;
            this.btnNueva.Click += new System.EventHandler(this.btnNueva_Click);
            // 
            // btnVerDetalle
            // 
            this.btnVerDetalle.BackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnVerDetalle.FlatAppearance.BorderSize = 0;
            this.btnVerDetalle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerDetalle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVerDetalle.ForeColor = System.Drawing.Color.White;
            this.btnVerDetalle.Location = new System.Drawing.Point(970, 263);
            this.btnVerDetalle.Name = "btnVerDetalle";
            this.btnVerDetalle.Size = new System.Drawing.Size(145, 40);
            this.btnVerDetalle.TabIndex = 2;
            this.btnVerDetalle.Text = "Ver detalle";
            this.btnVerDetalle.UseVisualStyleBackColor = false;
            this.btnVerDetalle.Click += new System.EventHandler(this.btnVerDetalle_Click);
            // 
            // btnMarcarPagada
            // 
            this.btnMarcarPagada.BackColor = System.Drawing.Color.White;
            this.btnMarcarPagada.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnMarcarPagada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarcarPagada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMarcarPagada.ForeColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnMarcarPagada.Location = new System.Drawing.Point(970, 316);
            this.btnMarcarPagada.Name = "btnMarcarPagada";
            this.btnMarcarPagada.Size = new System.Drawing.Size(145, 40);
            this.btnMarcarPagada.TabIndex = 9;
            this.btnMarcarPagada.Text = "Marcar pagada";
            this.btnMarcarPagada.UseVisualStyleBackColor = false;
            this.btnMarcarPagada.Click += new System.EventHandler(this.btnMarcarPagada_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.BackColor = System.Drawing.Color.White;
            this.btnAnular.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(160, 60, 60);
            this.btnAnular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnular.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAnular.ForeColor = System.Drawing.Color.FromArgb(160, 60, 60);
            this.btnAnular.Location = new System.Drawing.Point(970, 369);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(145, 40);
            this.btnAnular.TabIndex = 10;
            this.btnAnular.Text = "Anular";
            this.btnAnular.UseVisualStyleBackColor = false;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // btnCambiarEmitida
            // 
            this.btnCambiarEmitida.BackColor = System.Drawing.Color.White;
            this.btnCambiarEmitida.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnCambiarEmitida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarEmitida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCambiarEmitida.ForeColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnCambiarEmitida.Location = new System.Drawing.Point(970, 422);
            this.btnCambiarEmitida.Name = "btnCambiarEmitida";
            this.btnCambiarEmitida.Size = new System.Drawing.Size(145, 40);
            this.btnCambiarEmitida.TabIndex = 11;
            this.btnCambiarEmitida.Text = "Cambiar a emitida";
            this.btnCambiarEmitida.UseVisualStyleBackColor = false;
            this.btnCambiarEmitida.Click += new System.EventHandler(this.btnCambiarEmitida_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.White;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.DimGray;
            this.btnCerrar.Location = new System.Drawing.Point(970, 510);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(145, 40);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // FormFacturas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.ClientSize = new System.Drawing.Size(1140, 575);
            this.Controls.Add(this.lblResumenAnulado);
            this.Controls.Add(this.lblResumenPendiente);
            this.Controls.Add(this.lblResumenRecaudado);
            this.Controls.Add(this.lblResumenFacturado);
            this.Controls.Add(this.lblResumenAnuladas);
            this.Controls.Add(this.lblResumenPagadas);
            this.Controls.Add(this.lblResumenEmitidas);
            this.Controls.Add(this.lblResumenTotal);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.btnCambiarEmitida);
            this.Controls.Add(this.btnAnular);
            this.Controls.Add(this.btnMarcarPagada);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.dtpHasta);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.lblDesde);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnVerDetalle);
            this.Controls.Add(this.btnNueva);
            this.Controls.Add(this.dgvFacturas);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormFacturas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Facturas";
            this.Load += new System.EventHandler(this.FormFacturas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvFacturas;
        private System.Windows.Forms.Button btnNueva;
        private System.Windows.Forms.Button btnVerDetalle;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnMarcarPagada;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Button btnCambiarEmitida;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblResumenTotal;
        private System.Windows.Forms.Label lblResumenEmitidas;
        private System.Windows.Forms.Label lblResumenPagadas;
        private System.Windows.Forms.Label lblResumenAnuladas;
        private System.Windows.Forms.Label lblResumenFacturado;
        private System.Windows.Forms.Label lblResumenRecaudado;
        private System.Windows.Forms.Label lblResumenPendiente;
        private System.Windows.Forms.Label lblResumenAnulado;
    }
}