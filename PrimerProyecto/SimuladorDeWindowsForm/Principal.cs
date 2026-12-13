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

namespace SimuladorDeWindowsForm
{
    public partial class Principal : Form
    {
        // Variables donde se guardan los datos introducidos
        FlightPlanList ListaVuelos = new FlightPlanList();
        FlightPlan vueloprueba1;
        FlightPlan vueloprueba2;
        float distanciaSeguridad;
        double tiempoCiclo;

        string usuarioActual = "";   // usuario con la sesión abierta ("" si no hay ninguno)


        public Principal()
        {
            InitializeComponent();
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
            título_intrucciones.Text = "Hola, " + usuario + ". Así se usa Skylane:";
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

        private void temaClaro_Click(object sender, EventArgs e)
        {
            Tema.Cambiar(TipoTema.Claro);
        }

        private void temaRadar_Click(object sender, EventArgs e)
        {
            Tema.Cambiar(TipoTema.Radar);
        }

        // Abre la ventana para personalizar el estilo de las trayectorias.
        private void estiloTrayectorias_Click(object sender, EventArgs e)
        {
            FormEstiloTrayectoria f = new FormEstiloTrayectoria();
            f.SetListaVuelos(ListaVuelos);
            f.ShowDialog();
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
            btnPruebas.Size = new Size((int)(240 * f), (int)(38 * f));
            btnPruebas.Location = new Point(margen, intrucciones.Bottom + (int)(20 * f));
            panelInicio.Size = new Size(Math.Max(intrucciones.Right, título_intrucciones.Right) + margen, btnPruebas.Bottom + margen);

            int margenSuperior = fondoAnimado.AltoMarca + 10;   // espacio reservado para el logotipo
            foreach (Control tarjeta in new Control[] { panelLogin, panelInicio })
            {
                int x = (fondoAnimado.ClientSize.Width - tarjeta.Width) / 2;
                int y = margenSuperior + Math.Max(0, (fondoAnimado.ClientSize.Height - margenSuperior - tarjeta.Height) / 2);
                tarjeta.Location = new Point(Math.Max(0, x), y);
            }
            fondoAnimado.Invalidate();
        }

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
        private void btnPruebas_Click(object sender, EventArgs e)
        {
            // Botón de pruebas para comprobar que la simulación funciona correctamente con vuelos de prueba. (Con 2 vuelos)
            ListaVuelos = new FlightPlanList();
            vueloprueba1 = new FlightPlan("VLG1234", "Vueling", 50, 100, 500, 300, 10);
            vueloprueba2 = new FlightPlan("IBE1234", "Iberia", 50, 300, 500, 100, 10);

            int resultado = ListaVuelos.AddFlightPlan(vueloprueba1);
            int resultado2 = ListaVuelos.AddFlightPlan(vueloprueba2);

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

        private void compañíasAéreasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // abre la ventana que nos da la opción apra ver, añadir y eliminar las compañías
            FormCompanias f = new FormCompanias();
            f.ShowDialog();
        }

    }
}