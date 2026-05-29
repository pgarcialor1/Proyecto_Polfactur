namespace PolFactur.Formularios
{
    partial class FormPrincipal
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.clientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.proveedoresToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.facturasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usuariosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarSesionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlClientes = new System.Windows.Forms.Panel();
            this.lblClientesActivos = new System.Windows.Forms.Label();
            this.lblClientesTexto = new System.Windows.Forms.Label();
            this.pnlProductos = new System.Windows.Forms.Panel();
            this.lblProductosActivos = new System.Windows.Forms.Label();
            this.lblProductosTexto = new System.Windows.Forms.Label();
            this.pnlFacturas = new System.Windows.Forms.Panel();
            this.lblFacturasMes = new System.Windows.Forms.Label();
            this.lblFacturasTexto = new System.Windows.Forms.Label();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalMes = new System.Windows.Forms.Label();
            this.lblTotalTexto = new System.Windows.Forms.Label();
            this.lblAccesos = new System.Windows.Forms.Label();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnProveedores = new System.Windows.Forms.Button();
            this.btnProductos = new System.Windows.Forms.Button();
            this.btnFacturas = new System.Windows.Forms.Button();
            this.btnActualizarResumen = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatusUsuario = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusSeparador1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusBD = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusEspaciador = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusFecha = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTituloPrincipal = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.pnlClientes.SuspendLayout();
            this.pnlProductos.SuspendLayout();
            this.pnlFacturas.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clientesToolStripMenuItem,
            this.proveedoresToolStripMenuItem,
            this.productosToolStripMenuItem,
            this.facturasToolStripMenuItem,
            this.usuariosToolStripMenuItem,
            this.cerrarSesionToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(860, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // clientesToolStripMenuItem
            // 
            this.clientesToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            this.clientesToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.clientesToolStripMenuItem.Text = "Clientes";
            this.clientesToolStripMenuItem.Click += new System.EventHandler(this.clientesToolStripMenuItem_Click);
            // 
            // proveedoresToolStripMenuItem
            // 
            this.proveedoresToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.proveedoresToolStripMenuItem.Name = "proveedoresToolStripMenuItem";
            this.proveedoresToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.proveedoresToolStripMenuItem.Text = "Proveedores";
            this.proveedoresToolStripMenuItem.Click += new System.EventHandler(this.proveedoresToolStripMenuItem_Click);
            // 
            // productosToolStripMenuItem
            // 
            this.productosToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.productosToolStripMenuItem.Name = "productosToolStripMenuItem";
            this.productosToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.productosToolStripMenuItem.Text = "Productos";
            this.productosToolStripMenuItem.Click += new System.EventHandler(this.productosToolStripMenuItem_Click);
            // 
            // facturasToolStripMenuItem
            // 
            this.facturasToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.facturasToolStripMenuItem.Name = "facturasToolStripMenuItem";
            this.facturasToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.facturasToolStripMenuItem.Text = "Facturas";
            this.facturasToolStripMenuItem.Click += new System.EventHandler(this.facturasToolStripMenuItem_Click_1);
            // 
            // usuariosToolStripMenuItem
            // 
            this.usuariosToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            this.usuariosToolStripMenuItem.Size = new System.Drawing.Size(64, 20);
            this.usuariosToolStripMenuItem.Text = "Usuarios";
            this.usuariosToolStripMenuItem.Click += new System.EventHandler(this.usuariosToolStripMenuItem_Click);
            // 
            // cerrarSesionToolStripMenuItem
            // 
            this.cerrarSesionToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.cerrarSesionToolStripMenuItem.Name = "cerrarSesionToolStripMenuItem";
            this.cerrarSesionToolStripMenuItem.Size = new System.Drawing.Size(88, 20);
            this.cerrarSesionToolStripMenuItem.Text = "Cerrar sesión";
            this.cerrarSesionToolStripMenuItem.Click += new System.EventHandler(this.cerrarSesionToolStripMenuItem_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Location = new System.Drawing.Point(35, 45);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(420, 120);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 1;
            this.pictureBoxLogo.TabStop = false;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.DimGray;
            this.lblSubtitulo.Location = new System.Drawing.Point(42, 170);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(234, 20);
            this.lblSubtitulo.TabIndex = 3;
            this.lblSubtitulo.Text = "Sistema de gestión de facturación";
            // 
            // pnlClientes
            // 
            this.pnlClientes.BackColor = System.Drawing.Color.White;
            this.pnlClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlClientes.Controls.Add(this.lblClientesActivos);
            this.pnlClientes.Controls.Add(this.lblClientesTexto);
            this.pnlClientes.Location = new System.Drawing.Point(43, 200);
            this.pnlClientes.Name = "pnlClientes";
            this.pnlClientes.Size = new System.Drawing.Size(175, 95);
            this.pnlClientes.TabIndex = 4;
            // 
            // lblClientesActivos
            // 
            this.lblClientesActivos.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblClientesActivos.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblClientesActivos.Location = new System.Drawing.Point(3, 34);
            this.lblClientesActivos.Name = "lblClientesActivos";
            this.lblClientesActivos.Size = new System.Drawing.Size(167, 40);
            this.lblClientesActivos.TabIndex = 1;
            this.lblClientesActivos.Text = "0";
            this.lblClientesActivos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblClientesTexto
            // 
            this.lblClientesTexto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClientesTexto.ForeColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.lblClientesTexto.Location = new System.Drawing.Point(3, 10);
            this.lblClientesTexto.Name = "lblClientesTexto";
            this.lblClientesTexto.Size = new System.Drawing.Size(167, 20);
            this.lblClientesTexto.TabIndex = 0;
            this.lblClientesTexto.Text = "Clientes activos";
            this.lblClientesTexto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlProductos
            // 
            this.pnlProductos.BackColor = System.Drawing.Color.White;
            this.pnlProductos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProductos.Controls.Add(this.lblProductosActivos);
            this.pnlProductos.Controls.Add(this.lblProductosTexto);
            this.pnlProductos.Location = new System.Drawing.Point(238, 200);
            this.pnlProductos.Name = "pnlProductos";
            this.pnlProductos.Size = new System.Drawing.Size(175, 95);
            this.pnlProductos.TabIndex = 5;
            // 
            // lblProductosActivos
            // 
            this.lblProductosActivos.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblProductosActivos.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblProductosActivos.Location = new System.Drawing.Point(3, 34);
            this.lblProductosActivos.Name = "lblProductosActivos";
            this.lblProductosActivos.Size = new System.Drawing.Size(167, 40);
            this.lblProductosActivos.TabIndex = 1;
            this.lblProductosActivos.Text = "0";
            this.lblProductosActivos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblProductosTexto
            // 
            this.lblProductosTexto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProductosTexto.ForeColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.lblProductosTexto.Location = new System.Drawing.Point(3, 10);
            this.lblProductosTexto.Name = "lblProductosTexto";
            this.lblProductosTexto.Size = new System.Drawing.Size(167, 20);
            this.lblProductosTexto.TabIndex = 0;
            this.lblProductosTexto.Text = "Productos activos";
            this.lblProductosTexto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFacturas
            // 
            this.pnlFacturas.BackColor = System.Drawing.Color.White;
            this.pnlFacturas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFacturas.Controls.Add(this.lblFacturasMes);
            this.pnlFacturas.Controls.Add(this.lblFacturasTexto);
            this.pnlFacturas.Location = new System.Drawing.Point(433, 200);
            this.pnlFacturas.Name = "pnlFacturas";
            this.pnlFacturas.Size = new System.Drawing.Size(175, 95);
            this.pnlFacturas.TabIndex = 6;
            // 
            // lblFacturasMes
            // 
            this.lblFacturasMes.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblFacturasMes.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblFacturasMes.Location = new System.Drawing.Point(3, 34);
            this.lblFacturasMes.Name = "lblFacturasMes";
            this.lblFacturasMes.Size = new System.Drawing.Size(167, 40);
            this.lblFacturasMes.TabIndex = 1;
            this.lblFacturasMes.Text = "0";
            this.lblFacturasMes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFacturasTexto
            // 
            this.lblFacturasTexto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFacturasTexto.ForeColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.lblFacturasTexto.Location = new System.Drawing.Point(3, 10);
            this.lblFacturasTexto.Name = "lblFacturasTexto";
            this.lblFacturasTexto.Size = new System.Drawing.Size(167, 20);
            this.lblFacturasTexto.TabIndex = 0;
            this.lblFacturasTexto.Text = "Facturas del mes";
            this.lblFacturasTexto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.White;
            this.pnlTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotal.Controls.Add(this.lblTotalMes);
            this.pnlTotal.Controls.Add(this.lblTotalTexto);
            this.pnlTotal.Location = new System.Drawing.Point(628, 200);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(175, 95);
            this.pnlTotal.TabIndex = 7;
            // 
            // lblTotalMes
            // 
            this.lblTotalMes.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalMes.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblTotalMes.Location = new System.Drawing.Point(3, 38);
            this.lblTotalMes.Name = "lblTotalMes";
            this.lblTotalMes.Size = new System.Drawing.Size(167, 35);
            this.lblTotalMes.TabIndex = 1;
            this.lblTotalMes.Text = "0,00 €";
            this.lblTotalMes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalTexto
            // 
            this.lblTotalTexto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalTexto.ForeColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.lblTotalTexto.Location = new System.Drawing.Point(3, 10);
            this.lblTotalTexto.Name = "lblTotalTexto";
            this.lblTotalTexto.Size = new System.Drawing.Size(167, 20);
            this.lblTotalTexto.TabIndex = 0;
            this.lblTotalTexto.Text = "Total del mes";
            this.lblTotalTexto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAccesos
            // 
            this.lblAccesos.AutoSize = true;
            this.lblAccesos.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAccesos.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblAccesos.Location = new System.Drawing.Point(40, 335);
            this.lblAccesos.Name = "lblAccesos";
            this.lblAccesos.Size = new System.Drawing.Size(148, 25);
            this.lblAccesos.TabIndex = 8;
            this.lblAccesos.Text = "Accesos rápidos";
            // 
            // btnClientes
            // 
            this.btnClientes.BackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnClientes.FlatAppearance.BorderSize = 0;
            this.btnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClientes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClientes.ForeColor = System.Drawing.Color.White;
            this.btnClientes.Location = new System.Drawing.Point(45, 380);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(160, 60);
            this.btnClientes.TabIndex = 9;
            this.btnClientes.Text = "Clientes";
            this.btnClientes.UseVisualStyleBackColor = false;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // btnProveedores
            // 
            this.btnProveedores.BackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnProveedores.FlatAppearance.BorderSize = 0;
            this.btnProveedores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProveedores.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnProveedores.ForeColor = System.Drawing.Color.White;
            this.btnProveedores.Location = new System.Drawing.Point(235, 380);
            this.btnProveedores.Name = "btnProveedores";
            this.btnProveedores.Size = new System.Drawing.Size(160, 60);
            this.btnProveedores.TabIndex = 10;
            this.btnProveedores.Text = "Proveedores";
            this.btnProveedores.UseVisualStyleBackColor = false;
            this.btnProveedores.Click += new System.EventHandler(this.btnProveedores_Click);
            // 
            // btnProductos
            // 
            this.btnProductos.BackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnProductos.FlatAppearance.BorderSize = 0;
            this.btnProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnProductos.ForeColor = System.Drawing.Color.White;
            this.btnProductos.Location = new System.Drawing.Point(425, 380);
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.Size = new System.Drawing.Size(160, 60);
            this.btnProductos.TabIndex = 11;
            this.btnProductos.Text = "Productos";
            this.btnProductos.UseVisualStyleBackColor = false;
            this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);
            // 
            // btnFacturas
            // 
            this.btnFacturas.BackColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnFacturas.FlatAppearance.BorderSize = 0;
            this.btnFacturas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFacturas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFacturas.ForeColor = System.Drawing.Color.White;
            this.btnFacturas.Location = new System.Drawing.Point(615, 380);
            this.btnFacturas.Name = "btnFacturas";
            this.btnFacturas.Size = new System.Drawing.Size(160, 60);
            this.btnFacturas.TabIndex = 12;
            this.btnFacturas.Text = "Facturas";
            this.btnFacturas.UseVisualStyleBackColor = false;
            this.btnFacturas.Click += new System.EventHandler(this.btnFacturas_Click);
            // 
            // btnActualizarResumen
            // 
            this.btnActualizarResumen.BackColor = System.Drawing.Color.White;
            this.btnActualizarResumen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnActualizarResumen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizarResumen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActualizarResumen.ForeColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.btnActualizarResumen.Location = new System.Drawing.Point(610, 70);
            this.btnActualizarResumen.Name = "btnActualizarResumen";
            this.btnActualizarResumen.Size = new System.Drawing.Size(165, 35);
            this.btnActualizarResumen.TabIndex = 13;
            this.btnActualizarResumen.Text = "Actualizar resumen";
            this.btnActualizarResumen.UseVisualStyleBackColor = false;
            this.btnActualizarResumen.Click += new System.EventHandler(this.btnActualizarResumen_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusUsuario,
            this.lblStatusSeparador1,
            this.lblStatusBD,
            this.lblStatusEspaciador,
            this.lblStatusFecha});
            this.statusStrip1.Location = new System.Drawing.Point(0, 478);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(860, 22);
            this.statusStrip1.TabIndex = 14;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatusUsuario
            // 
            this.lblStatusUsuario.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblStatusUsuario.Name = "lblStatusUsuario";
            this.lblStatusUsuario.Size = new System.Drawing.Size(129, 17);
            this.lblStatusUsuario.Text = "Usuario: Administrador";
            this.lblStatusUsuario.Click += new System.EventHandler(this.lblStatusUsuario_Click);
            // 
            // lblStatusSeparador1
            // 
            this.lblStatusSeparador1.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatusSeparador1.Name = "lblStatusSeparador1";
            this.lblStatusSeparador1.Size = new System.Drawing.Size(10, 17);
            this.lblStatusSeparador1.Text = "|";
            // 
            // lblStatusBD
            // 
            this.lblStatusBD.ForeColor = System.Drawing.Color.FromArgb(1, 151, 254);
            this.lblStatusBD.Name = "lblStatusBD";
            this.lblStatusBD.Size = new System.Drawing.Size(142, 17);
            this.lblStatusBD.Text = "Base de datos: Conectada";
            // 
            // lblStatusEspaciador
            // 
            this.lblStatusEspaciador.Name = "lblStatusEspaciador";
            this.lblStatusEspaciador.Size = new System.Drawing.Size(462, 17);
            this.lblStatusEspaciador.Spring = true;
            // 
            // lblStatusFecha
            // 
            this.lblStatusFecha.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatusFecha.Name = "lblStatusFecha";
            this.lblStatusFecha.Size = new System.Drawing.Size(102, 17);
            this.lblStatusFecha.Text = "Fecha: 27/04/2026";
            // 
            // lblTituloPrincipal
            // 
            this.lblTituloPrincipal.AutoSize = true;
            this.lblTituloPrincipal.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTituloPrincipal.ForeColor = System.Drawing.Color.FromArgb(45, 33, 214);
            this.lblTituloPrincipal.Location = new System.Drawing.Point(35, 55);
            this.lblTituloPrincipal.Name = "lblTituloPrincipal";
            this.lblTituloPrincipal.Size = new System.Drawing.Size(180, 45);
            this.lblTituloPrincipal.TabIndex = 2;
            this.lblTituloPrincipal.Text = "PolFactur";
            this.lblTituloPrincipal.Visible = false;
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.ClientSize = new System.Drawing.Size(860, 500);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnActualizarResumen);
            this.Controls.Add(this.btnFacturas);
            this.Controls.Add(this.btnProductos);
            this.Controls.Add(this.btnProveedores);
            this.Controls.Add(this.btnClientes);
            this.Controls.Add(this.lblAccesos);
            this.Controls.Add(this.pnlTotal);
            this.Controls.Add(this.pnlFacturas);
            this.Controls.Add(this.pnlProductos);
            this.Controls.Add(this.pnlClientes);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTituloPrincipal);
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PolFactur";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormPrincipal_FormClosed_1);
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.pnlClientes.ResumeLayout(false);
            this.pnlProductos.ResumeLayout(false);
            this.pnlFacturas.ResumeLayout(false);
            this.pnlTotal.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem proveedoresToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem facturasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usuariosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cerrarSesionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label lblSubtitulo;

        private System.Windows.Forms.Panel pnlClientes;
        private System.Windows.Forms.Panel pnlProductos;
        private System.Windows.Forms.Panel pnlFacturas;
        private System.Windows.Forms.Panel pnlTotal;

        private System.Windows.Forms.Label lblClientesTexto;
        private System.Windows.Forms.Label lblProductosTexto;
        private System.Windows.Forms.Label lblFacturasTexto;
        private System.Windows.Forms.Label lblTotalTexto;

        private System.Windows.Forms.Label lblClientesActivos;
        private System.Windows.Forms.Label lblProductosActivos;
        private System.Windows.Forms.Label lblFacturasMes;
        private System.Windows.Forms.Label lblTotalMes;

        private System.Windows.Forms.Label lblAccesos;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnProveedores;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Button btnFacturas;
        private System.Windows.Forms.Button btnActualizarResumen;

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusUsuario;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusSeparador1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusBD;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusEspaciador;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusFecha;
        private System.Windows.Forms.Label lblTituloPrincipal;
    }
}