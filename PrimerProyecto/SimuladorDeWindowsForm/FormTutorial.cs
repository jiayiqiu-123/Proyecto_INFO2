using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SimuladorDeWindowsForm
{
    // Tutorial paso a paso que explica cómo se usa Skylane.
    // Cada página tiene un título y un texto; a la izquierda se dibuja una ilustración y abajo unos puntos
    // que indican en qué página se está. Se navega con los botones o con las flechas del teclado.
    public partial class FormTutorial : Form
    {
        // Contenido del tutorial: título y texto de cada página.
        static readonly string[] titulos =
        {
            "Bienvenido a Skylane",
            "Tu cuenta",
            "Introducir los vuelos",
            "Parámetros de seguridad",
            "El espacio aéreo",
            "Conflictos",
            "Información de los vuelos",
            "Personaliza Skylane"
        };

        static readonly string[] textos =
        {
            "Skylane simula el tráfico aéreo en un espacio de 800 × 550 y detecta con antelación los conflictos " +
            "entre vuelos, es decir, cuándo los círculos de seguridad de dos aviones se van a tocar.\n\n" +
            "En las siguientes páginas verás cómo usarlo paso a paso. Puedes volver a abrir este tutorial " +
            "cuando quieras desde la pantalla principal.",

            "• Inicia sesión con tu usuario y contraseña, o pulsa «Crear cuenta nueva» para registrarte.\n\n" +
            "• En el menú Cuenta (arriba a la derecha) puedes cerrar la sesión o cambiar de cuenta sin reiniciar el programa.\n\n" +
            "• Al cerrar la sesión se borran los vuelos cargados, así el siguiente usuario empieza desde cero.",

            "Hay tres formas de cargar vuelos:\n\n" +
            "• Opciones → Menu planes de vuelo: escribe cada vuelo (identificador, compañía, origen, destino, velocidad y categoría).\n" +
            "• Opciones → Cargar simulación desde fichero: abre un .txt guardado antes.\n" +
            "• Autocompletar (pantalla principal): carga 6 vuelos de prueba y abre la simulación.\n\n" +
            "Los vuelos nuevos se añaden a los que ya hay. Para empezar de cero usa Opciones → Borrar todo y empezar de cero.",

            "En Opciones → Parámetros de seguridad indica:\n\n" +
            "• Distancia de seguridad: el radio del círculo que rodea a cada avión.\n" +
            "• Tiempo de ciclo: los segundos que avanza la simulación en cada paso.\n\n" +
            "El radio depende también de la categoría del avión: Heavy ×1.5, Medium ×1 y Light ×0.75. " +
            "Por eso los aviones grandes tienen un círculo mayor.",

            "Opciones → Espacio aéreo abre la simulación:\n\n" +
            "• Mover un ciclo: avanza un paso.\n" +
            "• Iniciar simulación automática: los aviones avanzan solos; el botón Velocidad cambia entre x1, x2 y x3.\n" +
            "• Barra de tiempo: vuelve a cualquier paso anterior y continúa desde allí.\n" +
            "• Deshacer movimiento: retrocede un paso.\n" +
            "• Reiniciar simulación: devuelve los aviones a su posición, velocidad y altitud iniciales.",

            "Si dos vuelos al mismo nivel van a acercarse demasiado, Skylane te avisa al abrir la simulación.\n\n" +
            "• La ventana de aviso recomienda nuevas velocidades para evitarlo; puedes aplicarlas con un clic.\n" +
            "• También puedes resolverlo cambiando automáticamente el nivel de vuelo.\n" +
            "• Cambiar altitud / Cambiar velocidad: hazlo tú a mano.\n\n" +
            "En pantalla el círculo se rellena de rojo cuando hay conflicto, y el nivel de vuelo cambia de color " +
            "cuando el otro avión está a otra altitud (sin peligro).",

            "• Haz clic sobre un avión para ver su posición, velocidad, compañía, teléfono y email.\n" +
            "• Tabla vuelos: todos los datos de los vuelos en una tabla.\n" +
            "• Cambios de velocidad: cada cambio realizado, con el contacto de la compañía afectada.\n" +
            "• Opciones → Compañías aéreas: ver, añadir y borrar compañías.\n" +
            "• Guardar Flight Plan List en txt: guarda la simulación para continuarla más tarde.",

            "• Apariencia → Tema claro / Tema radar: cambia el aspecto de todo el programa. " +
            "También puedes hacerlo con el botón Tema de la simulación.\n\n" +
            "• Estilo de trayectorias: cambia el color, el grosor y el tipo de línea de todas las rutas o de un vuelo concreto.\n\n" +
            "¡Listo! Ya puedes empezar a simular."
        };

        int pagina = 0;

        // Crea la ventana con el tema y el icono de la aplicación y muestra la primera página.
        public FormTutorial()
        {
            InitializeComponent();
            Tema.Aplicar(this);
            this.Icon = LogoApp.Icono();
            lblPaso.ForeColor = Tema.Acento;
            lblTexto.ForeColor = Tema.Texto;

            // Doble búfer en los paneles dibujados a mano para que no parpadeen al cambiar de página.
            ActivarDobleBufer(panelIlustracion);
            ActivarDobleBufer(panelPuntos);
            MostrarPagina(0);
        }

        // Activa el doble búfer de un panel (la propiedad no es pública, por eso se usa reflexión).
        static void ActivarDobleBufer(Panel panel)
        {
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panel, new object[] { true });
        }

        // Muestra la página indicada y actualiza los botones.
        // Parámetro: numero, índice de la página (0 = primera).
        void MostrarPagina(int numero)
        {
            pagina = Math.Max(0, Math.Min(titulos.Length - 1, numero));
            lblPaso.Text = "PASO " + (pagina + 1) + " DE " + titulos.Length;
            lblTitulo.Text = titulos[pagina];
            lblTexto.Text = textos[pagina];
            btnAnterior.Enabled = pagina > 0;
            btnSiguiente.Text = pagina == titulos.Length - 1 ? "Empezar" : "Siguiente  →";
            panelIlustracion.Invalidate();
            panelPuntos.Invalidate();
        }

        // Vuelve a la página anterior del tutorial.
        private void btnAnterior_Click(object sender, EventArgs e)
        {
            MostrarPagina(pagina - 1);
        }

        // En la última página el botón cierra el tutorial.
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (pagina == titulos.Length - 1)
                Close();
            else
                MostrarPagina(pagina + 1);
        }

        // Cierra el tutorial sin terminarlo.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Flechas izquierda/derecha para cambiar de página y Escape para salir.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Right)
            {
                btnSiguiente.PerformClick();
                return true;
            }
            if (keyData == Keys.Left)
            {
                MostrarPagina(pagina - 1);
                return true;
            }
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Ilustración: en la primera página el logotipo; en las demás, una pantalla de radar con un avión
        // (que gira un poco en cada página) y el número del paso.
        private void panelIlustracion_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = panelIlustracion.ClientSize.Width, h = panelIlustracion.ClientSize.Height;
            g.Clear(Tema.Fondo);

            RectangleF tarjeta = new RectangleF(0, 0, w - 1, h - 1);
            using (GraphicsPath forma = LogoApp.Redondeado(tarjeta, 16))
            using (Brush fondo = new SolidBrush(Tema.EspacioAereo))
            using (Pen borde = new Pen(Tema.Borde))
            {
                g.FillPath(fondo, forma);
                g.DrawPath(borde, forma);
            }

            PointF centro = new PointF(w / 2f, h / 2f);
            float radio = Math.Min(w, h) * 0.42f;

            if (pagina == 0)
            {
                float lado = Math.Min(w, h) * 0.5f;
                LogoApp.DibujarLogo(g, centro.X - lado / 2, centro.Y - lado / 2, lado);
                return;
            }

            // Anillos de radar.
            using (Pen anillo = new Pen(Tema.Rejilla, 1.5f))
            {
                for (int i = 1; i <= 3; i++)
                {
                    float r = radio * i / 3;
                    g.DrawEllipse(anillo, centro.X - r, centro.Y - r, r * 2, r * 2);
                }
                g.DrawLine(anillo, centro.X - radio, centro.Y, centro.X + radio, centro.Y);
                g.DrawLine(anillo, centro.X, centro.Y - radio, centro.X, centro.Y + radio);
            }

            // Avión con su ruta, girado según la página.
            float rumbo = -35 + pagina * 25;
            double rad = rumbo * Math.PI / 180;
            PointF avion = new PointF(centro.X - (float)Math.Cos(rad) * radio * 0.35f, centro.Y - (float)Math.Sin(rad) * radio * 0.35f);
            PointF destino = new PointF(centro.X + (float)Math.Cos(rad) * radio * 0.9f, centro.Y + (float)Math.Sin(rad) * radio * 0.9f);
            using (Pen ruta = new Pen(Color.FromArgb(150, Tema.Acento), 2f))
            {
                ruta.DashStyle = DashStyle.Dash;
                g.DrawLine(ruta, avion, destino);
            }
            IconoAvion.Dibujar(g, avion, radio * 0.45f, rumbo, Tema.Acento, Tema.EspacioAereo);

            // Número del paso en un círculo, abajo a la derecha.
            float d = radio * 0.42f;
            RectangleF circulo = new RectangleF(w - d - 16, h - d - 16, d, d);
            using (Brush acento = new SolidBrush(Tema.Acento))
            using (Brush texto = new SolidBrush(Tema.TextoSobreAcento))
            using (Font fuente = new Font("Segoe UI Semibold", d * 0.42f, GraphicsUnit.Pixel))
            using (StringFormat centrado = new StringFormat())
            {
                centrado.Alignment = StringAlignment.Center;
                centrado.LineAlignment = StringAlignment.Center;
                g.FillEllipse(acento, circulo);
                g.DrawString((pagina + 1).ToString(), fuente, texto, circulo, centrado);
            }
        }

        // Puntos de progreso: el de la página actual es más largo y del color de acento.
        private void panelPuntos_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float alto = panelPuntos.ClientSize.Height;
            float d = Math.Min(10, alto * 0.6f);
            float x = 0;
            for (int i = 0; i < titulos.Length; i++)
            {
                float ancho = i == pagina ? d * 3 : d;
                using (Brush b = new SolidBrush(i == pagina ? Tema.Acento : Tema.Borde))
                using (GraphicsPath forma = LogoApp.Redondeado(new RectangleF(x, (alto - d) / 2, ancho, d), d / 2 - 0.01f))
                {
                    g.FillPath(b, forma);
                }
                x += ancho + d * 0.8f;
            }
        }
    }
}
