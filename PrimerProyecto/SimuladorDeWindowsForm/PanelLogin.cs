using System;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace SimuladorDeWindowsForm
{
    // Tarjeta de inicio de sesión y registro integrada en la pantalla principal.
    // Solo recoge los datos y muestra mensajes: la comprobación en la base de datos la hace la clase Gestion.
    public partial class PanelLogin : UserControl
    {
        // Se lanza cuando el usuario inicia sesión correctamente; el parámetro es su nombre de usuario.
        public event Action<string> SesionIniciada;

        // Crea la tarjeta y la redondea.
        public PanelLogin()
        {
            InitializeComponent();
            Resize += (s, e) => { Distribuir(); Redondear(); };
        }

        // Coloca los controles en columna según el ancho de la tarjeta y ajusta su altura al contenido.
        // Se hace por código (y no con posiciones fijas) para que se vea igual con cualquier escala de pantalla.
        public void Distribuir()
        {
            float f;
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))   // pantalla completa: no obliga a crear la ventana antes de tiempo
            {
                f = g.DpiX / 96f;
            }
            int margen = (int)(28 * f);
            int ancho = Width - 2 * margen;
            int y = (int)(22 * f);

            y = Apilar(lblTitulo, margen, y, -1, (int)(2 * f));
            y = Apilar(lblSubtitulo, margen, y, -1, (int)(18 * f));
            y = Apilar(lblUsuario, margen, y, -1, (int)(4 * f));
            y = Apilar(txtUsuario, margen, y, ancho, (int)(12 * f));
            y = Apilar(lblContraseña, margen, y, -1, (int)(4 * f));
            y = Apilar(txtContraseña, margen, y, ancho, (int)(6 * f));
            lblMensaje.Height = (int)(22 * f);
            y = Apilar(lblMensaje, margen, y, ancho, (int)(6 * f));
            btnEntrar.Height = (int)(38 * f);
            y = Apilar(btnEntrar, margen, y, ancho, (int)(8 * f));
            btnRegistrar.Height = (int)(34 * f);
            y = Apilar(btnRegistrar, margen, y, ancho, 0);

            int alto = y + margen;
            if (Height != alto)
                Height = alto;   // vuelve a llamar a Distribuir, pero ya con la altura correcta
        }

        // Coloca un control en (x, y) y devuelve la coordenada y donde debe empezar el siguiente.
        // Parámetros: c, el control; x, y, posición; ancho, ancho deseado (-1 para dejar el suyo); espacio, separación inferior.
        static int Apilar(Control c, int x, int y, int ancho, int espacio)
        {
            c.Location = new Point(x, y);
            if (ancho > 0)
                c.Width = ancho;
            return c.Bottom + espacio;
        }

        // Recorta el control con esquinas redondeadas.
        void Redondear()
        {
            if (Width <= 0 || Height <= 0)
                return;
            using (System.Drawing.Drawing2D.GraphicsPath forma = LogoApp.Redondeado(new RectangleF(0, 0, Width, Height), 16))
            {
                Region anterior = Region;
                Region = new Region(forma);
                if (anterior != null)
                    anterior.Dispose();
            }
        }

        // Pinta la tarjeta con los colores del tema activo.
        public void AplicarTema()
        {
            BackColor = Tema.Superficie;
            foreach (Control hijo in Controls)
                Tema.Aplicar(hijo);
            txtUsuario.BackColor = Tema.Fondo;
            txtContraseña.BackColor = Tema.Fondo;
            lblSubtitulo.ForeColor = Tema.TextoSecundario;
            lblUsuario.ForeColor = Tema.TextoSecundario;
            lblContraseña.ForeColor = Tema.TextoSecundario;
        }

        // Deja la tarjeta lista para un nuevo inicio de sesión: campos vacíos y cursor en el usuario.
        // Parámetro: aviso, texto informativo que se muestra (puede ser una cadena vacía).
        public void Reiniciar(string aviso)
        {
            txtUsuario.Text = "";
            txtContraseña.Text = "";
            MostrarMensaje(aviso, false);
            txtUsuario.Focus();
        }

        // Muestra un mensaje dentro de la tarjeta (en lugar de abrir una ventana emergente).
        // Parámetros: texto, el mensaje; esError, true para mostrarlo en rojo.
        void MostrarMensaje(string texto, bool esError)
        {
            lblMensaje.Text = texto;
            lblMensaje.ForeColor = esError ? Tema.Error : Tema.Acento;
        }

        // Botón Entrar: comprueba usuario y contraseña con la base de datos.
        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            if (usuario == "" || txtContraseña.Text == "")
            {
                MostrarMensaje("Escribe tu usuario y tu contraseña.", true);
                return;
            }

            Gestion baseDatos = new Gestion();
            int resultado;
            try
            {
                baseDatos.Iniciar();
                resultado = baseDatos.comprobarLogin(usuario, txtContraseña.Text);
            }
            catch (Exception)
            {
                MostrarMensaje("No se puede abrir la base de datos de usuarios.", true);
                return;
            }
            finally
            {
                CerrarBaseDatos(baseDatos);
            }

            if (resultado == 0)
            {
                if (SesionIniciada != null)
                    SesionIniciada(usuario);
            }
            else if (resultado == -1)
                MostrarMensaje("El usuario no existe. Puedes crearlo con «Crear cuenta nueva».", true);
            else
            {
                MostrarMensaje("Contraseña incorrecta.", true);
                txtContraseña.SelectAll();
                txtContraseña.Focus();
            }
        }

        // Botón Crear cuenta nueva: registra el usuario con los datos escritos.
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Gestion baseDatos = new Gestion();
            int resultado;
            try
            {
                baseDatos.Iniciar();
                resultado = baseDatos.registrarUsuario(txtUsuario.Text.Trim(), txtContraseña.Text);
            }
            catch (Exception)
            {
                MostrarMensaje("No se puede abrir la base de datos de usuarios.", true);
                return;
            }
            finally
            {
                CerrarBaseDatos(baseDatos);
            }

            if (resultado == 0)
                MostrarMensaje("Cuenta creada. Ya puedes pulsar «Entrar».", false);
            else if (resultado == -1)
                MostrarMensaje("Escribe un nombre de usuario.", true);
            else if (resultado == -2)
                MostrarMensaje("Escribe una contraseña.", true);
            else
                MostrarMensaje("Ese usuario ya existe. Prueba con otro nombre.", true);
        }

        // Cierra la conexión con la base de datos sin fallar si nunca llegó a abrirse.
        // Parámetro: baseDatos, el objeto Gestion que se quiere cerrar.
        static void CerrarBaseDatos(Gestion baseDatos)
        {
            try
            {
                baseDatos.Cerrar();
            }
            catch (Exception)
            {
            }
        }

        // Intro en el usuario salta a la contraseña; Intro en la contraseña equivale a pulsar Entrar.
        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtContraseña.Focus();
            }
        }

        // Intro en la contraseña equivale a pulsar Entrar.
        private void txtContraseña_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnEntrar.PerformClick();
            }
        }
    }
}
