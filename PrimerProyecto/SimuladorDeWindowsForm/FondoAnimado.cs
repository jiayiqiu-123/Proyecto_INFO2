using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SimuladorDeWindowsForm
{
    // Fondo animado de la pantalla principal en estilo pixel art: cielo por franjas, montañas,
    // nubes que se desplazan en tres capas (efecto parallax) y, de vez en cuando, un avión con su estela.
    // Con el tema claro es de día; con el tema radar es de noche y hay estrellas.
    // Todo se dibuja en una imagen pequeña que luego se amplía sin suavizado, de ahí el aspecto pixelado.
    public class FondoAnimado : Control
    {
        const int Pixel = 4;            // tamaño en pantalla de cada "píxel" del dibujo
        const int MaxEstela = 70;       // puntos máximos que guarda la estela del avión
        static readonly Font FuenteLema = new Font("Segoe UI", 10f);   // se crea una vez y se reutiliza en cada fotograma

        readonly Timer temporizador = new Timer();
        readonly Random azar = new Random();

        Bitmap lienzo;                  // imagen de baja resolución donde se dibuja la escena
        Bitmap montañas;                // capa fija de montañas (se regenera al cambiar tamaño o tema)
        readonly List<Nube> nubes = new List<Nube>();
        readonly List<Point> estrellas = new List<Point>();
        readonly Queue<PointF> estela = new Queue<PointF>();

        Bitmap spriteAvion;             // avión mirando a la derecha
        Bitmap spriteAvionIzq;          // el mismo avión mirando a la izquierda
        bool avionVisible = false;
        float avionX, avionY, avionVelocidad;
        int ticksHastaAvion;
        int fotograma = 0;

        // Si es true se dibujan el logotipo, el nombre y el lema en la parte superior.
        [DefaultValue(true)]
        public bool MostrarMarca { get; set; }

        // Crea el control y configura el doble búfer para que la animación no parpadee.
        public FondoAnimado()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            MostrarMarca = true;
            temporizador.Interval = 40;   // unos 25 fotogramas por segundo
            temporizador.Tick += Temporizador_Tick;
            ticksHastaAvion = 60;
        }

        // Al crearse la ventana del control se preparan los dibujos y arranca la animación
        // (no en el diseñador de Visual Studio, para no consumir recursos allí).
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            Tema.Cambiado += Tema_Cambiado;
            PrepararEscena();
            temporizador.Start();
        }

        // Libera el temporizador, las imágenes y la suscripción al cambio de tema.
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                temporizador.Stop();
                temporizador.Dispose();
                Tema.Cambiado -= Tema_Cambiado;
                LiberarImagenes();
            }
            base.Dispose(disposing);
        }

        // Cuando cambia el tema se regeneran los colores de la escena.
        void Tema_Cambiado(object sender, EventArgs e)
        {
            PrepararEscena();
            Invalidate();
        }

        // Al cambiar el tamaño de la ventana se rehace la escena para que ocupe todo el control.
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (IsHandleCreated && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                PrepararEscena();
        }

        // Ancho y alto de la escena en "píxeles" de pixel art.
        int AnchoEscena { get { return Math.Max(1, (Width + Pixel - 1) / Pixel); } }
        int AltoEscena { get { return Math.Max(1, (Height + Pixel - 1) / Pixel); } }

        // Crea el lienzo, las montañas, las estrellas, las nubes y el avión según el tamaño y el tema actuales.
        void PrepararEscena()
        {
            LiberarImagenes();
            int w = AnchoEscena, h = AltoEscena;
            lienzo = new Bitmap(w, h);
            montañas = CrearMontañas(w, h);
            spriteAvion = CrearAvion();
            spriteAvionIzq = (Bitmap)spriteAvion.Clone();
            spriteAvionIzq.RotateFlip(RotateFlipType.RotateNoneFlipX);

            estrellas.Clear();
            for (int i = 0; i < w * h / 90; i++)
                estrellas.Add(new Point(azar.Next(w), azar.Next((int)(h * 0.65))));

            // Nubes en tres capas: lejos (pequeñas y lentas), media y cerca (grandes y rápidas).
            for (int capa = 0; capa < 3; capa++)
            {
                int cantidad = 3 + capa;
                for (int i = 0; i < cantidad; i++)
                {
                    Nube n = new Nube();
                    n.Capa = capa;
                    n.Imagen = CrearNube(10 + capa * 8 + azar.Next(8), capa);
                    n.X = azar.Next(-n.Imagen.Width, w);
                    n.Y = azar.Next(2, Math.Max(3, (int)(h * (0.25 + capa * 0.15))));
                    n.Velocidad = 0.06f + capa * 0.09f + (float)azar.NextDouble() * 0.04f;
                    nubes.Add(n);
                }
            }
        }

        // Libera las imágenes de la escena si existen.
        void LiberarImagenes()
        {
            if (lienzo != null) lienzo.Dispose();
            if (montañas != null) montañas.Dispose();
            if (spriteAvion != null) spriteAvion.Dispose();
            if (spriteAvionIzq != null) spriteAvionIzq.Dispose();
            foreach (Nube n in nubes)
                n.Imagen.Dispose();
            nubes.Clear();
            lienzo = null;
            montañas = null;
            spriteAvion = null;
            spriteAvionIzq = null;
        }

        // Cada fotograma: mueve nubes y avión, decide si aparece un avión nuevo y repinta.
        void Temporizador_Tick(object sender, EventArgs e)
        {
            if (!Visible || lienzo == null)
                return;
            Form ventana = FindForm();
            if (ventana != null && ventana.WindowState == FormWindowState.Minimized)
                return;

            fotograma++;
            int w = AnchoEscena;
            foreach (Nube n in nubes)
            {
                n.X += n.Velocidad;
                if (n.X > w)   // al salir por la derecha vuelve a entrar por la izquierda
                {
                    n.X = -n.Imagen.Width;
                    n.Y = azar.Next(2, Math.Max(3, (int)(AltoEscena * (0.25 + n.Capa * 0.15))));
                }
            }
            MoverAvion(w);
            Invalidate();
        }

        // Mueve el avión y su estela; si no hay avión, cuenta el tiempo hasta lanzar el siguiente.
        // Parámetro: w, ancho de la escena.
        void MoverAvion(int w)
        {
            if (!avionVisible)
            {
                if (estela.Count > 0)
                    estela.Dequeue();          // la estela se va borrando poco a poco
                ticksHastaAvion--;
                if (ticksHastaAvion <= 0)
                {
                    avionVisible = true;
                    bool haciaDerecha = azar.Next(2) == 0;
                    avionVelocidad = (0.7f + (float)azar.NextDouble() * 0.5f) * (haciaDerecha ? 1 : -1);
                    avionX = haciaDerecha ? -spriteAvion.Width : w;
                    avionY = azar.Next(4, Math.Max(5, (int)(AltoEscena * 0.45)));
                }
                return;
            }

            avionX += avionVelocidad;
            // La estela sale de la cola del avión.
            float colaX = avionVelocidad > 0 ? avionX : avionX + spriteAvion.Width;
            estela.Enqueue(new PointF(colaX, avionY + 3));
            if (estela.Count > MaxEstela)
                estela.Dequeue();

            if (avionX > w + 2 || avionX < -spriteAvion.Width - 2)
            {
                avionVisible = false;
                ticksHastaAvion = 150 + azar.Next(250);   // entre 6 y 16 segundos hasta el próximo
            }
        }

        // Dibuja la escena en el lienzo pequeño, la amplía al tamaño del control y pinta la marca encima.
        protected override void OnPaint(PaintEventArgs e)
        {
            if (lienzo == null)
            {
                e.Graphics.Clear(Tema.Fondo);
                return;
            }

            DibujarEscena();

            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(lienzo, 0, 0, lienzo.Width * Pixel, lienzo.Height * Pixel);
            g.PixelOffsetMode = PixelOffsetMode.Default;

            DibujarSombrasTarjetas(g);
            if (MostrarMarca)
                DibujarMarca(g);
        }

        // Pinta cielo, estrellas, sol o luna, nubes, montañas y avión en el lienzo de baja resolución.
        void DibujarEscena()
        {
            int w = lienzo.Width, h = lienzo.Height;
            using (Graphics g = Graphics.FromImage(lienzo))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;

                // Cielo por franjas de color (sin degradado suave, como en los juegos retro).
                Color arriba = Tema.EsRadar ? Color.FromArgb(4, 10, 22) : Color.FromArgb(74, 144, 226);
                Color abajo = Tema.EsRadar ? Color.FromArgb(14, 44, 46) : Color.FromArgb(196, 228, 255);
                int franjas = 9;
                for (int i = 0; i < franjas; i++)
                {
                    float t = i / (float)(franjas - 1);
                    using (Brush b = new SolidBrush(Mezclar(arriba, abajo, t)))
                    {
                        int y0 = h * i / franjas;
                        int y1 = h * (i + 1) / franjas;
                        g.FillRectangle(b, 0, y0, w, y1 - y0);
                    }
                }

                if (Tema.EsRadar)
                    DibujarEstrellas(g);
                DibujarAstro(g, w, h);

                // Nubes de las capas lejana y media detrás de las montañas, la cercana delante.
                foreach (Nube n in nubes)
                    if (n.Capa < 2)
                        g.DrawImageUnscaled(n.Imagen, (int)n.X, n.Y);

                g.DrawImageUnscaled(montañas, 0, 0);

                DibujarEstela(g);
                if (avionVisible)
                    g.DrawImageUnscaled(avionVelocidad > 0 ? spriteAvion : spriteAvionIzq, (int)avionX, (int)avionY);

                foreach (Nube n in nubes)
                    if (n.Capa == 2)
                        g.DrawImageUnscaled(n.Imagen, (int)n.X, n.Y);
            }
        }

        // Dibuja las estrellas; algunas parpadean según el número de fotograma.
        void DibujarEstrellas(Graphics g)
        {
            // Solo dos brochas para todas las estrellas (y no una por estrella en cada fotograma).
            using (Brush brillante = new SolidBrush(Color.FromArgb(230, 255, 240)))
            using (Brush tenue = new SolidBrush(Color.FromArgb(90, 140, 120)))
            {
                for (int i = 0; i < estrellas.Count; i++)
                {
                    bool esBrillante = (i + fotograma / 12) % 7 == 0;
                    g.FillRectangle(esBrillante ? brillante : tenue, estrellas[i].X, estrellas[i].Y, 1, 1);
                }
            }
        }

        // Dibuja un sol (de día) o una luna (de noche) pixelados en la esquina superior derecha.
        void DibujarAstro(Graphics g, int w, int h)
        {
            int radio = Math.Max(4, h / 14);
            int cx = w - radio * 4, cy = radio * 3;
            Color color = Tema.EsRadar ? Color.FromArgb(220, 235, 210) : Color.FromArgb(255, 236, 150);
            using (Brush b = new SolidBrush(color))
            using (Brush hueco = new SolidBrush(Mezclar(Tema.EsRadar ? Color.FromArgb(4, 10, 22) : Color.White, color, 0.25f)))
            {
                for (int dy = -radio; dy <= radio; dy++)
                    for (int dx = -radio; dx <= radio; dx++)
                        if (dx * dx + dy * dy <= radio * radio)
                        {
                            // La luna tiene un "mordisco" para que se vea en cuarto creciente.
                            bool mordisco = Tema.EsRadar && (dx + radio / 2) * (dx + radio / 2) + (dy - radio / 3) * (dy - radio / 3) <= radio * radio * 0.55;
                            if (!mordisco)
                                g.FillRectangle(b, cx + dx, cy + dy, 1, 1);
                        }
            }
        }

        // Dibuja la estela del avión: más transparente cuanto más antigua.
        void DibujarEstela(Graphics g)
        {
            int i = 0, total = estela.Count;
            Color baseEstela = Tema.EsRadar ? Color.FromArgb(140, 200, 170) : Color.White;
            // Una sola brocha: en cada punto solo cambia su transparencia.
            using (SolidBrush b = new SolidBrush(baseEstela))
            {
                foreach (PointF p in estela)
                {
                    b.Color = Color.FromArgb(30 + 170 * i / Math.Max(1, total), baseEstela);
                    g.FillRectangle(b, (int)p.X, (int)p.Y, 1, 1);
                    i++;
                }
            }
        }

        // Dibuja una sombra suave detrás de los controles hijos marcados con Tag = "tarjeta"
        // (por ejemplo el panel de inicio de sesión), para que parezcan flotar sobre el cielo.
        void DibujarSombrasTarjetas(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (Control hijo in Controls)
            {
                if (!hijo.Visible || !"tarjeta".Equals(hijo.Tag))
                    continue;
                for (int i = 1; i <= 6; i++)
                {
                    RectangleF r = new RectangleF(hijo.Left - i + 2, hijo.Top - i + 6, hijo.Width + 2 * i - 4, hijo.Height + 2 * i - 4);
                    using (GraphicsPath forma = LogoApp.Redondeado(r, 14 + i))
                    using (Brush sombra = new SolidBrush(Color.FromArgb(14, 0, 0, 0)))
                    {
                        g.FillPath(sombra, forma);
                    }
                }
            }
            g.SmoothingMode = SmoothingMode.Default;
        }

        // Factor de escala según los puntos por pulgada de la pantalla (1 = 100 %, 1.5 = 150 %).
        float Escala()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))   // pantalla completa: no obliga a crear la ventana antes de tiempo
            {
                return g.DpiX / 96f;
            }
        }

        // Altura en píxeles que ocupa la marca (logotipo + lema) desde el borde superior.
        // Sirve para colocar las tarjetas justo debajo sin taparla.
        public int AltoMarca
        {
            get { return MostrarMarca ? (int)(130 * Escala()) : 0; }
        }

        // Dibuja logotipo, nombre y lema centrados en la parte superior, con una franja translúcida detrás.
        void DibujarMarca(Graphics g)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            float f = g.DpiX / 96f;
            float alto = 52 * f;
            float ancho = LogoApp.AnchoMarca(g, alto);
            float x = (Width - ancho) / 2;
            float y = 18 * f;

            float anchoLema = g.MeasureString(LogoApp.Lema, FuenteLema).Width;
            float anchoFranja = Math.Max(ancho, anchoLema) + 52 * f;
            RectangleF franja = new RectangleF((Width - anchoFranja) / 2, y - 10 * f, anchoFranja, alto + 46 * f);
            using (GraphicsPath forma = LogoApp.Redondeado(franja, 16 * f))
            using (Brush fondo = new SolidBrush(Color.FromArgb(Tema.EsRadar ? 170 : 200, Tema.Superficie)))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillPath(fondo, forma);
                g.SmoothingMode = SmoothingMode.Default;
            }

            LogoApp.DibujarMarca(g, x, y, alto);
            using (Brush b = new SolidBrush(Tema.TextoSecundario))
            {
                SizeF tam = g.MeasureString(LogoApp.Lema, FuenteLema);
                g.DrawString(LogoApp.Lema, FuenteLema, b, (Width - tam.Width) / 2, y + alto + 6 * f);
            }
        }

        // ---------- Creación de los "sprites" de pixel art ----------

        // Crea la capa de montañas: dos cordilleras con perfiles generados con senos (la lejana más clara).
        // Parámetros: w, h, tamaño de la escena. Devuelve una imagen transparente salvo las montañas.
        Bitmap CrearMontañas(int w, int h)
        {
            Bitmap capa = new Bitmap(w, h);
            Color lejana = Tema.EsRadar ? Color.FromArgb(16, 38, 40) : Color.FromArgb(150, 190, 225);
            Color cercana = Tema.EsRadar ? Color.FromArgb(9, 24, 22) : Color.FromArgb(110, 160, 205);
            double fase = azar.NextDouble() * 10;
            using (Graphics g = Graphics.FromImage(capa))
            using (Brush bLejana = new SolidBrush(lejana))
            using (Brush bCercana = new SolidBrush(cercana))
            {
                for (int x = 0; x < w; x++)
                {
                    int alturaLejana = (int)(h * 0.22 + Math.Sin(x * 0.035 + fase) * h * 0.06 + Math.Sin(x * 0.11) * h * 0.02);
                    int alturaCercana = (int)(h * 0.12 + Math.Sin(x * 0.05 + fase * 2) * h * 0.04 + Math.Sin(x * 0.17 + 1) * h * 0.015);
                    g.FillRectangle(bLejana, x, h - alturaLejana, 1, alturaLejana);
                    g.FillRectangle(bCercana, x, h - alturaCercana, 1, alturaCercana);
                }
            }
            return capa;
        }

        // Crea una nube pixelada uniendo varias elipses; la parte de abajo lleva un tono más oscuro (sombra).
        // Parámetros: ancho, ancho de la nube en píxeles; capa, 0 lejana .. 2 cercana (las lejanas son más tenues).
        Bitmap CrearNube(int ancho, int capa)
        {
            int alto = Math.Max(5, ancho * 2 / 5);
            Bitmap nube = new Bitmap(ancho, alto);
            Color luz, sombra;
            if (Tema.EsRadar)
            {
                luz = Color.FromArgb(40 + capa * 12, 62 + capa * 12, 70 + capa * 12);
                sombra = Color.FromArgb(26 + capa * 8, 42 + capa * 8, 50 + capa * 8);
            }
            else
            {
                luz = Mezclar(Color.FromArgb(205, 228, 248), Color.White, capa / 2f);
                sombra = Mezclar(Color.FromArgb(175, 205, 235), Color.FromArgb(214, 230, 245), capa / 2f);
            }

            // Bolas que forman la nube: (centro x, centro y, radio) relativos al tamaño.
            int bolas = 3 + azar.Next(3);
            float[] cx = new float[bolas], cy = new float[bolas], r = new float[bolas];
            for (int i = 0; i < bolas; i++)
            {
                cx[i] = ancho * (0.2f + 0.6f * i / Math.Max(1, bolas - 1));
                r[i] = alto * (0.35f + (float)azar.NextDouble() * 0.25f);
                cy[i] = alto - r[i];
            }
            for (int y = 0; y < alto; y++)
                for (int x = 0; x < ancho; x++)
                    for (int i = 0; i < bolas; i++)
                    {
                        float dx = x + 0.5f - cx[i], dy = y + 0.5f - cy[i];
                        if (dx * dx + dy * dy <= r[i] * r[i])
                        {
                            nube.SetPixel(x, y, y >= alto - 2 ? sombra : luz);
                            break;
                        }
                    }
            return nube;
        }

        // Crea el avión pixelado (mirando a la derecha) a partir de un dibujo hecho con caracteres:
        // X = fuselaje, g = parte inferior, w = ventanillas, r = franja de la cola, . = transparente.
        Bitmap CrearAvion()
        {
            string[] dibujo =
            {
                "rr..............",
                "rrr.............",
                "XXXXXXXXXXXXXX..",
                "XwXwXwXwXwXwXXXX",
                "gggggggggggggggg",
                "......gXXg......",
                "........gg......"
            };
            Color fuselaje = Tema.EsRadar ? Color.FromArgb(200, 225, 210) : Color.White;
            Color inferior = Tema.EsRadar ? Color.FromArgb(120, 150, 135) : Color.FromArgb(170, 185, 205);
            Color ventanas = Tema.EsRadar ? Color.FromArgb(255, 220, 120) : Color.FromArgb(60, 110, 180);
            Color cola = Tema.EsRadar ? Color.FromArgb(46, 230, 130) : Color.FromArgb(37, 99, 235);

            Bitmap avion = new Bitmap(dibujo[0].Length, dibujo.Length);
            for (int y = 0; y < dibujo.Length; y++)
                for (int x = 0; x < dibujo[y].Length; x++)
                {
                    char c = dibujo[y][x];
                    if (c == 'X') avion.SetPixel(x, y, fuselaje);
                    else if (c == 'g') avion.SetPixel(x, y, inferior);
                    else if (c == 'w') avion.SetPixel(x, y, ventanas);
                    else if (c == 'r') avion.SetPixel(x, y, cola);
                }
            return avion;
        }

        // Mezcla dos colores: t = 0 devuelve a, t = 1 devuelve b.
        static Color Mezclar(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        // Datos de una nube: su imagen, su capa, su posición y su velocidad.
        class Nube
        {
            public Bitmap Imagen;
            public int Capa;
            public float X;
            public int Y;
            public float Velocidad;
        }
    }
}
