using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace SimuladorDeWindowsForm
{
    // Dibuja la identidad visual de Skylane: el logotipo, el nombre y el icono de las ventanas.
    // El logotipo representa dos rutas que se cruzan sin tocarse: una de ellas se interrumpe en el cruce,
    // que es justo lo que hace el programa (resolver conflictos entre trayectorias).
    public static class LogoApp
    {
        public const string Nombre = "Skylane";
        public const string Lema = "Deconflicting Tool · Simulación de tráfico aéreo";

        static Icon icono;

        // Dibuja el logotipo dentro de un cuadrado.
        // Parámetros: g, superficie de dibujo; x, y, lado, posición y tamaño del cuadrado en píxeles.
        public static void DibujarLogo(Graphics g, float x, float y, float lado)
        {
            SmoothingMode anterior = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Fondo: cuadrado redondeado con degradado del color de acento.
            Color inicio = Tema.EsRadar ? Color.FromArgb(24, 180, 100) : Color.FromArgb(37, 99, 235);
            Color fin = Tema.EsRadar ? Color.FromArgb(10, 90, 60) : Color.FromArgb(6, 182, 212);
            RectangleF caja = new RectangleF(x, y, lado, lado);
            using (GraphicsPath forma = Redondeado(caja, lado * 0.26f))
            using (LinearGradientBrush degradado = new LinearGradientBrush(caja, inicio, fin, 45f))
            {
                g.FillPath(degradado, forma);
            }

            float m = lado * 0.27f;                 // margen interior
            PointF a1 = new PointF(x + m, y + lado - m);
            PointF a2 = new PointF(x + lado - m, y + m);
            PointF b1 = new PointF(x + m, y + m);
            PointF b2 = new PointF(x + lado - m, y + lado - m);
            PointF centro = new PointF(x + lado / 2, y + lado / 2);

            using (Pen trazo = new Pen(Color.White, lado * 0.085f))
            {
                trazo.StartCap = LineCap.Round;
                trazo.EndCap = LineCap.Round;

                // Ruta A: continua, de abajo-izquierda a arriba-derecha.
                g.DrawLine(trazo, a1, a2);

                // Ruta B: se corta alrededor del cruce (deja un hueco de seguridad).
                float llegada = 0.45f;   // fracción del camino hacia el centro que recorre cada tramo
                g.DrawLine(trazo, b1, Interpolar(b1, centro, llegada));
                g.DrawLine(trazo, Interpolar(b2, centro, llegada), b2);
            }

            // Pequeño avión (triángulo) al final de la ruta A.
            float t = lado * 0.13f;
            PointF[] flecha =
            {
                new PointF(a2.X + t * 0.35f, a2.Y - t * 0.35f),
                new PointF(a2.X - t * 0.75f, a2.Y - t * 0.15f),
                new PointF(a2.X + t * 0.15f, a2.Y + t * 0.75f)
            };
            using (Brush blanco = new SolidBrush(Color.White))
            {
                g.FillPolygon(blanco, flecha);
            }

            g.SmoothingMode = anterior;
        }

        // Dibuja el logotipo seguido del nombre "Skylane" ("Sky" en color de texto y "lane" en color de acento).
        // Parámetros: g, superficie de dibujo; x, y, esquina superior izquierda; alto, altura total en píxeles.
        // Devuelve el ancho total ocupado, útil para centrar el conjunto.
        public static float DibujarMarca(Graphics g, float x, float y, float alto)
        {
            DibujarLogo(g, x, y, alto);
            using (Font fuente = new Font("Segoe UI Semibold", alto * 0.5f, GraphicsUnit.Pixel))
            using (Brush brochaTexto = new SolidBrush(Tema.Texto))
            using (Brush brochaAcento = new SolidBrush(Tema.Acento))
            {
                float xTexto = x + alto * 1.25f;
                SizeF tamSky = g.MeasureString("Sky", fuente, PointF.Empty, StringFormat.GenericTypographic);
                SizeF tamLane = g.MeasureString("lane", fuente, PointF.Empty, StringFormat.GenericTypographic);
                float yTexto = y + (alto - tamSky.Height) / 2;
                g.DrawString("Sky", fuente, brochaTexto, xTexto, yTexto, StringFormat.GenericTypographic);
                g.DrawString("lane", fuente, brochaAcento, xTexto + tamSky.Width, yTexto, StringFormat.GenericTypographic);
                return alto * 1.25f + tamSky.Width + tamLane.Width;
            }
        }

        // Calcula el ancho que ocupará DibujarMarca con la altura dada, sin dibujar nada.
        // Parámetros: g, superficie de dibujo (para medir el texto); alto, altura del conjunto.
        public static float AnchoMarca(Graphics g, float alto)
        {
            using (Font fuente = new Font("Segoe UI Semibold", alto * 0.5f, GraphicsUnit.Pixel))
            {
                SizeF tam = g.MeasureString(Nombre, fuente, PointF.Empty, StringFormat.GenericTypographic);
                return alto * 1.25f + tam.Width;
            }
        }

        // Devuelve el icono de las ventanas, generado a partir del logotipo (se crea una sola vez).
        public static Icon Icono()
        {
            if (icono == null)
            {
                using (Bitmap imagen = new Bitmap(64, 64))
                {
                    using (Graphics g = Graphics.FromImage(imagen))
                    {
                        g.Clear(Color.Transparent);
                        DibujarLogo(g, 0, 0, 64);
                    }
                    icono = Icon.FromHandle(imagen.GetHicon());
                }
            }
            return icono;
        }

        // Crea un rectángulo con las esquinas redondeadas.
        // Parámetros: r, el rectángulo; radio, radio de las esquinas. Devuelve la forma como GraphicsPath.
        public static GraphicsPath Redondeado(RectangleF r, float radio)
        {
            float d = radio * 2;
            GraphicsPath forma = new GraphicsPath();
            forma.AddArc(r.X, r.Y, d, d, 180, 90);
            forma.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            forma.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            forma.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            forma.CloseFigure();
            return forma;
        }

        // Devuelve el punto que está a una fracción t del camino entre p y q (t = 0 da p, t = 1 da q).
        static PointF Interpolar(PointF p, PointF q, float t)
        {
            return new PointF(p.X + (q.X - p.X) * t, p.Y + (q.Y - p.Y) * t);
        }
    }
}
