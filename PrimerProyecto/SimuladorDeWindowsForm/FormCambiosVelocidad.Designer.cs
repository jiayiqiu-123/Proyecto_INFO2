namespace SimuladorDeWindowsForm
{
    partial class FormCambiosVelocidad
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblResumen = new System.Windows.Forms.Label();
            this.tablaCambios = new System.Windows.Forms.DataGridView();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVuelo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCompania = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAnterior = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNueva = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnAvisar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tablaCambios)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTitulo.Location = new System.Drawing.Point(34, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(464, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Cambios de velocidad realizados";
            // 
            // lblResumen
            // 
            this.lblResumen.AutoSize = true;
            this.lblResumen.Location = new System.Drawing.Point(38, 72);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(0, 28);
            this.lblResumen.TabIndex = 1;
            // 
            // tablaCambios
            // 
            this.tablaCambios.AllowUserToAddRows = false;
            this.tablaCambios.AllowUserToDeleteRows = false;
            this.tablaCambios.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tablaCambios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaCambios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tablaCambios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumero,
            this.colVuelo,
            this.colCompania,
            this.colAnterior,
            this.colNueva,
            this.colTelefono,
            this.colEmail});
            this.tablaCambios.Location = new System.Drawing.Point(42, 112);
            this.tablaCambios.Name = "tablaCambios";
            this.tablaCambios.ReadOnly = true;
            this.tablaCambios.RowHeadersVisible = false;
            this.tablaCambios.RowHeadersWidth = 62;
            this.tablaCambios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaCambios.Size = new System.Drawing.Size(1036, 420);
            this.tablaCambios.TabIndex = 2;
            // 
            // colNumero
            // 
            this.colNumero.FillWeight = 30F;
            this.colNumero.HeaderText = "#";
            this.colNumero.MinimumWidth = 8;
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            // 
            // colVuelo
            // 
            this.colVuelo.FillWeight = 70F;
            this.colVuelo.HeaderText = "Vuelo";
            this.colVuelo.MinimumWidth = 8;
            this.colVuelo.Name = "colVuelo";
            this.colVuelo.ReadOnly = true;
            // 
            // colCompania
            // 
            this.colCompania.FillWeight = 80F;
            this.colCompania.HeaderText = "Compañía";
            this.colCompania.MinimumWidth = 8;
            this.colCompania.Name = "colCompania";
            this.colCompania.ReadOnly = true;
            // 
            // colAnterior
            // 
            this.colAnterior.FillWeight = 70F;
            this.colAnterior.HeaderText = "Vel. anterior";
            this.colAnterior.MinimumWidth = 8;
            this.colAnterior.Name = "colAnterior";
            this.colAnterior.ReadOnly = true;
            // 
            // colNueva
            // 
            this.colNueva.FillWeight = 70F;
            this.colNueva.HeaderText = "Vel. nueva";
            this.colNueva.MinimumWidth = 8;
            this.colNueva.Name = "colNueva";
            this.colNueva.ReadOnly = true;
            // 
            // colTelefono
            // 
            this.colTelefono.FillWeight = 90F;
            this.colTelefono.HeaderText = "Teléfono";
            this.colTelefono.MinimumWidth = 8;
            this.colTelefono.Name = "colTelefono";
            this.colTelefono.ReadOnly = true;
            // 
            // colEmail
            // 
            this.colEmail.FillWeight = 130F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.MinimumWidth = 8;
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Location = new System.Drawing.Point(923, 552);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(155, 46);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Tag = "principal";
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnAvisar
            // 
            this.btnAvisar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAvisar.Location = new System.Drawing.Point(43, 552);
            this.btnAvisar.Name = "btnAvisar";
            this.btnAvisar.Size = new System.Drawing.Size(262, 46);
            this.btnAvisar.TabIndex = 4;
            this.btnAvisar.Text = "Avisar a la Compañía";
            this.btnAvisar.UseVisualStyleBackColor = true;
            this.btnAvisar.Click += new System.EventHandler(this.btnAvisar_Click);
            // 
            // FormCambiosVelocidad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1120, 624);
            this.Controls.Add(this.btnAvisar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.tablaCambios);
            this.Controls.Add(this.lblResumen);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(800, 450);
            this.Name = "FormCambiosVelocidad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Skylane — Cambios de velocidad";
            this.Load += new System.EventHandler(this.FormCambiosVelocidad_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tablaCambios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.DataGridView tablaCambios;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVuelo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompania;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnterior;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNueva;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnAvisar;
    }
}
