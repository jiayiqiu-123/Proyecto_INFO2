using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimuladorDeWindowsForm
{
    public partial class FormNombrarTXT : Form
    {
        FlightPlanList ListaVuelos = new FlightPlanList();

        // Permite establecer la lista de vuelos que se guardará en el archivo .txt.
        public void SetFlightPlanList(FlightPlanList listaVuelos)
        {
            this.ListaVuelos = listaVuelos;
        }
        // Crea la ventana con el tema y el icono de la aplicación.
        public FormNombrarTXT()
        {
            InitializeComponent();

            // Apariencia común de Skylane: colores del tema activo e icono de la aplicación.
            Aceptar.Tag = "principal";   // botón de la acción principal, con el color de acento
            Tema.Aplicar(this);
            this.Icon = LogoApp.Icono();
        }

        // Guarda la lista de vuelos en un fichero .txt con el nombre introducido.
        private void Guardar_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Por favor, ingrese un nombre de archivo válido.");
                return;
            }

            string ruta = textBox1.Text.Trim();
            if (!ruta.EndsWith(".txt"))
                ruta += ".txt";

            try
            {
                ListaVuelos.GuardarEnArchivo(ruta);

                // Se muestra la ruta completa para que el usuario sepa dónde ha quedado el fichero,
                // y se le ofrece abrir la carpeta con el fichero ya seleccionado.
                string rutaCompleta = System.IO.Path.GetFullPath(ruta);
                DialogResult abrir = MessageBox.Show(
                    "Lista de vuelos guardada correctamente en:\n\n" + rutaCompleta + "\n\n¿Quieres abrir la carpeta donde se ha guardado?",
                    "Fichero guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (abrir == DialogResult.Yes)
                    System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + rutaCompleta + "\"");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la lista de vuelos: " + ex.Message);
            }
        }

        // Cierra el formulario sin guardar.
        private void Cancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
