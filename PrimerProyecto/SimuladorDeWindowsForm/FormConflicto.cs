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
using System.Windows.Forms.VisualStyles;
using System.Media;

namespace SimuladorDeWindowsForm
{
    // Aviso de conflicto antes de simular. Muestra los cambios de velocidad recomendados para evitar los conflictos
    // y deja elegir: aplicar esas velocidades, resolver cambiando el nivel de vuelo o continuar sin resolver.
    public partial class FormConflicto : Form
    {
        FlightPlanList ListaConflictos = new FlightPlanList();
        List<CambioVelocidad> recomendaciones = new List<CambioVelocidad>();
        // reproductor para el sonido de alarma (MediaPlayer puede sonar a la vez que la música de fondo)
        System.Windows.Media.MediaPlayer alarma = new System.Windows.Media.MediaPlayer();

        // Crea la ventana de aviso de conflicto con el tema y el icono de la aplicación.
        public FormConflicto()
        {
            InitializeComponent();
            Tema.Aplicar(this);
            this.Icon = LogoApp.Icono();
            lblTitulo.ForeColor = Tema.Error;
        }

        // Recibe la lista COMPLETA de vuelos de la simulación (no solo los que están en conflicto):
        // al buscar un nivel de vuelo libre hay que tener en cuenta todos los aviones, si no se podría
        // mover un avión a la altitud de otro que no estaba en la lista y crear un conflicto nuevo.
        public void SetListaConflictos(FlightPlanList listaConflictos)
        {
            this.ListaConflictos = listaConflictos;
        }

        // Al abrir la ventana se calculan y se muestran los cambios de velocidad recomendados.
        private void FormConflicto_Load(object sender, EventArgs e)
        {
            try
            {
                alarma.Open(new Uri(System.IO.Path.GetFullPath("alarma.wav")));
                alarma.Play();
            }
            catch (Exception)
            {
                // si no se encuentra el sonido, la ventana se abre igualmente sin sonar
            }

            FlightPlanList enConflicto = ListaConflictos.EncontrarConflicto();
            int numero = enConflicto == null ? 0 : enConflicto.GetNumber();
            label1.Text = "Hay " + numero + " vuelos al mismo nivel cuyos círculos de seguridad se van a tocar. " +
                "Puedes cambiar sus velocidades como se recomienda, cambiar su nivel de vuelo o continuar sin resolver.";

            recomendaciones = ListaConflictos.RecomendarCambiosVelocidad();
            tablaRecomendaciones.Rows.Clear();
            foreach (CambioVelocidad cambio in recomendaciones)
            {
                tablaRecomendaciones.Rows.Add(cambio.GetId(), cambio.GetCompania(),
                    cambio.GetVelocidadAnterior().ToString("0.#"), cambio.GetVelocidadNueva().ToString("0.#"));
            }

            tablaRecomendaciones.ClearSelection();

            if (recomendaciones.Count == 0)
            {
                lblRecomendacion.Text = "No hay ningún cambio de velocidad que evite el conflicto: prueba a cambiar el nivel de vuelo.";
                btnAplicarVelocidades.Enabled = false;
            }
        }

        // Aplica las velocidades recomendadas (quedan apuntadas en el registro de cambios de velocidad) y avisa del resultado.
        private void btnAplicarVelocidades_Click(object sender, EventArgs e)
        {
            ListaConflictos.AplicarCambiosVelocidad(recomendaciones);
            MostrarResultado();
            this.Close();
        }

        // Resuelve los conflictos cambiando el nivel de vuelo (y, si no basta, la velocidad) y avisa del resultado.
        private void btnResolver_Click(object sender, EventArgs e)
        {
            ListaConflictos.ResolverConflictos();
            MostrarResultado();
            this.Close();
        }

        // Comprueba si después de resolver todavía queda algún conflicto y se lo dice al usuario.
        private void MostrarResultado()
        {
            if (ListaConflictos.EncontrarConflicto() == null)
                MessageBox.Show("Conflictos resueltos: ya no hay vuelos al mismo nivel cuyos círculos de seguridad se toquen.",
                    "Skylane", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Todavía quedan conflictos sin resolver.\nPrueba la otra opción o cambia la altitud o la velocidad a mano.",
                    "Skylane", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Cierra el formulario sin resolver los conflictos.
        private void btnSinResolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
