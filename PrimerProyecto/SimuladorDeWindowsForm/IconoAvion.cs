using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace SimuladorDeWindowsForm
{
    // Dibuja un avión visto desde arriba (silueta con alas y estabilizadores), girado según su rumbo.
    // Se usa para marcar la posición de cada vuelo en el espacio aéreo y en la vista previa de estilos.
    public static class IconoAvion
    {
        // Silueta del avión con el morro hacia la derecha (+X), en un cuadrado de lado 1 centrado en (0, 0).
        // Solo se guarda la mitad superior; la inferior se obtiene por simetría.
        static readonly PointF[] mitad =
        {
            new PointF(0.50f, 0.00f),    // morro
            new PointF(0.44f, -0.05f),
            new PointF(0.12f, -0.06f),   // raíz del ala (borde de ataque)
            new PointF(-0.06f, -0.48f),  // punta del ala
            new PointF(-0.16f, -0.48f),
            new PointF(-0.06f, -0.06f),  // raíz del ala (borde de salida)
            new PointF(-0.32f, -0.05f),
            new PointF(-0.43f, -0.21f),  // punta del estabilizador
            new PointF(-0.50f, -0.21f),
            new PointF(-0.46f, 0.00f)    // cola
        };

        static readonly PointF[] silueta = CrearSilueta();

        // Une la mitad superior con su reflejo para formar la silueta completa.
        static PointF[] CrearSilueta()
        {
            PointF[] puntos = new PointF[mitad.Length * 2 - 2];
            int k = 0;
            for (int i = 0; i < mitad.Length; i++)
                puntos[k++] = mitad[i];
            for (int i = mitad.Length - 2; i >= 1; i--)
                puntos[k++] = new PointF(mitad[i].X, -mitad[i].Y);
            return puntos;
        }

        // Dibuja el avión.
        // Parámetros: g, superficie de dibujo; centro, posición del avión en píxeles; tamaño, envergadura en píxeles;
        // rumbo, ángulo en grados (0 = hacia la derecha, 90 = hacia abajo); relleno y contorno, colores del avión.
        public static void Dibujar(Graphics g, PointF centro, float tamaño, float rumbo, Color relleno, Color contorno)
        {
            GraphicsState estado = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(centro.X, centro.Y);
            g.RotateTransform(rumbo);
            g.ScaleTransform(tamaño, tamaño);

            using (GraphicsPath forma = new GraphicsPath())
            using (Brush brocha = new SolidBrush(relleno))
            using (Pen lapiz = new Pen(contorno, 1.2f / tamaño))   // grosor fijo en píxeles aunque se escale
            {
                forma.AddPolygon(silueta);
                g.FillPath(brocha, forma);
                g.DrawPath(lapiz, forma);
            }
            g.Restore(estado);
        }

        // Calcula el rumbo (en grados) de un vuelo que va del punto origen al punto destino.
        // Si los dos puntos coinciden devuelve 0 (avión mirando a la derecha).
        public static float Rumbo(PointF origen, PointF destino)
        {
            float dx = destino.X - origen.X, dy = destino.Y - origen.Y;
            if (dx == 0 && dy == 0)
                return 0;
            return (float)(Math.Atan2(dy, dx) * 180 / Math.PI);
        }
    }
}
