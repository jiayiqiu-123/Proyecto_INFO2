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
    public partial class FormPlanesDeVuelo : Form
    {
        public FlightPlan p1;
        FlightPlanList ListaVuelos;

        // Crea la ventana con el tema y el icono de la aplicación; la categoría empieza en Medium.
        public FormPlanesDeVuelo()
        {
            InitializeComponent();

            // Apariencia común de Skylane: colores del tema activo e icono de la aplicación.
            Tema.Aplicar(this);
            this.Icon = LogoApp.Icono();
            cmbCategoria.SelectedIndex = 1;   // Medium por defecto
        }
        // GETTERS Y SETTERS
        public void SetFlightPlanList(FlightPlanList lista)
        {
            ListaVuelos = lista;
        }
        // Devuelve la lista de vuelos (con el vuelo añadido, si se ha pulsado Agregar).
        public FlightPlanList GetFlightPlanList()
        {
            return ListaVuelos;
        }

        // Convierte un texto en número aceptando tanto punto como coma decimal ("12.5" y "12,5" valen 12.5),
        // sin depender del idioma de Windows. Parámetro: texto escrito. Devuelve el número.
        // Lanza FormatException si no es un número y OverflowException si es demasiado grande.
        private double LeerNumero(string texto)
        {
            return double.Parse(texto.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture);
        }

        // BOTÓN AGREGAR
        private void Agregar_Click(object sender, EventArgs e)
        {
            if (txtid1.Text == "" || txtCompany1.Text == "" || txtx1.Text == "" || txty1.Text == "" ||
                txtx1F.Text == "" || txty1F.Text == "" || txtVel1.Text == "")
            {
                MessageBox.Show("Faltan datos por rellenar.");
                return;
            }
            if (txtid1.Text.Contains(" ") || txtCompany1.Text.Contains(" "))
            {
                MessageBox.Show("El identificador y la compañía no pueden contener espacios.");
                return;
            }

            try
            {
                double xIni1 = LeerNumero(txtx1.Text);
                double yIni1 = LeerNumero(txty1.Text);
                double xFin1 = LeerNumero(txtx1F.Text);
                double yFin1 = LeerNumero(txty1F.Text);
                double vel1 = LeerNumero(txtVel1.Text);

                if (xIni1 < 0 || xIni1 > 800 || yIni1 < 0 || yIni1 > 550 ||
                    xFin1 < 0 || xFin1 > 800 || yFin1 < 0 || yFin1 > 550)
                {
                    MessageBox.Show("Las coordenadas deben estar dentro del espacio aéreo.");
                    return;
                }

                if (vel1 <= 0)
                {
                    MessageBox.Show("La velocidad debe ser mayor que cero");
                    return;
                }

                p1 = new FlightPlan(txtid1.Text, txtCompany1.Text, xIni1, yIni1, xFin1, yFin1, vel1);
                // categoría elegida en el desplegable (0 Heavy, 1 Medium, 2 Light): cambia su distancia de seguridad
                if (cmbCategoria.SelectedIndex == 0)
                    p1.SetCategoria(CategoriaAvion.Heavy);
                else if (cmbCategoria.SelectedIndex == 2)
                    p1.SetCategoria(CategoriaAvion.Light);
                else
                    p1.SetCategoria(CategoriaAvion.Medium);
                int resultado = ListaVuelos.AddFlightPlan(p1);
                if (resultado != 0)
                {
                    MessageBox.Show("No se ha podido añadir el plan de vuelo.");
                    return;
                }

                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Has puesto letras o caracteres no válidos en campos numéricos.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Alguno de los números es demasiado grande.");
            }
        }

        // BOTÓN CANCELAR
        private void Cancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
