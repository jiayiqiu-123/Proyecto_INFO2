namespace SimuladorDeWindowsForm
{
    partial class Principal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.opcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPlanesDeVuelo = new System.Windows.Forms.ToolStripMenuItem();
            this.parámetrosDeSeguridadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.espacioAéreoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPruebas = new System.Windows.Forms.Button();
            this.intrucciones = new System.Windows.Forms.Label();
            this.título_intrucciones = new System.Windows.Forms.Label();
            this.compañíasAéreasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.cuentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarSesiónCambiarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opcionesToolStripMenuItem,
            this.cuentaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // opcionesToolStripMenuItem
            // 
            this.opcionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuPlanesDeVuelo,
            this.parámetrosDeSeguridadToolStripMenuItem,
            this.espacioAéreoToolStripMenuItem,
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem,
            this.compañíasAéreasToolStripMenuItem});
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(103, 29);
            this.opcionesToolStripMenuItem.Text = "Opciones";
            // 
            // menuPlanesDeVuelo
            // 
            this.menuPlanesDeVuelo.Name = "menuPlanesDeVuelo";
            this.menuPlanesDeVuelo.Size = new System.Drawing.Size(367, 34);
            this.menuPlanesDeVuelo.Text = "Menu planes de vuelo";
            this.menuPlanesDeVuelo.Click += new System.EventHandler(this.menuPlanesDeVuelo_Click);
            // 
            // parámetrosDeSeguridadToolStripMenuItem
            // 
            this.parámetrosDeSeguridadToolStripMenuItem.Name = "parámetrosDeSeguridadToolStripMenuItem";
            this.parámetrosDeSeguridadToolStripMenuItem.Size = new System.Drawing.Size(367, 34);
            this.parámetrosDeSeguridadToolStripMenuItem.Text = "Parámetros de seguridad";
            this.parámetrosDeSeguridadToolStripMenuItem.Click += new System.EventHandler(this.parámetrosDeSeguridad_Click);
            // 
            // espacioAéreoToolStripMenuItem
            // 
            this.espacioAéreoToolStripMenuItem.Name = "espacioAéreoToolStripMenuItem";
            this.espacioAéreoToolStripMenuItem.Size = new System.Drawing.Size(367, 34);
            this.espacioAéreoToolStripMenuItem.Text = "Espacio aéreo";
            this.espacioAéreoToolStripMenuItem.Click += new System.EventHandler(this.espacioAéreo_Click);
            // 
            // cargarPlanesDeVueloDesdeFicheroToolStripMenuItem
            // 
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem.Name = "cargarPlanesDeVueloDesdeFicheroToolStripMenuItem";
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem.Size = new System.Drawing.Size(367, 34);
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem.Text = "Cargar simulación desde fichero";
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem.Click += new System.EventHandler(this.cargarPlanesDeVueloDesdeFichero_Click);
            // 
            // btnPruebas
            // 
            this.btnPruebas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnPruebas.ForeColor = System.Drawing.Color.DeepPink;
            this.btnPruebas.Location = new System.Drawing.Point(447, 404);
            this.btnPruebas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPruebas.Name = "btnPruebas";
            this.btnPruebas.Size = new System.Drawing.Size(278, 120);
            this.btnPruebas.TabIndex = 1;
            this.btnPruebas.Text = "AUTOCOMPLETAR (solo pruebas)";
            this.btnPruebas.UseVisualStyleBackColor = true;
            this.btnPruebas.Click += new System.EventHandler(this.btnPruebas_Click);
            // 
            // intrucciones
            // 
            this.intrucciones.AutoSize = true;
            this.intrucciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.intrucciones.Location = new System.Drawing.Point(255, 197);
            this.intrucciones.Name = "intrucciones";
            this.intrucciones.Size = new System.Drawing.Size(797, 175);
            this.intrucciones.TabIndex = 2;
            this.intrucciones.Text = resources.GetString("intrucciones.Text");
            this.intrucciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // título_intrucciones
            // 
            this.título_intrucciones.AutoSize = true;
            this.título_intrucciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.título_intrucciones.Location = new System.Drawing.Point(465, 138);
            this.título_intrucciones.Name = "título_intrucciones";
            this.título_intrucciones.Size = new System.Drawing.Size(257, 32);
            this.título_intrucciones.TabIndex = 3;
            this.título_intrucciones.Text = "INSTRUCCIONES";
            // 
            // compañíasAéreasToolStripMenuItem
            // 
            this.compañíasAéreasToolStripMenuItem.Name = "compañíasAéreasToolStripMenuItem";
            this.compañíasAéreasToolStripMenuItem.Size = new System.Drawing.Size(367, 34);
            this.compañíasAéreasToolStripMenuItem.Text = "Compañías aéreas";
            this.compañíasAéreasToolStripMenuItem.Click += new System.EventHandler(this.compañíasAéreasToolStripMenuItem_Click);
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(1007, 9);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(68, 20);
            this.lblUsuario.TabIndex = 4;
            this.lblUsuario.Text = "Usuario:";
            // 
            // cuentaToolStripMenuItem
            // 
            this.cuentaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cerrarSesiónCambiarToolStripMenuItem});
            this.cuentaToolStripMenuItem.Name = "cuentaToolStripMenuItem";
            this.cuentaToolStripMenuItem.Size = new System.Drawing.Size(83, 29);
            this.cuentaToolStripMenuItem.Text = "Cuenta";
            // 
            // cerrarSesiónCambiarToolStripMenuItem
            // 
            this.cerrarSesiónCambiarToolStripMenuItem.Name = "cerrarSesiónCambiarToolStripMenuItem";
            this.cerrarSesiónCambiarToolStripMenuItem.Size = new System.Drawing.Size(354, 34);
            this.cerrarSesiónCambiarToolStripMenuItem.Text = "Cerrar sesión / Cambiar sesión";
            this.cerrarSesiónCambiarToolStripMenuItem.Click += new System.EventHandler(this.cerrarSesiónCambiarToolStripMenuItem_Click);
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.título_intrucciones);
            this.Controls.Add(this.intrucciones);
            this.Controls.Add(this.btnPruebas);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Principal";
            this.Text = "Principal";
            this.Load += new System.EventHandler(this.Principal_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuPlanesDeVuelo;
        private System.Windows.Forms.ToolStripMenuItem parámetrosDeSeguridadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem espacioAéreoToolStripMenuItem;
        private System.Windows.Forms.Button btnPruebas;
        private System.Windows.Forms.ToolStripMenuItem cargarPlanesDeVueloDesdeFicheroToolStripMenuItem;
        private System.Windows.Forms.Label intrucciones;
        private System.Windows.Forms.Label título_intrucciones;
        private System.Windows.Forms.ToolStripMenuItem compañíasAéreasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cuentaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cerrarSesiónCambiarToolStripMenuItem;
        private System.Windows.Forms.Label lblUsuario;
    }
}