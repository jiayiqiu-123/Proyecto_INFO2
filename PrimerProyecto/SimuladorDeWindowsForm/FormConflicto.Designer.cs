namespace SimuladorDeWindowsForm
{
    partial class FormConflicto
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblRecomendacion = new System.Windows.Forms.Label();
            this.tablaRecomendaciones = new System.Windows.Forms.DataGridView();
            this.colVuelo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCompania = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecomendada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAplicarVelocidades = new System.Windows.Forms.Button();
            this.btnResolver = new System.Windows.Forms.Button();
            this.btnSinResolver = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tablaRecomendaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTitulo.Location = new System.Drawing.Point(34, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(288, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Conflicto detectado";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(38, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(830, 84);
            this.label1.TabIndex = 1;
            this.label1.Text = "Se ha detectado un conflicto entre los vuelos.";
            // 
            // lblRecomendacion
            // 
            this.lblRecomendacion.AutoSize = true;
            this.lblRecomendacion.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblRecomendacion.Location = new System.Drawing.Point(38, 160);
            this.lblRecomendacion.Name = "lblRecomendacion";
            this.lblRecomendacion.Size = new System.Drawing.Size(352, 28);
            this.lblRecomendacion.TabIndex = 2;
            this.lblRecomendacion.Text = "Cambios de velocidad recomendados";
            // 
            // tablaRecomendaciones
            // 
            this.tablaRecomendaciones.AllowUserToAddRows = false;
            this.tablaRecomendaciones.AllowUserToDeleteRows = false;
            this.tablaRecomendaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaRecomendaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tablaRecomendaciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVuelo,
            this.colCompania,
            this.colActual,
            this.colRecomendada});
            this.tablaRecomendaciones.Location = new System.Drawing.Point(42, 194);
            this.tablaRecomendaciones.Name = "tablaRecomendaciones";
            this.tablaRecomendaciones.ReadOnly = true;
            this.tablaRecomendaciones.RowHeadersVisible = false;
            this.tablaRecomendaciones.RowHeadersWidth = 62;
            this.tablaRecomendaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tablaRecomendaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaRecomendaciones.Size = new System.Drawing.Size(826, 236);
            this.tablaRecomendaciones.TabIndex = 3;
            // 
            // colVuelo
            // 
            this.colVuelo.HeaderText = "Vuelo";
            this.colVuelo.MinimumWidth = 8;
            this.colVuelo.Name = "colVuelo";
            this.colVuelo.ReadOnly = true;
            // 
            // colCompania
            // 
            this.colCompania.HeaderText = "Compañía";
            this.colCompania.MinimumWidth = 8;
            this.colCompania.Name = "colCompania";
            this.colCompania.ReadOnly = true;
            // 
            // colActual
            // 
            this.colActual.HeaderText = "Velocidad actual";
            this.colActual.MinimumWidth = 8;
            this.colActual.Name = "colActual";
            this.colActual.ReadOnly = true;
            // 
            // colRecomendada
            // 
            this.colRecomendada.HeaderText = "Velocidad recomendada";
            this.colRecomendada.MinimumWidth = 8;
            this.colRecomendada.Name = "colRecomendada";
            this.colRecomendada.ReadOnly = true;
            // 
            // btnAplicarVelocidades
            // 
            this.btnAplicarVelocidades.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAplicarVelocidades.Location = new System.Drawing.Point(42, 452);
            this.btnAplicarVelocidades.Name = "btnAplicarVelocidades";
            this.btnAplicarVelocidades.Size = new System.Drawing.Size(300, 82);
            this.btnAplicarVelocidades.TabIndex = 4;
            this.btnAplicarVelocidades.Tag = "principal";
            this.btnAplicarVelocidades.Text = "Aplicar las velocidades\nrecomendadas";
            this.btnAplicarVelocidades.UseVisualStyleBackColor = true;
            this.btnAplicarVelocidades.Click += new System.EventHandler(this.btnAplicarVelocidades_Click);
            // 
            // btnResolver
            // 
            this.btnResolver.Location = new System.Drawing.Point(352, 452);
            this.btnResolver.Name = "btnResolver";
            this.btnResolver.Size = new System.Drawing.Size(290, 82);
            this.btnResolver.TabIndex = 5;
            this.btnResolver.Text = "Resolver cambiando\nel nivel de vuelo";
            this.btnResolver.UseVisualStyleBackColor = true;
            this.btnResolver.Click += new System.EventHandler(this.btnResolver_Click);
            // 
            // btnSinResolver
            // 
            this.btnSinResolver.Location = new System.Drawing.Point(652, 452);
            this.btnSinResolver.Name = "btnSinResolver";
            this.btnSinResolver.Size = new System.Drawing.Size(216, 82);
            this.btnSinResolver.TabIndex = 6;
            this.btnSinResolver.Text = "Continuar\nsin resolver";
            this.btnSinResolver.UseVisualStyleBackColor = true;
            this.btnSinResolver.Click += new System.EventHandler(this.btnSinResolver_Click);
            // 
            // FormConflicto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(910, 581);
            this.Controls.Add(this.btnSinResolver);
            this.Controls.Add(this.btnResolver);
            this.Controls.Add(this.btnAplicarVelocidades);
            this.Controls.Add(this.tablaRecomendaciones);
            this.Controls.Add(this.lblRecomendacion);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormConflicto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "¡ALERTA CONFLICTO!";
            this.Load += new System.EventHandler(this.FormConflicto_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tablaRecomendaciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblRecomendacion;
        private System.Windows.Forms.DataGridView tablaRecomendaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVuelo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompania;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActual;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecomendada;
        private System.Windows.Forms.Button btnAplicarVelocidades;
        private System.Windows.Forms.Button btnResolver;
        private System.Windows.Forms.Button btnSinResolver;
    }
}