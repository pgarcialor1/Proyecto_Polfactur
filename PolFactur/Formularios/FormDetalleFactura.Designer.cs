namespace PolFactur.Formularios
{
    partial class FormDetalleFactura
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.lblNumeroTexto = new System.Windows.Forms.Label();
            this.lblClienteTexto = new System.Windows.Forms.Label();
            this.lblFechaTexto = new System.Windows.Forms.Label();
            this.lblTotalTexto = new System.Windows.Forms.Label();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dgvLineas = new System.Windows.Forms.DataGridView();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLineas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNumeroTexto
            // 
            this.lblNumeroTexto.AutoSize = true;
            this.lblNumeroTexto.Location = new System.Drawing.Point(16, 13);
            this.lblNumeroTexto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNumeroTexto.Name = "lblNumeroTexto";
            this.lblNumeroTexto.Size = new System.Drawing.Size(47, 13);
            this.lblNumeroTexto.TabIndex = 0;
            this.lblNumeroTexto.Text = "Número:";
            // 
            // lblClienteTexto
            // 
            this.lblClienteTexto.AutoSize = true;
            this.lblClienteTexto.Location = new System.Drawing.Point(16, 32);
            this.lblClienteTexto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClienteTexto.Name = "lblClienteTexto";
            this.lblClienteTexto.Size = new System.Drawing.Size(42, 13);
            this.lblClienteTexto.TabIndex = 1;
            this.lblClienteTexto.Text = "Cliente:";
            // 
            // lblFechaTexto
            // 
            this.lblFechaTexto.AutoSize = true;
            this.lblFechaTexto.Location = new System.Drawing.Point(16, 52);
            this.lblFechaTexto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFechaTexto.Name = "lblFechaTexto";
            this.lblFechaTexto.Size = new System.Drawing.Size(40, 13);
            this.lblFechaTexto.TabIndex = 2;
            this.lblFechaTexto.Text = "Fecha:";
            // 
            // lblTotalTexto
            // 
            this.lblTotalTexto.AutoSize = true;
            this.lblTotalTexto.Location = new System.Drawing.Point(16, 72);
            this.lblTotalTexto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalTexto.Name = "lblTotalTexto";
            this.lblTotalTexto.Size = new System.Drawing.Size(34, 13);
            this.lblTotalTexto.TabIndex = 3;
            this.lblTotalTexto.Text = "Total:";
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Location = new System.Drawing.Point(70, 13);
            this.lblNumero.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(16, 13);
            this.lblNumero.TabIndex = 4;
            this.lblNumero.Text = "...";
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(70, 32);
            this.lblCliente.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(16, 13);
            this.lblCliente.TabIndex = 5;
            this.lblCliente.Text = "...";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(70, 52);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(16, 13);
            this.lblFecha.TabIndex = 6;
            this.lblFecha.Text = "...";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(70, 72);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(16, 13);
            this.lblTotal.TabIndex = 7;
            this.lblTotal.Text = "...";
            // 
            // dgvLineas
            // 
            this.dgvLineas.AllowUserToAddRows = false;
            this.dgvLineas.AllowUserToDeleteRows = false;
            this.dgvLineas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLineas.Location = new System.Drawing.Point(19, 98);
            this.dgvLineas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvLineas.MultiSelect = false;
            this.dgvLineas.Name = "dgvLineas";
            this.dgvLineas.ReadOnly = true;
            this.dgvLineas.RowHeadersWidth = 62;
            this.dgvLineas.RowTemplate.Height = 28;
            this.dgvLineas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLineas.Size = new System.Drawing.Size(413, 156);
            this.dgvLineas.TabIndex = 8;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(359, 263);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(73, 25);
            this.btnCerrar.TabIndex = 9;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.Location = new System.Drawing.Point(351, 43);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(81, 42);
            this.btnImprimir.TabIndex = 10;
            this.btnImprimir.Text = "Ver informe";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // FormDetalleFactura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(452, 299);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvLineas);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.lblTotalTexto);
            this.Controls.Add(this.lblFechaTexto);
            this.Controls.Add(this.lblClienteTexto);
            this.Controls.Add(this.lblNumeroTexto);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormDetalleFactura";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detalle de Factura";
            this.Load += new System.EventHandler(this.FormDetalleFactura_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLineas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblNumeroTexto;
        private System.Windows.Forms.Label lblClienteTexto;
        private System.Windows.Forms.Label lblFechaTexto;
        private System.Windows.Forms.Label lblTotalTexto;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.DataGridView dgvLineas;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnImprimir;
    }
}