namespace SimuladorDeWindowsForm
{
    partial class FormTutorial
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
            this.panelIlustracion = new System.Windows.Forms.Panel();
            this.lblPaso = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTexto = new System.Windows.Forms.Label();
            this.panelPuntos = new System.Windows.Forms.Panel();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // panelIlustracion
            //
            this.panelIlustracion.Location = new System.Drawing.Point(36, 36);
            this.panelIlustracion.Name = "panelIlustracion";
            this.panelIlustracion.Size = new System.Drawing.Size(330, 450);
            this.panelIlustracion.TabIndex = 0;
            this.panelIlustracion.Tag = "noTema";
            this.panelIlustracion.Paint += new System.Windows.Forms.PaintEventHandler(this.panelIlustracion_Paint);
            //
            // lblPaso
            //
            this.lblPaso.AutoSize = true;
            this.lblPaso.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPaso.Location = new System.Drawing.Point(400, 40);
            this.lblPaso.Name = "lblPaso";
            this.lblPaso.Size = new System.Drawing.Size(110, 25);
            this.lblPaso.TabIndex = 1;
            this.lblPaso.Text = "PASO 1 DE 8";
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTitulo.Location = new System.Drawing.Point(396, 70);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(320, 46);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Bienvenido a Skylane";
            //
            // lblTexto
            //
            this.lblTexto.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblTexto.Location = new System.Drawing.Point(400, 136);
            this.lblTexto.Name = "lblTexto";
            this.lblTexto.Size = new System.Drawing.Size(560, 350);
            this.lblTexto.TabIndex = 3;
            this.lblTexto.Text = "Texto";
            //
            // panelPuntos
            //
            this.panelPuntos.Location = new System.Drawing.Point(40, 520);
            this.panelPuntos.Name = "panelPuntos";
            this.panelPuntos.Size = new System.Drawing.Size(260, 24);
            this.panelPuntos.TabIndex = 4;
            this.panelPuntos.Tag = "noTema";
            this.panelPuntos.Paint += new System.Windows.Forms.PaintEventHandler(this.panelPuntos_Paint);
            //
            // btnCerrar
            //
            this.btnCerrar.Location = new System.Drawing.Point(536, 508);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(130, 46);
            this.btnCerrar.TabIndex = 7;
            this.btnCerrar.Text = "Saltar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            //
            // btnAnterior
            //
            this.btnAnterior.Location = new System.Drawing.Point(676, 508);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(130, 46);
            this.btnAnterior.TabIndex = 6;
            this.btnAnterior.Text = "←  Anterior";
            this.btnAnterior.UseVisualStyleBackColor = true;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            //
            // btnSiguiente
            //
            this.btnSiguiente.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSiguiente.Location = new System.Drawing.Point(816, 508);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(150, 46);
            this.btnSiguiente.TabIndex = 5;
            this.btnSiguiente.Tag = "principal";
            this.btnSiguiente.Text = "Siguiente  →";
            this.btnSiguiente.UseVisualStyleBackColor = true;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            //
            // FormTutorial
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 580);
            this.Controls.Add(this.btnSiguiente);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.panelPuntos);
            this.Controls.Add(this.lblTexto);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblPaso);
            this.Controls.Add(this.panelIlustracion);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormTutorial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Skylane — Tutorial";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelIlustracion;
        private System.Windows.Forms.Label lblPaso;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTexto;
        private System.Windows.Forms.Panel panelPuntos;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnSiguiente;
    }
}
