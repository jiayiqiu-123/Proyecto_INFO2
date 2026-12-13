namespace SimuladorDeWindowsForm
{
    partial class FormSimulacion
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
            this.components = new System.ComponentModel.Container();
            this.panelEspacioAereo = new System.Windows.Forms.Panel();
            this.btnMover = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSimulacionAutomatica = new System.Windows.Forms.Button();
            this.timerSimulacion = new System.Windows.Forms.Timer(this.components);
            this.buttonVerTablaVuelos = new System.Windows.Forms.Button();
            this.buttonPrediccion = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnCambiarVelocidad = new System.Windows.Forms.Button();
            this.GuardarFlightPlanList = new System.Windows.Forms.Button();
            this.buttonDeshacer = new System.Windows.Forms.Button();
            this.lblCronometro = new System.Windows.Forms.Label();
            this.lblPaso = new System.Windows.Forms.Label();
            this.btnVelocidadReproduccion = new System.Windows.Forms.Button();
            this.trackBarTimeline = new System.Windows.Forms.TrackBar();
            this.label5 = new System.Windows.Forms.Label();
            this.btnCambiarAltitud = new System.Windows.Forms.Button();
            this.btnTema = new System.Windows.Forms.Button();
            this.btnEstiloTrayectorias = new System.Windows.Forms.Button();
            this.btnCambiosVelocidad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarTimeline)).BeginInit();
            this.SuspendLayout();
            // 
            // panelEspacioAereo
            // 
            this.panelEspacioAereo.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.panelEspacioAereo.Location = new System.Drawing.Point(332, 71);
            this.panelEspacioAereo.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.panelEspacioAereo.Name = "panelEspacioAereo";
            this.panelEspacioAereo.Size = new System.Drawing.Size(914, 629);
            this.panelEspacioAereo.TabIndex = 1;
            this.panelEspacioAereo.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelDeTrayectoria_Paint);
            // 
            // btnMover
            // 
            this.btnMover.Location = new System.Drawing.Point(73, 79);
            this.btnMover.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnMover.Name = "btnMover";
            this.btnMover.Size = new System.Drawing.Size(177, 89);
            this.btnMover.TabIndex = 2;
            this.btnMover.Text = "Mover un ciclo";
            this.btnMover.UseVisualStyleBackColor = true;
            this.btnMover.Click += new System.EventHandler(this.btnMover_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(262, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "(0，0)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(244, 680);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "(0, 550)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1189, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "(800, 0)";
            // 
            // btnSimulacionAutomatica
            // 
            this.btnSimulacionAutomatica.Location = new System.Drawing.Point(73, 205);
            this.btnSimulacionAutomatica.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnSimulacionAutomatica.Name = "btnSimulacionAutomatica";
            this.btnSimulacionAutomatica.Size = new System.Drawing.Size(177, 84);
            this.btnSimulacionAutomatica.TabIndex = 6;
            this.btnSimulacionAutomatica.Text = "Iniciar simulación automática";
            this.btnSimulacionAutomatica.UseVisualStyleBackColor = true;
            this.btnSimulacionAutomatica.Click += new System.EventHandler(this.btnIniciarAutomatico_Click);
            // 
            // timerSimulacion
            // 
            this.timerSimulacion.Interval = 1000;
            this.timerSimulacion.Tick += new System.EventHandler(this.timerSimulacion_Tick);
            // 
            // buttonVerTablaVuelos
            // 
            this.buttonVerTablaVuelos.Location = new System.Drawing.Point(73, 322);
            this.buttonVerTablaVuelos.Margin = new System.Windows.Forms.Padding(4);
            this.buttonVerTablaVuelos.Name = "buttonVerTablaVuelos";
            this.buttonVerTablaVuelos.Size = new System.Drawing.Size(177, 68);
            this.buttonVerTablaVuelos.TabIndex = 7;
            this.buttonVerTablaVuelos.Text = "Tabla vuelos";
            this.buttonVerTablaVuelos.UseVisualStyleBackColor = true;
            this.buttonVerTablaVuelos.Click += new System.EventHandler(this.buttonVerTablaVuelos_Click);
            // 
            // buttonPrediccion
            // 
            this.buttonPrediccion.Location = new System.Drawing.Point(73, 415);
            this.buttonPrediccion.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.buttonPrediccion.Name = "buttonPrediccion";
            this.buttonPrediccion.Size = new System.Drawing.Size(177, 55);
            this.buttonPrediccion.TabIndex = 8;
            this.buttonPrediccion.Text = "Hay Conflicto?";
            this.buttonPrediccion.UseVisualStyleBackColor = true;
            this.buttonPrediccion.Click += new System.EventHandler(this.buttonPrediccion_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Location = new System.Drawing.Point(1014, 35);
            this.btnReiniciar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(170, 32);
            this.btnReiniciar.TabIndex = 9;
            this.btnReiniciar.Text = "Reiniciar Simulación";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // btnCambiarVelocidad
            // 
            this.btnCambiarVelocidad.Location = new System.Drawing.Point(1258, 221);
            this.btnCambiarVelocidad.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCambiarVelocidad.Name = "btnCambiarVelocidad";
            this.btnCambiarVelocidad.Size = new System.Drawing.Size(138, 55);
            this.btnCambiarVelocidad.TabIndex = 10;
            this.btnCambiarVelocidad.Text = "Cambiar Velocidad";
            this.btnCambiarVelocidad.UseVisualStyleBackColor = true;
            this.btnCambiarVelocidad.Click += new System.EventHandler(this.btnCambiarVelocidad_Click);
            // 
            // GuardarFlightPlanList
            // 
            this.GuardarFlightPlanList.Location = new System.Drawing.Point(73, 511);
            this.GuardarFlightPlanList.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.GuardarFlightPlanList.Name = "GuardarFlightPlanList";
            this.GuardarFlightPlanList.Size = new System.Drawing.Size(177, 55);
            this.GuardarFlightPlanList.TabIndex = 11;
            this.GuardarFlightPlanList.Text = "Guardar Flight Plan List en txt";
            this.GuardarFlightPlanList.UseVisualStyleBackColor = true;
            this.GuardarFlightPlanList.Click += new System.EventHandler(this.GuardarFlightPlanList_Click);
            // 
            // buttonDeshacer
            // 
            this.buttonDeshacer.Location = new System.Drawing.Point(73, 601);
            this.buttonDeshacer.Margin = new System.Windows.Forms.Padding(4);
            this.buttonDeshacer.Name = "buttonDeshacer";
            this.buttonDeshacer.Size = new System.Drawing.Size(177, 56);
            this.buttonDeshacer.TabIndex = 12;
            this.buttonDeshacer.Text = "Deshacer movimiento";
            this.buttonDeshacer.UseVisualStyleBackColor = true;
            this.buttonDeshacer.Click += new System.EventHandler(this.buttonDeshacer_Click);
            // 
            // lblCronometro
            // 
            this.lblCronometro.AutoSize = true;
            this.lblCronometro.Location = new System.Drawing.Point(262, 42);
            this.lblCronometro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCronometro.Name = "lblCronometro";
            this.lblCronometro.Size = new System.Drawing.Size(143, 18);
            this.lblCronometro.TabIndex = 13;
            this.lblCronometro.Text = "Tiempo: 00:00.0";
            // 
            // lblPaso
            // 
            this.lblPaso.AutoSize = true;
            this.lblPaso.Location = new System.Drawing.Point(413, 42);
            this.lblPaso.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPaso.Name = "lblPaso";
            this.lblPaso.Size = new System.Drawing.Size(107, 18);
            this.lblPaso.TabIndex = 14;
            this.lblPaso.Text = "Paso: 0 / 0";
            // 
            // btnVelocidadReproduccion
            // 
            this.btnVelocidadReproduccion.Location = new System.Drawing.Point(528, 37);
            this.btnVelocidadReproduccion.Margin = new System.Windows.Forms.Padding(4);
            this.btnVelocidadReproduccion.Name = "btnVelocidadReproduccion";
            this.btnVelocidadReproduccion.Size = new System.Drawing.Size(147, 29);
            this.btnVelocidadReproduccion.TabIndex = 15;
            this.btnVelocidadReproduccion.Text = "Velocidad x1";
            this.btnVelocidadReproduccion.UseVisualStyleBackColor = true;
            this.btnVelocidadReproduccion.Click += new System.EventHandler(this.btnVelocidadReproduccion_Click);
            // 
            // trackBarTimeline
            // 
            this.trackBarTimeline.Location = new System.Drawing.Point(332, 704);
            this.trackBarTimeline.Margin = new System.Windows.Forms.Padding(4);
            this.trackBarTimeline.Name = "trackBarTimeline";
            this.trackBarTimeline.Size = new System.Drawing.Size(888, 69);
            this.trackBarTimeline.TabIndex = 16;
            this.trackBarTimeline.TickStyle = System.Windows.Forms.TickStyle.Both;
            this.trackBarTimeline.Scroll += new System.EventHandler(this.trackBarTimeLine_Scroll);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(201, 714);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 18);
            this.label5.TabIndex = 18;
            this.label5.Text = "Barra de tiempo";
            // 
            // btnCambiarAltitud
            // 
            this.btnCambiarAltitud.Location = new System.Drawing.Point(1258, 291);
            this.btnCambiarAltitud.Name = "btnCambiarAltitud";
            this.btnCambiarAltitud.Size = new System.Drawing.Size(138, 57);
            this.btnCambiarAltitud.TabIndex = 19;
            this.btnCambiarAltitud.Text = "Cambiar Altitud";
            this.btnCambiarAltitud.UseVisualStyleBackColor = true;
            this.btnCambiarAltitud.Click += new System.EventHandler(this.btnCambiarAltitud_Click);
            // 
            // btnTema
            // 
            this.btnTema.Location = new System.Drawing.Point(1258, 71);
            this.btnTema.Name = "btnTema";
            this.btnTema.Size = new System.Drawing.Size(140, 58);
            this.btnTema.TabIndex = 20;
            this.btnTema.Text = "Tema: Claro";
            this.btnTema.UseVisualStyleBackColor = true;
            this.btnTema.Click += new System.EventHandler(this.btnTema_Click);
            // 
            // btnEstiloTrayectorias
            // 
            this.btnEstiloTrayectorias.Location = new System.Drawing.Point(1258, 141);
            this.btnEstiloTrayectorias.Name = "btnEstiloTrayectorias";
            this.btnEstiloTrayectorias.Size = new System.Drawing.Size(140, 68);
            this.btnEstiloTrayectorias.TabIndex = 21;
            this.btnEstiloTrayectorias.Text = "Estilo de trayectorias";
            this.btnEstiloTrayectorias.UseVisualStyleBackColor = true;
            this.btnEstiloTrayectorias.Click += new System.EventHandler(this.btnEstiloTrayectorias_Click);
            // 
            // btnCambiosVelocidad
            // 
            this.btnCambiosVelocidad.Location = new System.Drawing.Point(1258, 402);
            this.btnCambiosVelocidad.Name = "btnCambiosVelocidad";
            this.btnCambiosVelocidad.Size = new System.Drawing.Size(140, 68);
            this.btnCambiosVelocidad.TabIndex = 22;
            this.btnCambiosVelocidad.Text = "Registros de cambios de velocidad";
            this.btnCambiosVelocidad.UseVisualStyleBackColor = true;
            this.btnCambiosVelocidad.Click += new System.EventHandler(this.btnCambiosVelocidad_Click);
            // 
            // FormSimulacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1408, 772);
            this.Controls.Add(this.btnCambiosVelocidad);
            this.Controls.Add(this.btnEstiloTrayectorias);
            this.Controls.Add(this.btnTema);
            this.Controls.Add(this.btnCambiarAltitud);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.trackBarTimeline);
            this.Controls.Add(this.btnVelocidadReproduccion);
            this.Controls.Add(this.lblPaso);
            this.Controls.Add(this.lblCronometro);
            this.Controls.Add(this.buttonDeshacer);
            this.Controls.Add(this.GuardarFlightPlanList);
            this.Controls.Add(this.btnCambiarVelocidad);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.buttonPrediccion);
            this.Controls.Add(this.buttonVerTablaVuelos);
            this.Controls.Add(this.btnSimulacionAutomatica);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnMover);
            this.Controls.Add(this.panelEspacioAereo);
            this.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.Name = "FormSimulacion";
            this.Text = "Skylane — Espacio aéreo";
            this.Load += new System.EventHandler(this.FormSimulacion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trackBarTimeline)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelEspacioAereo;
        private System.Windows.Forms.Button btnMover;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSimulacionAutomatica;
        private System.Windows.Forms.Timer timerSimulacion;
        private System.Windows.Forms.Button buttonVerTablaVuelos;
        private System.Windows.Forms.Button buttonPrediccion;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Button btnCambiarVelocidad;
        private System.Windows.Forms.Button GuardarFlightPlanList;
        private System.Windows.Forms.Button buttonDeshacer;
        private System.Windows.Forms.Label lblCronometro;
        private System.Windows.Forms.Label lblPaso;
        private System.Windows.Forms.Button btnVelocidadReproduccion;
        private System.Windows.Forms.TrackBar trackBarTimeline;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnCambiarAltitud;
        private System.Windows.Forms.Button btnTema;
        private System.Windows.Forms.Button btnEstiloTrayectorias;
        private System.Windows.Forms.Button btnCambiosVelocidad;
    }
}