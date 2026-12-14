using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;
using System.Media;

namespace SimuladorDeWindowsForm
{
    public partial class Principal : Form
    {
        // Variables donde se guardan los datos introducidos
        FlightPlanList ListaVuelos = new FlightPlanList();
        float distanciaSeguridad;
        double tiempoCiclo;

        string usuarioActual = "";   // usuario con la sesión abierta ("" si no hay ninguno)

        SoundPlayer musica = new SoundPlayer("musica.wav");     // música de fondo
        bool musicaActivada = false;

        // iconos del botón de música
        string iconoMusicaOn = "\U0001F50A";    // 🔊 altavoz
        string iconoMusicaOff = "\U0001F507";   // 🔇 altavoz tachado

        // Crea la ventana principal: icono, tamaño inicial, eventos de login y de tema, y colores del tema.
        public Principal()
        {
            InitializeComponent();
            menuMusica.Text = iconoMusicaOff;
            this.Icon = LogoApp.Icono();
            AjustarTamañoInicial();
            panelLogin.SesionIniciada += PanelLogin_SesionIniciada;
            Tema.Cambiado += Tema_Cambiado;
            AplicarTema();
        }

        // Al arrancar se muestra la tarjeta de inicio de sesión integrada en la pantalla principal.
        private void Principal_Load(object sender, EventArgs e)
        {
            MostrarLogin("");
        }

        // Al cerrar la ventana se deja de escuchar el cambio de tema.
        private void Principal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Tema.Cambiado -= Tema_Cambiado;
        }

        // ---------------------- Sesión de usuario ----------------------

        // Muestra la tarjeta de inicio de sesión y bloquea las opciones que requieren una sesión abierta.
        // Parámetro: aviso, mensaje informativo para la tarjeta (por ejemplo, "Sesión cerrada").
        private void MostrarLogin(string aviso)
        {
            panelInicio.Visible = false;
            panelLogin.Visible = true;
            opcionesToolStripMenuItem.Enabled = false;
            cuentaToolStripMenuItem.Visible = false;
            ColocarTarjetas();
            panelLogin.Reiniciar(aviso);
        }

        // Se ejecuta cuando la tarjeta de login confirma un usuario y contraseña correctos.
        // Parámetro: usuario, el nombre del usuario que ha entrado.
        private void PanelLogin_SesionIniciada(string usuario)
        {
            usuarioActual = usuario;
            panelLogin.Visible = false;
            título_intrucciones.Text = "Hola, " + usuario + ". Bienvenido/a a Skylane";
            panelInicio.Visible = true;
            opcionesToolStripMenuItem.Enabled = true;
            cuentaToolStripMenuItem.Text = "Cuenta: " + usuario;
            cuentaToolStripMenuItem.Visible = true;
            ColocarTarjetas();
        }

