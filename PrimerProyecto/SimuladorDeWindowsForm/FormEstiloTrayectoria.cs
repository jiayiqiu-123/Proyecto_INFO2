using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FlightLib;

namespace SimuladorDeWindowsForm
{
    // Ventana para personalizar cómo se dibujan las trayectorias: color, grosor y tipo de línea,
    // para todos los vuelos a la vez o para uno concreto. Incluye una vista previa en directo.
    public partial class FormEstiloTrayectoria : Form
    {
        FlightPlanList ListaVuelos = new FlightPlanList();
        Color colorElegido = Color.SteelBlue;
        bool cargando = false;   // evita repintar la vista previa mientras se rellenan los controles

        // Colores de ejemplo para la vista previa cuando cada vuelo usa su propio color.
        static readonly Color[] coloresEjemplo = { Color.FromArgb(37, 99, 235), Color.FromArgb(234, 88, 12), Color.FromArgb(22, 163, 74) };

        // Crea la ventana con el tema y el icono de la aplicación.
        public FormEstiloTrayectoria()
        {
            InitializeComponent();
            this.Icon = LogoApp.Icono();
            Tema.Aplicar(this);
            panelVistaPrevia.BackColor = Tema.EspacioAereo;
            lblAyuda.ForeColor = Tema.TextoSecundario;

            // Doble búfer en la vista previa para que no parpadee al mover el grosor.
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panelVistaPrevia, new object[] { true });
        }

        // Recibe la lista de vuelos para poder elegir uno concreto en el desplegable.
        // Parámetro: lista, los vuelos de la simulación (puede estar vacía).
        public void SetListaVuelos(FlightPlanList lista)
        {
            if (lista != null)
                ListaVuelos = lista;
        }

        // Al abrir la ventana se rellena el desplegable y se muestra el estilo general.
        private void FormEstiloTrayectoria_Load(object sender, EventArgs e)
        {
            cmbVuelo.Items.Clear();
            cmbVuelo.Items.Add("Todos los vuelos");
            for (int i = 0; i < ListaVuelos.GetNumber(); i++)
            {
                FlightPlan vuelo = ListaVuelos.GetFlightPlan(i);
                if (vuelo != null)
                    cmbVuelo.Items.Add(vuelo.GetId());
            }
            cmbVuelo.SelectedIndex = 0;
        }

        // Devuelve el vuelo seleccionado en el desplegable, o null si está seleccionado "Todos los vuelos".
        FlightPlan VueloSeleccionado()
        {
            if (cmbVuelo.SelectedIndex <= 0)
                return null;
            string id = cmbVuelo.SelectedItem.ToString();
            for (int i = 0; i < ListaVuelos.GetNumber(); i++)
            {
                FlightPlan vuelo = ListaVuelos.GetFlightPlan(i);
                if (vuelo != null && vuelo.GetId() == id)
                    return vuelo;
            }
            return null;
        }

        // Al cambiar de vuelo en el desplegable, los controles muestran el estilo que tiene ahora ese vuelo.
        private void cmbVuelo_SelectedIndexChanged(object sender, EventArgs e)
        {
            FlightPlan vuelo = VueloSeleccionado();
            EstiloTrayectoria actual = vuelo == null ? EstilosTrayectoria.General : EstilosTrayectoria.Obtener(vuelo);

            cargando = true;
            chkColorPropio.Enabled = vuelo == null;   // la opción "color propio" solo tiene sentido para todos
            chkColorPropio.Checked = vuelo == null && actual.UsarColorDelVuelo;
            colorElegido = actual.ColorPara(vuelo);
            numGrosor.Value = (decimal)Math.Max(1f, Math.Min(8f, actual.Grosor));
            rbContinua.Checked = actual.Linea == TipoLinea.Continua;
            rbDiscontinua.Checked = actual.Linea == TipoLinea.Discontinua;
            rbPunteada.Checked = actual.Linea == TipoLinea.Punteada;
            cargando = false;

            ActualizarControles();
            lblEstado.Text = "";
        }

        // Construye el estilo que indican ahora los controles de la ventana.
        EstiloTrayectoria EstiloDeLosControles()
        {
            TipoLinea linea = TipoLinea.Continua;
            if (rbDiscontinua.Checked)
                linea = TipoLinea.Discontinua;
            else if (rbPunteada.Checked)
                linea = TipoLinea.Punteada;
            bool colorPropio = chkColorPropio.Enabled && chkColorPropio.Checked;
            return new EstiloTrayectoria(colorElegido, (float)numGrosor.Value, linea, colorPropio);
        }

