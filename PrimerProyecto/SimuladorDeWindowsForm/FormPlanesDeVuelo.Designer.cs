namespace SimuladorDeWindowsForm
{
    partial class FormPlanesDeVuelo
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtid1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtx1 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtx1F = new System.Windows.Forms.TextBox();
            this.txty1 = new System.Windows.Forms.TextBox();
            this.txty1F = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtVel1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txtCompany1 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // txtid1
            // 
            this.txtid1.Location = new System.Drawing.Point(151, 108);
            this.txtid1.Name = "txtid1";
            this.txtid1.Size = new System.Drawing.Size(100, 20);
            this.txtid1.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(80, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Introducir los datos del plan de vuelo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(499, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 13);
            this.label3.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(80, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Identificador";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Coordenadas iniciales";
            // 
            // txtx1
            // 
            this.txtx1.Location = new System.Drawing.Point(151, 168);
            this.txtx1.Name = "txtx1";
            this.txtx1.Size = new System.Drawing.Size(45, 20);
            this.txtx1.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(41, 198);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "Coordenadas finales";
            // 
            // txtx1F
            // 
            this.txtx1F.Location = new System.Drawing.Point(151, 198);
            this.txtx1F.Name = "txtx1F";
            this.txtx1F.Size = new System.Drawing.Size(45, 20);
            this.txtx1F.TabIndex = 13;
            // 
            // txty1
            // 
            this.txty1.Location = new System.Drawing.Point(206, 168);
            this.txty1.Name = "txty1";
            this.txty1.Size = new System.Drawing.Size(45, 20);
            this.txty1.TabIndex = 19;
            // 
            // txty1F
            // 
            this.txty1F.Location = new System.Drawing.Point(206, 198);
            this.txty1F.Name = "txty1F";
            this.txty1F.Size = new System.Drawing.Size(45, 20);
            this.txty1F.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(91, 230);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Velocidad";
            // 
            // txtVel1
            // 
            this.txtVel1.Location = new System.Drawing.Point(151, 230);
            this.txtVel1.Name = "txtVel1";
            this.txtVel1.Size = new System.Drawing.Size(100, 20);
            this.txtVel1.TabIndex = 21;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(120, 315);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 33;
            this.button1.Text = "Agregar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Agregar_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(206, 315);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 34;
            this.button2.Text = "Cancelar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Cancelar_Click);
            // 
            // txtCompany1
            // 
            this.txtCompany1.Location = new System.Drawing.Point(151, 140);
            this.txtCompany1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCompany1.Name = "txtCompany1";
            this.txtCompany1.Size = new System.Drawing.Size(100, 20);
            this.txtCompany1.TabIndex = 35;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(91, 140);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(56, 13);
            this.label11.TabIndex = 36;
            this.label11.Text = "Compañía";
            //
            // lblCategoria
            //
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(91, 263);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(54, 13);
            this.lblCategoria.TabIndex = 37;
            this.lblCategoria.Text = "Categoría";
            //
            // cmbCategoria
            //
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Items.AddRange(new object[] {
            "Heavy (seguridad x1.5)",
            "Medium (seguridad x1)",
            "Light (seguridad x0.75)"});
            this.cmbCategoria.Location = new System.Drawing.Point(151, 260);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(150, 21);
            this.cmbCategoria.TabIndex = 38;
            // 
            // FormPlanesDeVuelo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 439);
            this.Controls.Add(this.cmbCategoria);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtCompany1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtVel1);
            this.Controls.Add(this.txty1F);
            this.Controls.Add(this.txty1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtx1F);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtx1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtid1);
            this.Name = "FormPlanesDeVuelo";
            this.Text = "Planes de vuelo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtid1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtx1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtx1F;
        private System.Windows.Forms.TextBox txty1;
        private System.Windows.Forms.TextBox txty1F;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtVel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtCompany1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
    }
}

