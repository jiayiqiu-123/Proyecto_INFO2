using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Forms;
using FlightLib;

namespace SimuladorDeWindowsForm
{
    public partial class FormCambiarVelocidad : Form
    {
        FlightPlanList ListaVuelos = new FlightPlanList();
        public bool CambiosAceptados = false;
        bool modoAltitud = false;

        // Recibe la lista de vuelos cuyas velocidades se pueden cambiar.
        public void SetListaVuelos(FlightPlanList listaVuelos)
        {
            this.ListaVuelos = listaVuelos;
        }

        // Recibe true para editar altitudes o false para editar velocidades.
        public void SetModoAltitud(bool modoAltitud)
        {
            this.modoAltitud = modoAltitud;
        }

        // Indica si el usuario ha aceptado algún cambio de velocidad.
        public bool GetCambiosAceptados()
        {
            return CambiosAceptados;
        }

        // Crea la ventana con el tema y el icono de la aplicación.
        public FormCambiarVelocidad()
        {
            InitializeComponent();

            // Apariencia común de Skylane: colores del tema activo e icono de la aplicación.
            btnAceptar.Tag = "principal";   // botón de la acción principal, con el color de acento
            Tema.Aplicar(this);
            this.Icon = LogoApp.Icono();
        }

        // Cierra el formulario sin cambiar ninguna velocidad.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Muestra los datos actuales y cambia los títulos si se van a editar altitudes.
        private void FormCambiarVelocidad_Load(object sender, EventArgs e)
        {
            if (modoAltitud)
            {
                this.Text = "Cambio de Altitud";
                label1.Text = "Nueva Altitud";
                columnaVelocidadActual.HeaderText = "Altitud Actual";
                columnaNuevaVelocidad.HeaderText = "Nueva Altitud (FLxxx o pies)";
            }

            for (int i = 0; i < ListaVuelos.GetNumber(); i++)
            {
                FlightPlan vuelo = ListaVuelos.GetFlightPlan(i);
                string valorActual = vuelo.GetVelocidad().ToString();
                if (modoAltitud)
                    valorActual = "FL" + (vuelo.GetAltitud() / 100).ToString("D3");
                tablaVuelos.Rows.Add(vuelo.GetId(), valorActual, "");
            }
        }

        // Convierte FLxxx o pies a pies; devuelve -1 si no es un nivel permitido.
        private int ConvertirAltitud(string texto)
        {
            if (texto.Length != 5)
                return -1;

            int inicioDigitos = 0;
            int multiplicador = 1;
            if (texto.StartsWith("FL", StringComparison.OrdinalIgnoreCase))
            {
                inicioDigitos = 2;
                multiplicador = 100;
            }

            int valor = 0;
            for (int i = inicioDigitos; i < texto.Length; i++)
            {
                if (texto[i] < '0' || texto[i] > '9')
                    return -1;
                valor = valor * 10 + (texto[i] - '0');
            }

            int altitud = valor * multiplicador;
            if (altitud < 23000 || altitud > 39000 || (altitud - 23000) % 1000 != 0)
                return -1;
            return altitud;
        }

        // Valida y aplica cambios; si una altitud no es válida, avisa sin aplicar cambios parciales.
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (modoAltitud)
            {
                int[] nuevasAltitudes = new int[ListaVuelos.GetNumber()];
                for (int i = 0; i < ListaVuelos.GetNumber(); i++)
                {
                    nuevasAltitudes[i] = ListaVuelos.GetFlightPlan(i).GetAltitud();
                    string texto = Convert.ToString(tablaVuelos.Rows[i].Cells[2].Value).Trim();
                    if (texto != "")
                    {
                        int altitud = ConvertirAltitud(texto);
                        if (altitud == -1)
                        {
                            MessageBox.Show("Altitud inválida. Usa FL230-FL390 cada 10 FL (1000 pies), por ejemplo FL320 o 32000.");
                            return;
                        }
                        nuevasAltitudes[i] = altitud;
                    }
                }

                // Solo se cambia la altitud actual: la original se conserva para que "Reiniciar" la recupere
                // (igual que pasa con la velocidad).
                for (int i = 0; i < ListaVuelos.GetNumber(); i++)
                    ListaVuelos.GetFlightPlan(i).SetAltitud(nuevasAltitudes[i]);

                CambiosAceptados = true;
                this.Close();
                return;
            }

            try
            {
                for (int i = 0; i < ListaVuelos.GetNumber(); i++)
                {
                    // La tercera columna es la de la nueva velocidad
                    string texto = Convert.ToString(tablaVuelos.Rows[i].Cells[2].Value);
                    if (texto != "")
                    {
                        int valor = Convert.ToInt32(texto);
                        if (valor > 0)
                        {
                            ListaVuelos.AnadirCambioVelocidad(ListaVuelos.GetFlightPlan(i), valor);
                            ListaVuelos.GetFlightPlan(i).SetVelocidad(valor);
                        }
                        else
                        {
                            MessageBox.Show("El número tiene que ser mayor que 0.");
                            return;
                        }
                    }
                }
                CambiosAceptados = true;
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: has puesto letras o un formato incorrecto. Pon solo números.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Error: el número es demasiado grande.");
            }
        }
    }
}