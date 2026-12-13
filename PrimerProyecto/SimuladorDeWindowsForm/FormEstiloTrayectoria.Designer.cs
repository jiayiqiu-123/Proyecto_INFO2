namespace SimuladorDeWindowsForm
{
    partial class FormEstiloTrayectoria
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
            this.lblAplicarA = new System.Windows.Forms.Label();
            this.cmbVuelo = new System.Windows.Forms.ComboBox();
            this.chkColorPropio = new System.Windows.Forms.CheckBox();
            this.lblColor = new System.Windows.Forms.Label();
            this.panelColor = new System.Windows.Forms.Panel();
            this.btnColor = new System.Windows.Forms.Button();
            this.lblGrosor = new System.Windows.Forms.Label();
            this.numGrosor = new System.Windows.Forms.NumericUpDown();
            this.lblTipo = new System.Windows.Forms.Label();
            this.rbContinua = new System.Windows.Forms.RadioButton();
            this.rbDiscontinua = new System.Windows.Forms.RadioButton();
            this.rbPunteada = new System.Windows.Forms.RadioButton();
            this.lblVistaPrevia = new System.Windows.Forms.Label();
            this.panelVistaPrevia = new System.Windows.Forms.Panel();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.btnRestablecer = new System.Windows.Forms.Button();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.colorDialog = new System.Windows.Forms.ColorDialog();
            ((System.ComponentModel.ISupportInitialize)(this.numGrosor)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTitulo.Location = new System.Drawing.Point(34, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(299, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Estilo de trayectorias";
            //
            // lblAplicarA
            //
            this.lblAplicarA.AutoSize = true;
            this.lblAplicarA.Location = new System.Drawing.Point(38, 84);
            this.lblAplicarA.Name = "lblAplicarA";
            this.lblAplicarA.Size = new System.Drawing.Size(81, 25);
            this.lblAplicarA.TabIndex = 1;
            this.lblAplicarA.Text = "Aplicar a";
            //
            // cmbVuelo
            //
            this.cmbVuelo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVuelo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVuelo.FormattingEnabled = true;
            this.cmbVuelo.Location = new System.Drawing.Point(42, 112);
            this.cmbVuelo.Name = "cmbVuelo";
            this.cmbVuelo.Size = new System.Drawing.Size(330, 33);
            this.cmbVuelo.TabIndex = 2;
            this.cmbVuelo.SelectedIndexChanged += new System.EventHandler(this.cmbVuelo_SelectedIndexChanged);
            //
            // chkColorPropio
            //
            this.chkColorPropio.AutoSize = true;
            this.chkColorPropio.Location = new System.Drawing.Point(42, 158);
            this.chkColorPropio.Name = "chkColorPropio";
            this.chkColorPropio.Size = new System.Drawing.Size(316, 29);
            this.chkColorPropio.TabIndex = 3;
            this.chkColorPropio.Text = "Usar el color propio de cada vuelo";
            this.chkColorPropio.UseVisualStyleBackColor = true;
            this.chkColorPropio.CheckedChanged += new System.EventHandler(this.Control_Cambiado);
            //
            // lblColor
            //
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(38, 204);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(55, 25);
            this.lblColor.TabIndex = 4;
            this.lblColor.Text = "Color";
            //
            // panelColor
            //
            this.panelColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelColor.Location = new System.Drawing.Point(42, 234);
            this.panelColor.Name = "panelColor";
            this.panelColor.Size = new System.Drawing.Size(42, 40);
            this.panelColor.TabIndex = 5;
            this.panelColor.Tag = "noTema";
            //
            // btnColor
            //
            this.btnColor.Location = new System.Drawing.Point(96, 234);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(276, 40);
            this.btnColor.TabIndex = 6;
            this.btnColor.Text = "Elegir color...";
            this.btnColor.UseVisualStyleBackColor = true;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            //
            // lblGrosor
            //
            this.lblGrosor.AutoSize = true;
            this.lblGrosor.Location = new System.Drawing.Point(38, 290);
            this.lblGrosor.Name = "lblGrosor";
            this.lblGrosor.Size = new System.Drawing.Size(106, 25);
            this.lblGrosor.TabIndex = 7;
            this.lblGrosor.Text = "Grosor (px)";
            //
            // numGrosor
            //
            this.numGrosor.DecimalPlaces = 1;
            this.numGrosor.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numGrosor.Location = new System.Drawing.Point(42, 318);
            this.numGrosor.Maximum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numGrosor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numGrosor.Name = "numGrosor";
            this.numGrosor.Size = new System.Drawing.Size(120, 31);
            this.numGrosor.TabIndex = 8;
            this.numGrosor.Value = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            this.numGrosor.ValueChanged += new System.EventHandler(this.Control_Cambiado);
            //
            // lblTipo
            //
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(38, 370);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(119, 25);
            this.lblTipo.TabIndex = 9;
            this.lblTipo.Text = "Tipo de línea";
            //
            // rbContinua
            //
            this.rbContinua.AutoSize = true;
            this.rbContinua.Checked = true;
            this.rbContinua.Location = new System.Drawing.Point(42, 400);
            this.rbContinua.Name = "rbContinua";
            this.rbContinua.Size = new System.Drawing.Size(108, 29);
            this.rbContinua.TabIndex = 10;
            this.rbContinua.TabStop = true;
            this.rbContinua.Text = "Continua";
            this.rbContinua.UseVisualStyleBackColor = true;
            this.rbContinua.CheckedChanged += new System.EventHandler(this.Control_Cambiado);
            //
            // rbDiscontinua
            //
            this.rbDiscontinua.AutoSize = true;
            this.rbDiscontinua.Location = new System.Drawing.Point(156, 400);
            this.rbDiscontinua.Name = "rbDiscontinua";
            this.rbDiscontinua.Size = new System.Drawing.Size(130, 29);
            this.rbDiscontinua.TabIndex = 11;
            this.rbDiscontinua.Text = "Discontinua";
            this.rbDiscontinua.UseVisualStyleBackColor = true;
            this.rbDiscontinua.CheckedChanged += new System.EventHandler(this.Control_Cambiado);
            //
            // rbPunteada
            //
            this.rbPunteada.AutoSize = true;
            this.rbPunteada.Location = new System.Drawing.Point(290, 400);
            this.rbPunteada.Name = "rbPunteada";
            this.rbPunteada.Size = new System.Drawing.Size(110, 29);
            this.rbPunteada.TabIndex = 12;
            this.rbPunteada.Text = "Punteada";
            this.rbPunteada.UseVisualStyleBackColor = true;
            this.rbPunteada.CheckedChanged += new System.EventHandler(this.Control_Cambiado);
            //
            // lblVistaPrevia
            //
            this.lblVistaPrevia.AutoSize = true;
            this.lblVistaPrevia.Location = new System.Drawing.Point(428, 84);
            this.lblVistaPrevia.Name = "lblVistaPrevia";
            this.lblVistaPrevia.Size = new System.Drawing.Size(105, 25);
            this.lblVistaPrevia.TabIndex = 13;
            this.lblVistaPrevia.Text = "Vista previa";
            //
            // panelVistaPrevia
            //
            this.panelVistaPrevia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelVistaPrevia.Location = new System.Drawing.Point(432, 112);
            this.panelVistaPrevia.Name = "panelVistaPrevia";
            this.panelVistaPrevia.Size = new System.Drawing.Size(320, 262);
            this.panelVistaPrevia.TabIndex = 14;
            this.panelVistaPrevia.Tag = "noTema";
            this.panelVistaPrevia.Paint += new System.Windows.Forms.PaintEventHandler(this.panelVistaPrevia_Paint);
            //
            // lblAyuda
            //
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAyuda.Location = new System.Drawing.Point(38, 448);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(714, 30);
            this.lblAyuda.TabIndex = 15;
            this.lblAyuda.Text = "Aplicar a «Todos los vuelos» sustituye los estilos individuales.";
            //
            // lblEstado
            //
            this.lblEstado.Location = new System.Drawing.Point(428, 384);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(328, 54);
            this.lblEstado.TabIndex = 16;
            //
            // btnRestablecer
            //
            this.btnRestablecer.Location = new System.Drawing.Point(42, 494);
            this.btnRestablecer.Name = "btnRestablecer";
            this.btnRestablecer.Size = new System.Drawing.Size(200, 46);
            this.btnRestablecer.TabIndex = 17;
            this.btnRestablecer.Text = "Restablecer todo";
            this.btnRestablecer.UseVisualStyleBackColor = true;
            this.btnRestablecer.Click += new System.EventHandler(this.btnRestablecer_Click);
            //
            // btnAplicar
            //
            this.btnAplicar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAplicar.Location = new System.Drawing.Point(432, 494);
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(155, 46);
            this.btnAplicar.TabIndex = 18;
            this.btnAplicar.Tag = "principal";
            this.btnAplicar.Text = "Aplicar";
            this.btnAplicar.UseVisualStyleBackColor = true;
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            //
            // btnCerrar
            //
            this.btnCerrar.Location = new System.Drawing.Point(597, 494);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(155, 46);
            this.btnCerrar.TabIndex = 19;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            //
            // FormEstiloTrayectoria
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(790, 570);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnAplicar);
            this.Controls.Add(this.btnRestablecer);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.panelVistaPrevia);
            this.Controls.Add(this.lblVistaPrevia);
            this.Controls.Add(this.rbPunteada);
            this.Controls.Add(this.rbDiscontinua);
            this.Controls.Add(this.rbContinua);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.numGrosor);
            this.Controls.Add(this.lblGrosor);
            this.Controls.Add(this.btnColor);
            this.Controls.Add(this.panelColor);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.chkColorPropio);
            this.Controls.Add(this.cmbVuelo);
            this.Controls.Add(this.lblAplicarA);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormEstiloTrayectoria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Skylane — Estilo de trayectorias";
            this.Load += new System.EventHandler(this.FormEstiloTrayectoria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numGrosor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAplicarA;
        private System.Windows.Forms.ComboBox cmbVuelo;
        private System.Windows.Forms.CheckBox chkColorPropio;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Panel panelColor;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Label lblGrosor;
        private System.Windows.Forms.NumericUpDown numGrosor;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.RadioButton rbContinua;
        private System.Windows.Forms.RadioButton rbDiscontinua;
        private System.Windows.Forms.RadioButton rbPunteada;
        private System.Windows.Forms.Label lblVistaPrevia;
        private System.Windows.Forms.Panel panelVistaPrevia;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnRestablecer;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ColorDialog colorDialog;
    }
}
