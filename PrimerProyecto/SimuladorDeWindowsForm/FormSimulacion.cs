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
        bool enConflicto = false;
        // esto me servirá como variable para el conflicto, en el buttonPredicción
       
        int multiplicadorVelocidad = 1; // velocidad de reproducción: 1, 2 o 3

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
            // La escala es la menor de las dos proporciones (ancho y alto) para que el espacio aéreo 800x550 quepa entero sin deformarse;
            // los márgenes centran el dibujo en el panel.
            float escala = Math.Min((float)panelEspacioAereo.Width / 800, (float)panelEspacioAereo.Height / 550);
            float margenX = (panelEspacioAereo.Width - 800 * escala) / 2;
            float margenY = (panelEspacioAereo.Height - 550 * escala) / 2;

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

                    // Asignar un color único a cada vuelo
                    vuelo.SetRandomColor();
                    Color color = vuelo.GetColor();
                    using (Pen lapizTrayectoria = new Pen(color, 1))
                    {
                        graphics.DrawLine(lapizTrayectoria, OrigenX, OrigenY, FinalX, FinalY);
                    }

                    Color colorAviso = ListaVuelos.GetColorAvisoConflicto(vuelo);
                    float diametro = ListaVuelos.GetDistanciaSeguridad() * 2 * escala;
                    float esquinaX = x - ListaVuelos.GetDistanciaSeguridad() * escala;
                    float esquinaY = y - ListaVuelos.GetDistanciaSeguridad() * escala;

                    using (Pen lapizSeguridad = new Pen(Color.OrangeRed, 1))
                    {
                        lapizSeguridad.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                        graphics.DrawEllipse(lapizSeguridad, esquinaX, esquinaY, diametro, diametro);
                    }

                    if(ListaVuelos.HayConflictoActualMismaAltitud(vuelo))
                    {
                        using (Brush brochaConflicto = new SolidBrush(Color.OrangeRed))
                        {
                            graphics.FillEllipse(brochaConflicto, esquinaX, esquinaY, diametro, diametro);
                        }
                    }
                    float radioPunto = 3 * escala;
                    using (Brush brochaPunto = new SolidBrush(color))
                    {
                        graphics.FillEllipse(brochaPunto, x - radioPunto, y - radioPunto, radioPunto * 2, radioPunto * 2);
                    }

                    string textoVuelo = vuelo.GetId() + " | " + vuelo.GetVelocidad().ToString("F0") + " | ";
                    string textoAltitud = "FL" + (vuelo.GetAltitud() / 100).ToString("D3");
                    float textoX = x + 8;
                    float textoY = y + 8;
                    SizeF tamañoTexto = graphics.MeasureString(textoVuelo, this.Font);
                    graphics.DrawString(textoVuelo, this.Font, Brushes.Black, textoX, textoY);

                    Brush brochaAltitud = Brushes.Black;
                    if (ListaVuelos.HayConflictoVerticalActual(vuelo))
                        brochaAltitud = Brushes.Yellow;
                    graphics.DrawString(textoAltitud, this.Font, brochaAltitud, textoX + tamañoTexto.Width, textoY);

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
                f.SetListaConflictos(hayConflicto);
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
            enConflicto = ListaVuelos.HayConflictoTiempoReal();
            ActualizarTimeline();
            ActualizarBotonMover();
            panelEspacioAereo.Invalidate();
        }
        // Detecta si el clic cae sobre un avión y, si es así, abre su información.
        private void panelEspacioAereo_MouseClick(object sender, MouseEventArgs e)
        {
            if (ListaVuelos == null)
                return;

            //Se recorre de atrás hacia delante: si dos aviones se solapan, se elige el último dibujado (el que se ve encima).
            for (int i = ListaVuelos.GetNumber() - 1; i >= 0; i--)
            {
                FlightPlan vuelo = ListaVuelos.GetFlightPlan(i);
                if (vuelo == null)
                    continue;

                Position posicion = vuelo.GetCurrentPosition();

                // Centro del avión con la misma escala que se usa al dibujar.
                double escala = Math.Min((double)panelEspacioAereo.Width / 800, (double)panelEspacioAereo.Height / 550);
                double margenX = (panelEspacioAereo.Width - 800 * escala) / 2;
                double margenY = (panelEspacioAereo.Height - 550 * escala) / 2;
                double centroX = margenX + (posicion.GetX() + 6) * escala;
                double centroY = margenY + (posicion.GetY() + 6) * escala;

                double dx = e.X - centroX;
                double dy = e.Y - centroY;

                // Radio de clic: 15 unidades del espacio aéreo.
                double radioClic = 15 * escala;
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
                enConflicto = ListaVuelos.HayConflictoTiempoReal();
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
                f.SetListaConflictos(hayConflicto);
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
                    f1.SetListaConflictos(hayConflicto);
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
                enConflicto = ListaVuelos.HayConflictoTiempoReal();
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
            enConflicto = ListaVuelos.HayConflictoTiempoReal();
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
                    formularioConflicto.SetListaConflictos(hayConflicto);
                    formularioConflicto.ShowDialog();
                    ActualizarTimeline();
                }

                panelEspacioAereo.Invalidate();
            }
        }
    }
}



