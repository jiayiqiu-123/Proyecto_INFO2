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
            this.compañíasAéreasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.separadorOpciones = new System.Windows.Forms.ToolStripSeparator();
            this.borrarTodoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aparienciaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.temaClaroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.temaRadarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cuentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cambiarCuentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarSesionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnTutorial = new System.Windows.Forms.Button();
            this.fondoAnimado = new SimuladorDeWindowsForm.FondoAnimado();
            this.panelInicio = new System.Windows.Forms.Panel();
            this.título_intrucciones = new System.Windows.Forms.Label();
            this.intrucciones = new System.Windows.Forms.Label();
            this.btnPruebas = new System.Windows.Forms.Button();
            this.panelLogin = new SimuladorDeWindowsForm.PanelLogin();
            this.menuMusica = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.fondoAnimado.SuspendLayout();
            this.panelInicio.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opcionesToolStripMenuItem,
            this.aparienciaToolStripMenuItem,
            this.cuentaToolStripMenuItem,
            this.menuMusica});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.menuStrip1.Size = new System.Drawing.Size(1200, 40);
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
            this.compañíasAéreasToolStripMenuItem,
            this.separadorOpciones,
            this.borrarTodoToolStripMenuItem});
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(110, 32);
            this.opcionesToolStripMenuItem.Text = "Opciones";
            // 
            // menuPlanesDeVuelo
            // 
            this.menuPlanesDeVuelo.Name = "menuPlanesDeVuelo";
            this.menuPlanesDeVuelo.Size = new System.Drawing.Size(392, 36);
            this.menuPlanesDeVuelo.Text = "Menu planes de vuelo";
            this.menuPlanesDeVuelo.Click += new System.EventHandler(this.menuPlanesDeVuelo_Click);
            // 
            // parámetrosDeSeguridadToolStripMenuItem
            // 
            this.parámetrosDeSeguridadToolStripMenuItem.Name = "parámetrosDeSeguridadToolStripMenuItem";
            this.parámetrosDeSeguridadToolStripMenuItem.Size = new System.Drawing.Size(392, 36);
            this.parámetrosDeSeguridadToolStripMenuItem.Text = "Parámetros de seguridad";
            this.parámetrosDeSeguridadToolStripMenuItem.Click += new System.EventHandler(this.parámetrosDeSeguridad_Click);
            // 
            // espacioAéreoToolStripMenuItem
            // 
            this.espacioAéreoToolStripMenuItem.Name = "espacioAéreoToolStripMenuItem";
            this.espacioAéreoToolStripMenuItem.Size = new System.Drawing.Size(392, 36);
            this.espacioAéreoToolStripMenuItem.Text = "Espacio aéreo";
            this.espacioAéreoToolStripMenuItem.Click += new System.EventHandler(this.espacioAéreo_Click);
            // 
            // cargarPlanesDeVueloDesdeFicheroToolStripMenuItem
            // 
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem.Name = "cargarPlanesDeVueloDesdeFicheroToolStripMenuItem";
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem.Size = new System.Drawing.Size(392, 36);
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem.Text = "Cargar simulación desde fichero";
            this.cargarPlanesDeVueloDesdeFicheroToolStripMenuItem.Click += new System.EventHandler(this.cargarPlanesDeVueloDesdeFichero_Click);
            // 
            // compañíasAéreasToolStripMenuItem
            // 
            this.compañíasAéreasToolStripMenuItem.Name = "compañíasAéreasToolStripMenuItem";
            this.compañíasAéreasToolStripMenuItem.Size = new System.Drawing.Size(392, 36);
            this.compañíasAéreasToolStripMenuItem.Text = "Compañías aéreas";
            this.compañíasAéreasToolStripMenuItem.Click += new System.EventHandler(this.compañíasAéreasToolStripMenuItem_Click);
            // 
            // separadorOpciones
            // 
            this.separadorOpciones.Name = "separadorOpciones";
            this.separadorOpciones.Size = new System.Drawing.Size(389, 6);
            // 
            // borrarTodoToolStripMenuItem
            // 
            this.borrarTodoToolStripMenuItem.Name = "borrarTodoToolStripMenuItem";
            this.borrarTodoToolStripMenuItem.Size = new System.Drawing.Size(392, 36);
            this.borrarTodoToolStripMenuItem.Text = "Borrar todo y empezar de cero";
            this.borrarTodoToolStripMenuItem.Click += new System.EventHandler(this.borrarTodo_Click);
            // 
            // aparienciaToolStripMenuItem
            // 
            this.aparienciaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.temaClaroToolStripMenuItem,
            this.temaRadarToolStripMenuItem});
            this.aparienciaToolStripMenuItem.Name = "aparienciaToolStripMenuItem";
            this.aparienciaToolStripMenuItem.Size = new System.Drawing.Size(120, 32);
            this.aparienciaToolStripMenuItem.Text = "Apariencia";
            // 
            // temaClaroToolStripMenuItem
            // 
            this.temaClaroToolStripMenuItem.Name = "temaClaroToolStripMenuItem";
            this.temaClaroToolStripMenuItem.Size = new System.Drawing.Size(286, 36);
            this.temaClaroToolStripMenuItem.Text = "Tema claro";
            this.temaClaroToolStripMenuItem.Click += new System.EventHandler(this.temaClaro_Click);
            // 
            // temaRadarToolStripMenuItem
            // 
            this.temaRadarToolStripMenuItem.Name = "temaRadarToolStripMenuItem";
            this.temaRadarToolStripMenuItem.Size = new System.Drawing.Size(286, 36);
            this.temaRadarToolStripMenuItem.Text = "Tema radar (oscuro)";
            this.temaRadarToolStripMenuItem.Click += new System.EventHandler(this.temaRadar_Click);
            // 
            // cuentaToolStripMenuItem
            // 
            this.cuentaToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.cuentaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cambiarCuentaToolStripMenuItem,
            this.cerrarSesionToolStripMenuItem});
            this.cuentaToolStripMenuItem.Name = "cuentaToolStripMenuItem";
            this.cuentaToolStripMenuItem.Size = new System.Drawing.Size(89, 32);
            this.cuentaToolStripMenuItem.Text = "Cuenta";
            // 
            // cambiarCuentaToolStripMenuItem
            // 
            this.cambiarCuentaToolStripMenuItem.Name = "cambiarCuentaToolStripMenuItem";
            this.cambiarCuentaToolStripMenuItem.Size = new System.Drawing.Size(277, 36);
            this.cambiarCuentaToolStripMenuItem.Text = "Cambiar de cuenta";
            this.cambiarCuentaToolStripMenuItem.Click += new System.EventHandler(this.cambiarCuenta_Click);
            // 
            // cerrarSesionToolStripMenuItem
            // 
            this.cerrarSesionToolStripMenuItem.Name = "cerrarSesionToolStripMenuItem";
            this.cerrarSesionToolStripMenuItem.Size = new System.Drawing.Size(277, 36);
            this.cerrarSesionToolStripMenuItem.Text = "Cerrar sesión";
            this.cerrarSesionToolStripMenuItem.Click += new System.EventHandler(this.cerrarSesion_Click);
            // 
            // btnTutorial
            // 
            this.btnTutorial.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnTutorial.Location = new System.Drawing.Point(380, 389);
            this.btnTutorial.Name = "btnTutorial";
            this.btnTutorial.Size = new System.Drawing.Size(320, 53);
            this.btnTutorial.TabIndex = 3;
            this.btnTutorial.Text = "Tutorial: cómo usar Skylane";
            this.btnTutorial.UseVisualStyleBackColor = true;
            this.btnTutorial.Click += new System.EventHandler(this.btnTutorial_Click);
            // 
            // fondoAnimado
            // 
            this.fondoAnimado.Controls.Add(this.panelInicio);
            this.fondoAnimado.Controls.Add(this.panelLogin);
            this.fondoAnimado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fondoAnimado.Location = new System.Drawing.Point(0, 40);
            this.fondoAnimado.Name = "fondoAnimado";
            this.fondoAnimado.Size = new System.Drawing.Size(1200, 760);
            this.fondoAnimado.TabIndex = 1;
            this.fondoAnimado.Tag = "noTema";
            // 
            // panelInicio
            // 
            this.panelInicio.Controls.Add(this.título_intrucciones);
            this.panelInicio.Controls.Add(this.intrucciones);
            this.panelInicio.Controls.Add(this.btnPruebas);
            this.panelInicio.Controls.Add(this.btnTutorial);
            this.panelInicio.Location = new System.Drawing.Point(150, 189);
            this.panelInicio.Name = "panelInicio";
            this.panelInicio.Padding = new System.Windows.Forms.Padding(36, 40, 36, 40);
            this.panelInicio.Size = new System.Drawing.Size(900, 478);
            this.panelInicio.TabIndex = 1;
            this.panelInicio.Tag = "tarjeta";
            this.panelInicio.Visible = false;
            // 
            // título_intrucciones
            // 
            this.título_intrucciones.AutoSize = true;
            this.título_intrucciones.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.título_intrucciones.Location = new System.Drawing.Point(36, 31);
            this.título_intrucciones.Name = "título_intrucciones";
            this.título_intrucciones.Size = new System.Drawing.Size(199, 41);
            this.título_intrucciones.TabIndex = 0;
            this.título_intrucciones.Text = "Instrucciones";
            // 
            // intrucciones
            // 
            this.intrucciones.AutoSize = true;
            this.intrucciones.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.intrucciones.Location = new System.Drawing.Point(40, 93);
            this.intrucciones.Name = "intrucciones";
            this.intrucciones.Size = new System.Drawing.Size(813, 150);
            this.intrucciones.TabIndex = 1;
            this.intrucciones.Text = resources.GetString("intrucciones.Text");
            this.intrucciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPruebas
            // 
            this.btnPruebas.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnPruebas.Location = new System.Drawing.Point(40, 389);
            this.btnPruebas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPruebas.Name = "btnPruebas";
            this.btnPruebas.Size = new System.Drawing.Size(320, 53);
            this.btnPruebas.TabIndex = 2;
            this.btnPruebas.Tag = "principal";
            this.btnPruebas.Text = "Autocompletar (6 vuelos de prueba)";
            this.btnPruebas.UseVisualStyleBackColor = true;
            this.btnPruebas.Click += new System.EventHandler(this.btnPruebas_Click);
            // 
            // panelLogin
            // 
            this.panelLogin.Location = new System.Drawing.Point(360, 189);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.Size = new System.Drawing.Size(480, 503);
            this.panelLogin.TabIndex = 0;
            this.panelLogin.Tag = "tarjeta";
            // 
            // menuMusica
            // 
            this.menuMusica.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.menuMusica.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuMusica.Name = "menuMusica";
            this.menuMusica.Size = new System.Drawing.Size(16, 32);
            this.menuMusica.ToolTipText = "\r\nActivar / desactivar música";
            this.menuMusica.Click += new System.EventHandler(this.menuMusica_Click);
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.fondoAnimado);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1000, 772);
            this.Name = "Principal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Skylane — Deconflicting Tool";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Principal_FormClosed);
            this.Load += new System.EventHandler(this.Principal_Load);
            this.Resize += new System.EventHandler(this.Principal_Resize);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.fondoAnimado.ResumeLayout(false);
            this.panelInicio.ResumeLayout(false);
            this.panelInicio.PerformLayout();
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
        private System.Windows.Forms.ToolStripSeparator separadorOpciones;
        private System.Windows.Forms.ToolStripMenuItem borrarTodoToolStripMenuItem;
        private System.Windows.Forms.Button btnTutorial;
        private System.Windows.Forms.ToolStripMenuItem aparienciaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem temaClaroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem temaRadarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cuentaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambiarCuentaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cerrarSesionToolStripMenuItem;
        private FondoAnimado fondoAnimado;
        private PanelLogin panelLogin;
        private System.Windows.Forms.Panel panelInicio;
        private System.Windows.Forms.ToolStripMenuItem menuMusica;
    }
}