        // Cierra la sesión actual sin reiniciar la aplicación. Se descartan los vuelos y parámetros
        // cargados, para que el siguiente usuario empiece desde cero.
        // Parámetros: aviso, mensaje que verá el siguiente usuario en la tarjeta de login.
        // Devuelve true si se ha cerrado la sesión y false si el usuario ha cancelado.
        private bool CerrarSesion(string aviso)
        {
            DialogResult respuesta = MessageBox.Show(
                "Se cerrará la sesión de " + usuarioActual + ".\nLos vuelos que no hayas guardado en un fichero se perderán.\n\n¿Quieres continuar?",
                "Skylane", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                return false;

            ListaVuelos = new FlightPlanList();
            distanciaSeguridad = 0;
            tiempoCiclo = 0;
            usuarioActual = "";
            MostrarLogin(aviso);
            return true;
        }

        // Menú Cuenta → Cerrar sesión.
        private void cerrarSesion_Click(object sender, EventArgs e)
        {
            CerrarSesion("Has cerrado la sesión correctamente.");
        }

        // Menú Cuenta → Cambiar de cuenta.
        private void cambiarCuenta_Click(object sender, EventArgs e)
        {
            CerrarSesion("Inicia sesión con la otra cuenta.");
        }

        // ---------------------- Apariencia ----------------------

        // Pinta la pantalla principal con el tema activo y marca en el menú el tema elegido.
        private void AplicarTema()
        {
            Tema.Aplicar(menuStrip1);
            panelLogin.AplicarTema();
            panelInicio.BackColor = Tema.Superficie;
            foreach (Control hijo in panelInicio.Controls)
                Tema.Aplicar(hijo);
            intrucciones.ForeColor = Tema.TextoSecundario;
            temaClaroToolStripMenuItem.Checked = !Tema.EsRadar;
            temaRadarToolStripMenuItem.Checked = Tema.EsRadar;
            fondoAnimado.Invalidate();
        }

        // Cuando cambia el tema (desde aquí o desde la simulación) se repinta la pantalla.
        private void Tema_Cambiado(object sender, EventArgs e)
        {
            AplicarTema();
        }

        // Menú Apariencia → Tema claro.
        private void temaClaro_Click(object sender, EventArgs e)
        {
            Tema.Cambiar(TipoTema.Claro);
        }

        // Menú Apariencia → Tema radar (oscuro).
        private void temaRadar_Click(object sender, EventArgs e)
        {
            Tema.Cambiar(TipoTema.Radar);
        }

        // Al cambiar el tamaño de la ventana se vuelven a centrar las tarjetas.
        private void Principal_Resize(object sender, EventArgs e)
        {
            ColocarTarjetas();
        }

        // Factor de escala de la pantalla (1 = 100 %).
        private float EscalaPantalla()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))   // pantalla completa: no obliga a crear la ventana antes de tiempo
            {
                return g.DpiX / 96f;
            }
        }

        // Da a la ventana un tamaño cómodo para ver el logotipo y las tarjetas, sin salirse de la pantalla.
        private void AjustarTamañoInicial()
        {
            float f = EscalaPantalla();
            Rectangle pantalla = Screen.PrimaryScreen.WorkingArea;
            int ancho = Math.Min((int)(1120 * f), pantalla.Width - 40);
            int alto = Math.Min((int)(760 * f), pantalla.Height - 40);
            MinimumSize = new Size(Math.Min((int)(900 * f), ancho), Math.Min((int)(640 * f), alto));
            Size = new Size(ancho, alto);
        }

        // Centra las tarjetas (login e instrucciones) debajo del logotipo y ajusta su tamaño al contenido.
        private void ColocarTarjetas()
        {
            float f = EscalaPantalla();
            panelLogin.Width = (int)(380 * f);
            panelLogin.Distribuir();

            // Tarjeta de instrucciones: título, texto y botón uno debajo de otro.
            int margen = (int)(28 * f);
            título_intrucciones.Location = new Point(margen, (int)(22 * f));
            intrucciones.Location = new Point(margen, título_intrucciones.Bottom + (int)(12 * f));
            btnPruebas.Size = new Size((int)(250 * f), (int)(38 * f));
            btnPruebas.Location = new Point(margen, intrucciones.Bottom + (int)(20 * f));
            btnTutorial.Size = btnPruebas.Size;
            btnTutorial.Location = new Point(btnPruebas.Right + (int)(12 * f), btnPruebas.Top);
            int anchoContenido = Math.Max(Math.Max(intrucciones.Right, título_intrucciones.Right), btnTutorial.Right);
            panelInicio.Size = new Size(anchoContenido + margen, btnPruebas.Bottom + margen);

            int margenSuperior = fondoAnimado.AltoMarca + 10;   // espacio reservado para el logotipo
            foreach (Control tarjeta in new Control[] { panelLogin, panelInicio })
            {
                int x = (fondoAnimado.ClientSize.Width - tarjeta.Width) / 2;
                int y = margenSuperior + Math.Max(0, (fondoAnimado.ClientSize.Height - margenSuperior - tarjeta.Height) / 2);
                tarjeta.Location = new Point(Math.Max(0, x), y);
            }
            fondoAnimado.Invalidate();
        }

        // Menú Opciones → Menu planes de vuelo: abre la ventana para añadir un vuelo a la lista.
        private void menuPlanesDeVuelo_Click(object sender, EventArgs e)
        {
            // Abre el formulario de planes de vuelo de forma modal y actualiza ListaVuelos y sus parámetros si la nueva lista tiene vuelos.
            FormPlanesDeVuelo f = new FormPlanesDeVuelo();
            f.SetFlightPlanList(ListaVuelos);
            f.ShowDialog();
            FlightPlanList nueva = f.GetFlightPlanList();
            if (nueva.GetNumber() > 0)
            {
                ListaVuelos = nueva;
                ListaVuelos.SetDistanciaSeguridad(distanciaSeguridad);
                ListaVuelos.SetTiempoCiclo(tiempoCiclo);
            }
        }

        // Menú Opciones → Parámetros de seguridad: pide la distancia de seguridad y el tiempo de ciclo.
        private void parámetrosDeSeguridad_Click(object sender, EventArgs e)
        {
            //Abre el formulario de parámetros de forma modal y actualiza distanciaSeguridad, tiempoCiclo y ListaVuelos si ambos valores son mayores que 0.
            FormParametros f = new FormParametros();
            f.ShowDialog();
            if (f.GetDistSeguridad() > 0 && f.GetTiempoCiclo() > 0)
            {
                distanciaSeguridad = f.GetDistSeguridad();
                tiempoCiclo = f.GetTiempoCiclo();
                ListaVuelos.SetDistanciaSeguridad(distanciaSeguridad);
                ListaVuelos.SetTiempoCiclo(tiempoCiclo);
                MessageBox.Show("Parámetros guardados.");
            }
        }
        // Menú Opciones → Espacio aéreo: abre la simulación si hay vuelos y parámetros.
        private void espacioAéreo_Click(object sender, EventArgs e)
        {
            // Revisa los datos de la ListaVuelos y abre FormSimulacion de forma modal con dichos datos si están todos correctamente introducidos.
            if (ListaVuelos == null || ListaVuelos.GetNumber() == 0)
            {
                MessageBox.Show("No se puede acceder al espacio aéreo hasta que haya un archivo de flight plan seleccionado o planes de vuelo configurados.");
                return;
            }

            for (int i = 0; i < ListaVuelos.GetNumber(); i++)
            {
                FlightPlan vuelo = ListaVuelos.GetFlightPlan(i);
                if (vuelo == null)
                {
                    MessageBox.Show("Primero introduce los planes de vuelo.");
                    return;
                }
            }
            if (distanciaSeguridad <= 0 || tiempoCiclo <= 0)
            {
                MessageBox.Show("Primero introduce la distancia de seguridad y el tiempo de ciclo.");
                return;
            }
            FormSimulacion formulario = new FormSimulacion();
            formulario.SetListaVuelos(ListaVuelos);
            formulario.ShowDialog();
        }
        // Botón Autocompletar: carga 6 vuelos de prueba con sus parámetros y abre la simulación.
        private void btnPruebas_Click(object sender, EventArgs e)
        {
            // Botón de pruebas: carga 6 vuelos de ejemplo (algunos se cruzan para poder ver conflictos) y abre la simulación.
            ListaVuelos = new FlightPlanList();
            ListaVuelos.AddFlightPlan(new FlightPlan("VLG1234", "Vueling", 50, 100, 500, 300, 10));
            ListaVuelos.AddFlightPlan(new FlightPlan("IBE1234", "Iberia", 50, 300, 500, 100, 10));
            ListaVuelos.AddFlightPlan(new FlightPlan("RYR4521", "Ryanair", 80, 500, 720, 430, 12));
            ListaVuelos.AddFlightPlan(new FlightPlan("AEA2210", "Air Europa", 740, 60, 160, 480, 9));
            ListaVuelos.AddFlightPlan(new FlightPlan("DLH0880", "Lufthansa", 420, 30, 440, 520, 8));
            ListaVuelos.AddFlightPlan(new FlightPlan("AFR1650", "Air France", 760, 280, 60, 220, 11));
            // Categorías variadas para ver los distintos círculos de seguridad.
            ListaVuelos.GetFlightPlan(1).SetCategoria(CategoriaAvion.Heavy);
            ListaVuelos.GetFlightPlan(3).SetCategoria(CategoriaAvion.Heavy);
            ListaVuelos.GetFlightPlan(2).SetCategoria(CategoriaAvion.Light);

            distanciaSeguridad = 20;
            tiempoCiclo = 1;
            ListaVuelos.SetDistanciaSeguridad(distanciaSeguridad);
            ListaVuelos.SetTiempoCiclo(tiempoCiclo);

            FormSimulacion formulario = new FormSimulacion();
            formulario.SetListaVuelos(ListaVuelos);
            formulario.ShowDialog();
        }

        // Abre un cuadro de diálogo para seleccionar un fichero de vuelos, lo carga en ListaVuelos y actualiza distanciaSeguridad y tiempoCiclo si los datos son válidos.
        private void cargarPlanesDeVueloDesdeFichero_Click(object sender, EventArgs e)
        {
            // para abrir el explorador de archivos y seleccionar el fichero
            OpenFileDialog dialogo = new OpenFileDialog();
            // título de la ventana
            dialogo.Title = "Selecciona el fichero de estado de simulación";
            // tipos de fichero que se pueden elegir (texto a mostrar | filtro)
            dialogo.Filter = "Ficheros de texto (*.txt)|*.txt|Todos los ficheros (*.*)|*.*";

            // se muestra el explorador y se comprueba si ha pulsado "Abrir" (no "Cancelar")
            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                // se obtiene la ruta del fichero seleccionado
                string rutaFichero = dialogo.FileName;
                // si el fichero no existe (por ejemplo, se ha escrito a mano un nombre que no existe) se avisa y no se carga nada
                if (!System.IO.File.Exists(rutaFichero))
                {
                    MessageBox.Show("El fichero indicado no existe:\n" + rutaFichero, "Skylane", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // se lee el fichero: CargaDeFichero DEVUELVE una lista nueva con los vuelos (o null si hay algún error)
                // por eso hay que guardarla en una variable; si no, los vuelos leídos se pierden
                FlightPlanList listaCargada = ListaVuelos.CargaDeFichero(rutaFichero);

                // null = el fichero está mal escrito o no se ha podido leer
                if (listaCargada==null)
                {
                    MessageBox.Show("No se ha podido cargar el fichero. Compruebe que el formato y información sea el correcto");
                }
                else if (listaCargada.GetNumber() == 0)
                {
                    // el fichero se abre pero no tiene ningún vuelo
                    MessageBox.Show("El fichero está vacío.");
                }
                else
                {
                    // la lista cargada pasa a ser la lista de vuelos del programa
                    ListaVuelos = listaCargada;
                    // Los parámetros del fichero tienen prioridad; si no los trae, se mantienen los ya configurados.
                    if (ListaVuelos.GetDistanciaSeguridad() > 0)
                        distanciaSeguridad = (float)ListaVuelos.GetDistanciaSeguridad();
                    if (ListaVuelos.GetTiempoCiclo() > 0)
                        tiempoCiclo = ListaVuelos.GetTiempoCiclo();

                    ListaVuelos.SetDistanciaSeguridad(distanciaSeguridad);
                    ListaVuelos.SetTiempoCiclo(tiempoCiclo);

                    MessageBox.Show("Estado de simulación cargado desde el fichero.");
                }
            }
        }

        // Abre el tutorial que explica cómo usar la aplicación.
        private void btnTutorial_Click(object sender, EventArgs e)
        {
            FormTutorial f = new FormTutorial();
            f.ShowDialog();
        }

        // Borra todos los vuelos, los parámetros de seguridad y los estilos de trayectoria para empezar desde cero.
        // (Los vuelos que se introducen o se cargan se añaden a los que ya había; esta opción permite partir de una lista vacía.)
        private void borrarTodo_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "Se borrarán todos los vuelos, los parámetros de seguridad y el registro de cambios de velocidad.\n\n¿Quieres empezar de cero?",
                "Skylane", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta != DialogResult.Yes)
                return;

            ListaVuelos = new FlightPlanList();
            distanciaSeguridad = 0;
            tiempoCiclo = 0;
            EstilosTrayectoria.Restablecer();
            MessageBox.Show("Todo borrado. Ya puedes introducir vuelos nuevos.", "Skylane", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Menú Opciones → Compañías aéreas: abre la ventana para ver, añadir y borrar compañías.
        private void compañíasAéreasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // abre la ventana que nos da la opción apra ver, añadir y eliminar las compañías
            FormCompanias f = new FormCompanias();
            f.ShowDialog();
        }

        // Botón de música: enciende la música de fondo en bucle o la apaga, y cambia el icono del altavoz.
        private void menuMusica_Click(object sender, EventArgs e)
        {
            if (musicaActivada == false)
            {
                try
                {
                    // reproducir en bucle 
                    musica.PlayLooping();
                    musicaActivada = true;
                    menuMusica.Text = iconoMusicaOn;
                }
                catch (Exception)
                {
                    MessageBox.Show("No se ha encontrado la música (musica.wav).");
                }
            }
            else
            {
                musica.Stop();
                musicaActivada = false;
                menuMusica.Text = iconoMusicaOff;
            }
        }
    }
}