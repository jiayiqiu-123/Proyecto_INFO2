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
    public partial class FormSimulacion : Form
    {
        FlightPlanList ListaVuelos = new FlightPlanList();
        // esto me servirá como variable para el conflicto, en el buttonPredicción
       
        int multiplicadorVelocidad = 1; // velocidad de reproducción: 1, 2 o 3

        // Fuente de las etiquetas de la rejilla: se crea una sola vez y se reutiliza en cada repintado.
        static readonly Font FuenteRejilla = new Font("Segoe UI", 7f);

        // Temporizador solo visual: hace girar el barrido del radar cuando el tema radar está activo.
        readonly Timer timerRadar = new Timer();

        // Crea la ventana de simulación: enlaza eventos, aplica el tema y prepara el temporizador del radar.
        public FormSimulacion()
        {
            InitializeComponent();
            // Evita el parpadeo al redibujar (técnica estándar para paneles de WinForms)
            this.DoubleBuffered = true;
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, panelEspacioAereo, new object[] { true });

            // Enlazar el clic por código (evita problemas con el diseñador)
            panelEspacioAereo.MouseClick -= panelEspacioAereo_MouseClick;
            panelEspacioAereo.MouseClick += panelEspacioAereo_MouseClick;

            // Apariencia: icono, tema activo y repintado automático si cambian el tema o los estilos.
            this.Icon = LogoApp.Icono();
            timerRadar.Interval = 50;
            timerRadar.Tick += (s, e) => panelEspacioAereo.Invalidate();
            Tema.Cambiado += Tema_Cambiado;
            EstilosTrayectoria.Cambiado += Estilos_Cambiado;
            this.FormClosed += FormSimulacion_FormClosed;
            AplicarTema();
        }

        // Al cerrar la ventana se para el radar y se deja de escuchar a Tema y EstilosTrayectoria
        // (son estáticos: si no se hiciera, el formulario cerrado seguiría recibiendo avisos).
        private void FormSimulacion_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerRadar.Stop();
            timerRadar.Dispose();
            Tema.Cambiado -= Tema_Cambiado;
            EstilosTrayectoria.Cambiado -= Estilos_Cambiado;
        }

        // Pinta el formulario con el tema activo; con el tema radar arranca el barrido animado.
        private void AplicarTema()
        {
            Tema.Aplicar(this);
            panelEspacioAereo.BackColor = Tema.EspacioAereo;
            btnTema.Text = Tema.EsRadar ? "Tema: Radar" : "Tema: Claro";
            timerRadar.Enabled = Tema.EsRadar;
            panelEspacioAereo.Invalidate();
        }

        // Cuando cambia el tema se vuelve a pintar la ventana con los nuevos colores.
        private void Tema_Cambiado(object sender, EventArgs e)
        {
            AplicarTema();
        }

        // Cuando cambia algún estilo de trayectoria se repinta el espacio aéreo.
        private void Estilos_Cambiado(object sender, EventArgs e)
        {
            panelEspacioAereo.Invalidate();
        }

        // Alterna entre el tema claro y el tema radar.
        private void btnTema_Click(object sender, EventArgs e)
        {
            Tema.Cambiar(Tema.EsRadar ? TipoTema.Claro : TipoTema.Radar);
        }

        // Abre la ventana de estilos de trayectoria; los cambios se ven al momento en el panel.
        private void btnEstiloTrayectorias_Click(object sender, EventArgs e)
        {
            FormEstiloTrayectoria f = new FormEstiloTrayectoria();
            f.SetListaVuelos(ListaVuelos);
            f.ShowDialog();
        }

        // Muestra el listado de cambios de velocidad (a mano o al resolver conflictos) con el contacto de cada compañía.
        private void btnCambiosVelocidad_Click(object sender, EventArgs e)
        {
            FormCambiosVelocidad f = new FormCambiosVelocidad();
            f.SetCambios(ListaVuelos.GetCambiosVelocidad());
            f.ShowDialog();
        }

        // Dibuja el fondo del espacio aéreo según el tema.
        // Tema claro: rejilla cada 50 unidades con coordenadas. Tema radar: anillos de distancia,
        // ejes y un barrido giratorio que deja una estela, como en una pantalla de radar real.
        // Parámetros: g, superficie de dibujo; escala, margenX, margenY, conversión de coordenadas al panel.
        private void DibujarFondoEspacioAereo(Graphics g, float escala, float margenX, float margenY)
        {
            RectangleF zona = new RectangleF(margenX + 6 * escala, margenY + 6 * escala, 800 * escala, 550 * escala);
            using (Pen rejilla = new Pen(Tema.Rejilla, 1))
            using (Brush textoRejilla = new SolidBrush(Tema.TextoSecundario))
            {
                if (!Tema.EsRadar)
                {
                    for (int u = 0; u <= 800; u += 50)
                    {
                        float x = zona.X + u * escala;
                        g.DrawLine(rejilla, x, zona.Top, x, zona.Bottom);
                        if (u % 100 == 0 && u > 0 && u < 800)
                            g.DrawString(u.ToString(), FuenteRejilla, textoRejilla, x + 2, zona.Top + 2);
                    }
                    for (int u = 0; u <= 550; u += 50)
                    {
                        float y = zona.Y + u * escala;
                        g.DrawLine(rejilla, zona.Left, y, zona.Right, y);
                        if (u % 100 == 0 && u > 0)
                            g.DrawString(u.ToString(), FuenteRejilla, textoRejilla, zona.Left + 2, y + 2);
                    }
                    return;
                }

                // ---- Tema radar ----
                PointF centro = new PointF(zona.X + zona.Width / 2, zona.Y + zona.Height / 2);
                float radioMax = (float)Math.Sqrt(zona.Width * zona.Width + zona.Height * zona.Height) / 2;
                System.Drawing.Drawing2D.GraphicsState estado = g.Save();
                g.SetClip(zona);

                // Barrido: un sector brillante seguido de sectores cada vez más transparentes.
                // Se usa una sola brocha y solo se le cambia el color en cada sector (no se crea un objeto por sector).
                float angulo = (Environment.TickCount / 1000f * 72f) % 360f;   // una vuelta cada 5 s
                using (SolidBrush sector = new SolidBrush(Tema.Acento))
                {
                    for (int k = 0; k < 18; k++)
                    {
                        sector.Color = Color.FromArgb((int)(70 * (1 - k / 18f)), Tema.Acento);
                        g.FillPie(sector, centro.X - radioMax, centro.Y - radioMax, radioMax * 2, radioMax * 2, angulo - (k + 1) * 2.5f, 2.5f);
                    }
                }

                // Anillos de distancia cada 100 unidades, con su etiqueta.
                for (int r = 100; r * escala < radioMax; r += 100)
                {
                    float rp = r * escala;
                    g.DrawEllipse(rejilla, centro.X - rp, centro.Y - rp, rp * 2, rp * 2);
                    g.DrawString(r.ToString(), FuenteRejilla, textoRejilla, centro.X + 3, centro.Y - rp + 2);
                }
                g.DrawLine(rejilla, zona.Left, centro.Y, zona.Right, centro.Y);
                g.DrawLine(rejilla, centro.X, zona.Top, centro.X, zona.Bottom);

                // Línea del barrido.
                double rad = angulo * Math.PI / 180;
                using (Pen linea = new Pen(Color.FromArgb(160, Tema.Acento), 1.5f))
                {
                    g.DrawLine(linea, centro, new PointF(centro.X + (float)Math.Cos(rad) * radioMax, centro.Y + (float)Math.Sin(rad) * radioMax));
                }
                g.Restore(estado);
            }
        }

        // Recibe la lista de vuelos que se va a simular.
        public void SetListaVuelos(FlightPlanList listaVuelos)
        {
            this.ListaVuelos = listaVuelos;
        }

        // Dibuja en el panel la trayectoria, el círculo de seguridad y la posición actual de cada vuelo.
        private void PanelDeTrayectoria_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            // La escala es la menor de las dos proporciones (ancho y alto) para que el espacio aéreo 800x550 quepa entero sin deformarse;
            // los márgenes centran el dibujo en el panel.
            float escala = Math.Min((float)panelEspacioAereo.Width / 800, (float)panelEspacioAereo.Height / 550);
            float margenX = (panelEspacioAereo.Width - 800 * escala) / 2;
            float margenY = (panelEspacioAereo.Height - 550 * escala) / 2;

            DibujarFondoEspacioAereo(graphics, escala, margenX, margenY);

            for (int i = 0; i < ListaVuelos.GetNumber(); i++)
            {
                FlightPlan vuelo = ListaVuelos.GetFlightPlan(i);
                if (vuelo == null)
                {
                    return;
                }
                else
                {
                    // Convertir las coordenadas del espacio aéreo al tamaño del panel.
                    Position posicion = vuelo.GetCurrentPosition();
                    float x = margenX + Convert.ToSingle(posicion.GetX() + 6) * escala;
                    float y = margenY + Convert.ToSingle(posicion.GetY() + 6) * escala;

                    float OrigenX = margenX + Convert.ToSingle(vuelo.GetInitialPosition().GetX() + 6) * escala;
                    float OrigenY = margenY + Convert.ToSingle(vuelo.GetInitialPosition().GetY() + 6) * escala;
                    float FinalX = margenX + Convert.ToSingle(vuelo.GetFinalPosition().GetX() + 6) * escala;
                    float FinalY = margenY + Convert.ToSingle(vuelo.GetFinalPosition().GetY() + 6) * escala;

                    // La trayectoria se dibuja con el estilo elegido por el usuario (color, grosor y tipo de línea).
                    EstiloTrayectoria estilo = EstilosTrayectoria.Obtener(vuelo);
                    Color color = estilo.ColorPara(vuelo);
                    using (Pen lapizTrayectoria = estilo.CrearLapiz(vuelo))
                    {
                        graphics.DrawLine(lapizTrayectoria, OrigenX, OrigenY, FinalX, FinalY);
                    }

                    Color colorAviso = ListaVuelos.GetColorAvisoConflicto(vuelo);
                    // Cada vuelo tiene su propio radio de seguridad según su categoría (Heavy, Medium o Light).
                    float radioSeguridad = ListaVuelos.GetRadioSeguridad(vuelo);
                    float diametro = radioSeguridad * 2 * escala;
                    float esquinaX = x - radioSeguridad * escala;
                    float esquinaY = y - radioSeguridad * escala;

                    using (Pen lapizSeguridad = new Pen(Tema.CirculoSeguridad, 1))
                    {
                        lapizSeguridad.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                        graphics.DrawEllipse(lapizSeguridad, esquinaX, esquinaY, diametro, diametro);
                    }

                    if(ListaVuelos.HayConflictoActualMismaAltitud(vuelo))
                    {
                        // Relleno semitransparente: se ve la alarma sin tapar lo que hay debajo.
                        using (Brush brochaConflicto = new SolidBrush(Color.FromArgb(120, Color.OrangeRed)))
                        {
                            graphics.FillEllipse(brochaConflicto, esquinaX, esquinaY, diametro, diametro);
                        }
                    }
                    // Posición actual: un avión visto desde arriba que apunta en la dirección de su trayectoria.
                    // El icono también es algo más grande para Heavy y más pequeño para Light.
                    float tamañoAvion = Math.Max(16, 28 * escala) * (0.6f + 0.4f * vuelo.GetFactorSeguridad());
                    float rumbo = IconoAvion.Rumbo(new PointF(OrigenX, OrigenY), new PointF(FinalX, FinalY));
                    IconoAvion.Dibujar(graphics, new PointF(x, y), tamañoAvion, rumbo, color, Tema.EspacioAereo);

                    string textoVuelo = vuelo.GetId() + " (" + vuelo.GetLetraCategoria() + ") | " + vuelo.GetVelocidad().ToString("F0") + " | ";
                    string textoAltitud = "FL" + (vuelo.GetAltitud() / 100).ToString("D3");
                    float textoX = x + tamañoAvion / 2 + 4;
                    float textoY = y + tamañoAvion / 2 - 2;
                    SizeF tamañoTexto = graphics.MeasureString(textoVuelo, this.Font);
                    Color colorAltitud = ListaVuelos.HayConflictoVerticalActual(vuelo) ? Tema.AvisoVertical : Tema.Texto;
                    using (Brush brochaTexto = new SolidBrush(Tema.Texto))
                    using (Brush brochaAltitud = new SolidBrush(colorAltitud))
                    {
                        graphics.DrawString(textoVuelo, this.Font, brochaTexto, textoX, textoY);
                        graphics.DrawString(textoAltitud, this.Font, brochaAltitud, textoX + tamañoTexto.Width, textoY);
                    }

                    SizeF tamañoAltitud = graphics.MeasureString(textoAltitud, this.Font);
                    if (colorAviso != Color.Empty)
                    {
                        using (Brush brochaAviso = new SolidBrush(colorAviso))
                        {
                            float diametroAviso = 9;
                            float circuloX = textoX + tamañoTexto.Width + tamañoAltitud.Width + 4;
                            float circuloY = textoY + (tamañoTexto.Height - diametroAviso) / 2 - 2;
                            graphics.FillEllipse(brochaAviso, circuloX, circuloY, diametroAviso, diametroAviso);
                        }
                    }
                }
            }
        }

        // Al abrir el formulario deja la simulación en su estado inicial y avisa si se prevé algún conflicto.
        private void FormSimulacion_Load(object sender, EventArgs e)
        {
            if (timerSimulacion.Enabled == true)
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                btnMover.Enabled = true;
                ActualizarBotonMover();
            }
            for (int i = 0; i < ListaVuelos.GetNumber(); i++)
            {
                ListaVuelos.GetFlightPlan(i).Restart();
                ListaVuelos.GetFlightPlan(i).RestaurarVelocidadesOriginales();
                ListaVuelos.GetFlightPlan(i).RestaurarAltitudOriginal();
            }

            ListaVuelos.LimpiarHistorial();
            ActualizarTimeline();
            ActualizarBotonMover();
            buttonDeshacer.Enabled = false; // Limpiar el historial de estados anteriores al cargar la simulación
            panelEspacioAereo.Invalidate();

            FlightPlanList hayConflicto = ListaVuelos.EncontrarConflicto();
            if (hayConflicto != null)
            {
                FormConflicto f = new FormConflicto();
                f.SetListaConflictos(ListaVuelos);
                f.ShowDialog();
                ActualizarTimeline();
                panelEspacioAereo.Invalidate();
            }
        }
        // Mover solo está activo si la simulación automática no corre y todavía quedan vuelos en el aire.
        private void ActualizarBotonMover()
        {
            btnMover.Enabled = !timerSimulacion.Enabled && !ListaVuelos.HasAllArrived();
        }
        // Avanza un ciclo de simulación manualmente y redibuja el panel.
        private void btnMover_Click(object sender, EventArgs e)
        {
            ListaVuelos.AvanzarPaso();
            buttonDeshacer.Enabled = ListaVuelos.PuedeDeshacer();
            ActualizarTimeline();
            ActualizarBotonMover();
            panelEspacioAereo.Invalidate();
        }
        // Detecta si el clic cae sobre un avión y, si es así, abre su información.
        private void panelEspacioAereo_MouseClick(object sender, MouseEventArgs e)
        {
            if (ListaVuelos == null)
                return;

            // Escala y márgenes (los mismos que al dibujar): se calculan una sola vez, fuera del bucle.
            double escala = Math.Min((double)panelEspacioAereo.Width / 800, (double)panelEspacioAereo.Height / 550);
            double margenX = (panelEspacioAereo.Width - 800 * escala) / 2;
            double margenY = (panelEspacioAereo.Height - 550 * escala) / 2;
            // Radio de clic: 15 unidades del espacio aéreo.
            double radioClic = 15 * escala;

            //Se recorre de atrás hacia delante: si dos aviones se solapan, se elige el último dibujado (el que se ve encima).
            for (int i = ListaVuelos.GetNumber() - 1; i >= 0; i--)
            {
                FlightPlan vuelo = ListaVuelos.GetFlightPlan(i);
                if (vuelo == null)
                    continue;

                // Centro del avión en el panel.
                Position posicion = vuelo.GetCurrentPosition();
                double centroX = margenX + (posicion.GetX() + 6) * escala;
                double centroY = margenY + (posicion.GetY() + 6) * escala;

                double dx = e.X - centroX;
                double dy = e.Y - centroY;
                //Se comparan distancias al cuadrado (dx² + dy² <= radio²) para no calcular la raíz cuadrada.
                if (dx * dx + dy * dy <= radioClic * radioClic)
                {
                    FormInformacionAvion formulario = new FormInformacionAvion();
                    formulario.SetVuelo(vuelo);
                    formulario.ShowDialog();
                    return;
                }
            }
        }

        //Alterna la simulación automática: la inicia (y bloquea el botón Mover) o la detiene.
        private void btnIniciarAutomatico_Click(object sender, EventArgs e)
        {
            if (timerSimulacion.Enabled == false)
            {
                timerSimulacion.Interval = 200 / multiplicadorVelocidad;
                timerSimulacion.Start();
                btnSimulacionAutomatica.Text = "Detener simulación automática";
                btnMover.Enabled = false;
            }
            else
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                btnMover.Enabled = true;
                ActualizarBotonMover();
            }
        }

        //Cada 200 ms avanza un ciclo de simulación; se detiene cuando todos los vuelos han llegado.
        private void timerSimulacion_Tick(object sender, EventArgs e)
        {
            if (ListaVuelos.HasAllArrived())
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                btnMover.Enabled = true;
                ActualizarBotonMover();
            }
            else
            {
                ListaVuelos.AvanzarPaso();
                buttonDeshacer.Enabled = ListaVuelos.PuedeDeshacer();
                ActualizarTimeline();
                panelEspacioAereo.Invalidate();
            }
        }

        //Abre la tabla con los datos de todos los vuelos.
        private void buttonVerTablaVuelos_Click(object sender, EventArgs e)
        {
            FormTablaVuelos fTabla = new FormTablaVuelos();
            fTabla.SetListaVuelos(ListaVuelos);
            fTabla.ShowDialog();
        }

        //Predice si los círculos de seguridad se van a tocar y lo indica con un mensaje.
        private void buttonPrediccion_Click(object sender, EventArgs e)
        {
            FlightPlanList hayConflicto = ListaVuelos.EncontrarConflicto();
            if (hayConflicto != null)
                MessageBox.Show("Los círculos de seguridad se tocarán.");
            else
                MessageBox.Show("Los círculos de seguridad no se tocarán.");
        }

        //Reinicia la simulación: vuelos a su posición y velocidad originales, historial vacío y aviso de conflictos.
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            if (timerSimulacion.Enabled == true)
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                btnMover.Enabled = true;
                ActualizarBotonMover();
            }
            for (int i = 0; i < ListaVuelos.GetNumber(); i++)
            {
                ListaVuelos.GetFlightPlan(i).Restart();
                ListaVuelos.GetFlightPlan(i).RestaurarVelocidadesOriginales();
                ListaVuelos.GetFlightPlan(i).RestaurarAltitudOriginal();
            }
            ListaVuelos.LimpiarHistorial();
            ActualizarTimeline();
            ActualizarBotonMover();
            buttonDeshacer.Enabled = false; // Limpiar el historial de estados anteriores al reiniciar la simulación
            panelEspacioAereo.Invalidate();
            FlightPlanList hayConflicto = ListaVuelos.EncontrarConflicto();
            if (hayConflicto != null)
            {
                FormConflicto f = new FormConflicto();
                f.SetListaConflictos(ListaVuelos);
                f.ShowDialog();
                ActualizarTimeline();
                panelEspacioAereo.Invalidate();
            }
        }

        //Abre el formulario para cambiar velocidades y, si se aceptan, reinicia la simulación con las nuevas.
        private void btnCambiarVelocidad_Click(object sender, EventArgs e)
        {
            if (timerSimulacion.Enabled == true)
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                btnMover.Enabled = true;
                ActualizarBotonMover();
            }
            FormCambiarVelocidad f = new FormCambiarVelocidad();
            f.SetListaVuelos(ListaVuelos);
            f.ShowDialog();
            if (f.GetCambiosAceptados() == true)
            {
                //Aquí solo se llama a Restart() y no a RestaurarVelocidadesOriginales(), para conservar las velocidades recién cambiadas.
                for (int i = 0; i < ListaVuelos.GetNumber(); i++)
                {
                    ListaVuelos.GetFlightPlan(i).Restart();
                }
                ListaVuelos.LimpiarHistorial();
                ActualizarTimeline();
                ActualizarBotonMover();
                buttonDeshacer.Enabled = false; // Limpiar el historial de estados anteriores al cambiar la velocidad
                FlightPlanList hayConflicto = ListaVuelos.EncontrarConflicto();
                if (hayConflicto != null)
                {
                    FormConflicto f1 = new FormConflicto();
                    f1.SetListaConflictos(ListaVuelos);
                    f1.ShowDialog();
                    ActualizarTimeline();
                }
                panelEspacioAereo.Invalidate();
            }
        }

        //Detiene la simulación automática y abre el formulario para guardar los planes de vuelo en un .txt.
        private void GuardarFlightPlanList_Click(object sender, EventArgs e)
        {
            if (timerSimulacion.Enabled == true)
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                btnMover.Enabled = true;
                ActualizarBotonMover();
            }
            FormNombrarTXT f = new FormNombrarTXT();
            f.SetFlightPlanList(ListaVuelos);
            f.ShowDialog();
        }

        //Deshace el último paso de la simulación si hay estados anteriores guardados.
        private void buttonDeshacer_Click(object sender, EventArgs e)
        {
            // Comprueba si la simulación automática(el temporizador) está en marcha.
            // Si está encendida, la detiene para que los aviones no sigan avanzando solos al deshacer.
            if (timerSimulacion.Enabled)
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                btnMover.Enabled = true; // Activa el botón de deshacer si hay un estado anterior disponible
                ActualizarBotonMover();
            }
            if (ListaVuelos.PuedeDeshacer()) // Comprobar si hay estados anteriores en la pila
            {
                ListaVuelos.DeshacerPaso();
                ActualizarTimeline();
                ActualizarBotonMover();
                panelEspacioAereo.Invalidate();
                buttonDeshacer.Enabled = ListaVuelos.PuedeDeshacer(); // Comprueba si quedan más pasos en la pila; si ya no quedan (devuelve false), desactiva el botón Deshacer
            }
        }

        // Pone la barra de tiempo y su etiqueta al día con el estado de ListaVuelos.
        // Primero se cambia el máximo y después el valor (si no, el valor podría quedar fuera de rango).
        private void ActualizarTimeline()
        {
            trackBarTimeline.Maximum = Math.Max(ListaVuelos.GetPasosTotales(), ListaVuelos.GetPasoMaximo());
            trackBarTimeline.Value = ListaVuelos.GetPasoActual();
            lblPaso.Text = "Paso: " + ListaVuelos.GetPasoActual() + " / " + trackBarTimeline.Maximum;
            ActualizarCronometro();
        }

        // Escribe el tiempo transcurrido según el paso actual (cada paso equivale a 200 ms de simulación a velocidad x1).
        private void ActualizarCronometro()
        {
            int ms = ListaVuelos.GetPasoActual() * 200;
            lblCronometro.Text = "Tiempo: " + TimeSpan.FromMilliseconds(ms).ToString(@"mm\:ss\.f");
        }

        // Cambia la velocidad de reproducción: x1 -> x2 -> x3 -> x1.
        private void btnVelocidadReproduccion_Click(object sender, EventArgs e)
        {
            multiplicadorVelocidad++;
            if (multiplicadorVelocidad > 3)
                multiplicadorVelocidad = 1;
            btnVelocidadReproduccion.Text = "Velocidad: x" + multiplicadorVelocidad;
            timerSimulacion.Interval = 200 / multiplicadorVelocidad;
        }

        // Al mover la barra de tiempo se salta al paso elegido (hacia atrás o hacia delante) y se repinta.
        private void trackBarTimeLine_Scroll(object sender, EventArgs e)
        {
            if (timerSimulacion.Enabled == true)
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                btnMover.Enabled = true;
                ActualizarBotonMover();
            }
            ListaVuelos.IrAPaso(trackBarTimeline.Value);
            ActualizarTimeline();
            ActualizarBotonMover();
            buttonDeshacer.Enabled = ListaVuelos.PuedeDeshacer();
            panelEspacioAereo.Invalidate();
        }

        // Abre el formulario en modo altitud y aplica los cambios aceptados.
        private void btnCambiarAltitud_Click(object sender, EventArgs e)
        {
            if (timerSimulacion.Enabled)
            {
                timerSimulacion.Stop();
                btnSimulacionAutomatica.Text = "Iniciar simulación automática";
                ActualizarBotonMover();
            }

            FormCambiarVelocidad formulario = new FormCambiarVelocidad();
            formulario.SetListaVuelos(ListaVuelos);
            formulario.SetModoAltitud(true);
            formulario.ShowDialog();

            if (formulario.GetCambiosAceptados())
            {
                for (int i = 0; i < ListaVuelos.GetNumber(); i++)
                    ListaVuelos.GetFlightPlan(i).Restart();

                ListaVuelos.LimpiarHistorial();
                ActualizarTimeline();
                ActualizarBotonMover();
                buttonDeshacer.Enabled = false;

                FlightPlanList hayConflicto = ListaVuelos.EncontrarConflicto();
                if (hayConflicto != null)
                {
                    FormConflicto formularioConflicto = new FormConflicto();
                    formularioConflicto.SetListaConflictos(ListaVuelos);
                    formularioConflicto.ShowDialog();
                    ActualizarTimeline();
                }

                panelEspacioAereo.Invalidate();
            }
        }
    }
}