        // Pone al día la muestra de color, activa o desactiva el botón de color y repinta la vista previa.
        void ActualizarControles()
        {
            bool colorPropio = chkColorPropio.Enabled && chkColorPropio.Checked;
            btnColor.Enabled = !colorPropio;
            panelColor.BackColor = colorPropio ? Tema.Fondo : colorElegido;
            panelVistaPrevia.Invalidate();
        }

        // Cualquier cambio en grosor, tipo de línea o "color propio" actualiza la vista previa al momento.
        private void Control_Cambiado(object sender, EventArgs e)
        {
            if (cargando)
                return;
            ActualizarControles();
            lblEstado.Text = "";
        }

        // Abre el selector de color de Windows.
        private void btnColor_Click(object sender, EventArgs e)
        {
            colorDialog.Color = colorElegido;
            colorDialog.FullOpen = true;
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                colorElegido = colorDialog.Color;
                ActualizarControles();
                lblEstado.Text = "";
            }
        }

        // Guarda el estilo elegido (para todos o para el vuelo seleccionado). La simulación se repinta sola.
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            FlightPlan vuelo = VueloSeleccionado();
            if (vuelo == null)
            {
                EstilosTrayectoria.AplicarATodos(EstiloDeLosControles());
                lblEstado.Text = "Estilo aplicado a todos los vuelos.";
            }
            else
            {
                EstilosTrayectoria.AplicarAVuelo(vuelo.GetId(), EstiloDeLosControles());
                lblEstado.Text = "Estilo aplicado a " + vuelo.GetId() + ".";
            }
            lblEstado.ForeColor = Tema.Acento;
        }

        // Vuelve al estilo por defecto en todos los vuelos.
        private void btnRestablecer_Click(object sender, EventArgs e)
        {
            EstilosTrayectoria.Restablecer();
            cmbVuelo.SelectedIndex = 0;
            cmbVuelo_SelectedIndexChanged(cmbVuelo, EventArgs.Empty);
            lblEstado.Text = "Se han restablecido los estilos por defecto.";
            lblEstado.ForeColor = Tema.Acento;
        }

        // Cierra la ventana (los estilos aplicados ya están guardados).
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Dibuja la vista previa: una pequeña porción de espacio aéreo con una o varias trayectorias de ejemplo.
        private void panelVistaPrevia_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = panelVistaPrevia.ClientSize.Width, h = panelVistaPrevia.ClientSize.Height;

            // Rejilla de fondo, como en la simulación.
            using (Pen rejilla = new Pen(Tema.Rejilla, 1))
            {
                for (int x = 20; x < w; x += 40)
                    g.DrawLine(rejilla, x, 0, x, h);
                for (int y = 20; y < h; y += 40)
                    g.DrawLine(rejilla, 0, y, w, y);
            }

            EstiloTrayectoria estilo = EstiloDeLosControles();
            FlightPlan vuelo = VueloSeleccionado();
            string nombre = vuelo == null ? "VUELO" : vuelo.GetId();

            // Si cada vuelo usa su propio color se enseñan tres líneas de colores distintos; si no, una sola.
            int lineas = estilo.UsarColorDelVuelo ? 3 : 1;
            for (int i = 0; i < lineas; i++)
            {
                float desplazamiento = (i - (lineas - 1) / 2f) * h * 0.2f;
                PointF origen = new PointF(w * 0.1f, h * 0.72f + desplazamiento);
                PointF destino = new PointF(w * 0.9f, h * 0.32f + desplazamiento);
                Color color = estilo.UsarColorDelVuelo ? coloresEjemplo[i] : estilo.Color;

                EstiloTrayectoria muestra = new EstiloTrayectoria(color, estilo.Grosor, estilo.Linea, false);
                using (Pen lapiz = muestra.CrearLapiz(null))
                {
                    g.DrawLine(lapiz, origen, destino);
                }

                // Posición del avión a mitad de camino, con su etiqueta.
                PointF avion = new PointF(origen.X + (destino.X - origen.X) * 0.55f, origen.Y + (destino.Y - origen.Y) * 0.55f);
                IconoAvion.Dibujar(g, avion, 22, IconoAvion.Rumbo(origen, destino), color, Tema.EspacioAereo);
                using (Brush texto = new SolidBrush(Tema.Texto))
                {
                    string etiqueta = lineas == 1 ? nombre : nombre + " " + (i + 1);
                    g.DrawString(etiqueta, Tema.FuenteEtiquetaVuelo, texto, avion.X + 12, avion.Y + 6);
                }
            }
        }
    }
}
