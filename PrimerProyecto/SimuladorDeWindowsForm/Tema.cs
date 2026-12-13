using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SimuladorDeWindowsForm
{
    // Temas visuales disponibles en la aplicación.
    public enum TipoTema
    {
        Claro,
        Radar
    }

    // Gestiona el tema visual de toda la aplicación: guarda la paleta de colores activa,
    // la aplica a los formularios y recuerda la elección del usuario entre sesiones.
    public static class Tema
    {
        // Se lanza cada vez que cambia el tema, para que los formularios abiertos se repinten.
        public static event EventHandler Cambiado;

        static TipoTema actual = TipoTema.Claro;

        // Fichero donde se recuerda el último tema elegido.
        static readonly string rutaPreferencias = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Skylane", "tema.txt");

        // ---------- Paleta de colores del tema activo ----------
        public static Color Fondo { get; private set; }            // fondo de los formularios
        public static Color Superficie { get; private set; }       // tarjetas, cajas de texto, tablas
        public static Color Texto { get; private set; }            // texto principal
        public static Color TextoSecundario { get; private set; }  // textos de ayuda
        public static Color Acento { get; private set; }           // botón principal y elementos destacados
        public static Color TextoSobreAcento { get; private set; } // texto encima del color de acento
        public static Color Borde { get; private set; }            // bordes de botones y tarjetas
        public static Color BotonHover { get; private set; }       // fondo del botón al pasar el ratón
        public static Color EspacioAereo { get; private set; }     // fondo del panel de simulación
        public static Color Rejilla { get; private set; }          // rejilla / anillos del espacio aéreo
        public static Color CirculoSeguridad { get; private set; } // círculo de distancia de seguridad
        public static Color AvisoVertical { get; private set; }    // nivel de vuelo en conflicto vertical
        public static Color Error { get; private set; }            // mensajes de error

        // Fuentes comunes de la interfaz.
        public static readonly Font FuenteNormal = new Font("Segoe UI", 9.75f);
        public static readonly Font FuenteTitulo = new Font("Segoe UI Semibold", 16f);
        public static readonly Font FuenteEtiquetaVuelo = new Font("Consolas", 8.5f);

        // Constructor estático: carga el último tema guardado (o el claro por defecto).
        static Tema()
        {
            actual = CargarPreferencia();
            DefinirPaleta(actual);
        }

        // Devuelve el tema activo.
        public static TipoTema Actual
        {
            get { return actual; }
        }

        // Indica si el tema activo es el oscuro tipo radar.
        public static bool EsRadar
        {
            get { return actual == TipoTema.Radar; }
        }

        // Cambia el tema activo, lo guarda en disco y avisa a los formularios abiertos.
        // Parámetro: nuevo, el tema que se quiere activar.
        public static void Cambiar(TipoTema nuevo)
        {
            if (nuevo == actual)
                return;
            actual = nuevo;
            DefinirPaleta(nuevo);
            GuardarPreferencia();
            if (Cambiado != null)
                Cambiado(null, EventArgs.Empty);
        }

        // Rellena los colores de la paleta según el tema indicado.
        // Parámetro: tipo, el tema cuya paleta se quiere cargar.
        static void DefinirPaleta(TipoTema tipo)
        {
            if (tipo == TipoTema.Radar)
            {
                Fondo = Color.FromArgb(10, 20, 16);
                Superficie = Color.FromArgb(17, 31, 25);
                Texto = Color.FromArgb(190, 245, 205);
                TextoSecundario = Color.FromArgb(105, 150, 120);
                Acento = Color.FromArgb(46, 230, 130);
                TextoSobreAcento = Color.FromArgb(6, 24, 14);
                Borde = Color.FromArgb(36, 70, 52);
                BotonHover = Color.FromArgb(26, 48, 37);
                EspacioAereo = Color.FromArgb(5, 14, 10);
                Rejilla = Color.FromArgb(22, 62, 40);
                CirculoSeguridad = Color.FromArgb(255, 176, 32);
                AvisoVertical = Color.Yellow;
                Error = Color.FromArgb(255, 110, 100);
            }
            else
            {
                // Tema claro en tonos azul cielo.
                Fondo = Color.FromArgb(226, 239, 252);
                Superficie = Color.FromArgb(246, 251, 255);
                Texto = Color.FromArgb(22, 44, 74);
                TextoSecundario = Color.FromArgb(84, 112, 145);
                Acento = Color.FromArgb(37, 99, 235);
                TextoSobreAcento = Color.White;
                Borde = Color.FromArgb(178, 206, 236);
                BotonHover = Color.FromArgb(212, 231, 251);
                EspacioAereo = Color.FromArgb(246, 251, 255);
                Rejilla = Color.FromArgb(214, 230, 247);
                CirculoSeguridad = Color.OrangeRed;
                AvisoVertical = Color.FromArgb(217, 119, 6);
                Error = Color.FromArgb(220, 38, 38);
            }
        }

        // Aplica los colores del tema a un control y a todos los controles que contiene.
        // Los controles con Tag = "noTema" se dejan como están (por ejemplo, los que se pintan a mano).
        // Parámetro: control, normalmente el formulario completo (this).
        public static void Aplicar(Control control)
        {
            if (control == null || "noTema".Equals(control.Tag))
                return;

            if (control is Form)
            {
                control.BackColor = Fondo;
                control.ForeColor = Texto;

                // Los formularios sin fuente propia usan la fuente por defecto del sistema, que depende del idioma de
                // Windows (en Windows en chino es SimSun/宋体 y el texto se ve torcido). Se fija la fuente con la que
                // se diseñaron (Microsoft Sans Serif 8.25) para que se vean igual en cualquier ordenador.
                if (control.Font.Equals(Control.DefaultFont) && control.Font.Name != "Microsoft Sans Serif")
                    control.Font = new Font("Microsoft Sans Serif", 8.25f);
            }
            else if (control is Button)
            {
                AplicarBoton((Button)control, "principal".Equals(control.Tag));
            }
            else if (control is TextBox || control is NumericUpDown || control is ComboBox || control is ListBox)
            {
                control.BackColor = Superficie;
                control.ForeColor = Texto;
                if (control is TextBox)
                    ((TextBox)control).BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is DataGridView)
            {
                AplicarTabla((DataGridView)control);
            }
            else if (control is MenuStrip)
            {
                AplicarMenu((MenuStrip)control);
            }
            else if (control is TrackBar)
            {
                control.BackColor = Fondo;
            }
            else if (control is Label || control is CheckBox || control is RadioButton || control is GroupBox)
            {
                control.ForeColor = Texto;
                if (control.BackColor != Color.Transparent)
                    control.BackColor = control.Parent != null ? control.Parent.BackColor : Fondo;
            }
            else if (control is Panel || control is UserControl)
            {
                control.BackColor = Fondo;
                control.ForeColor = Texto;
            }

            foreach (Control hijo in control.Controls)
                Aplicar(hijo);
        }

        // Da a un botón el estilo plano del tema.
        // Parámetros: boton, el botón a pintar; principal, true si es el botón de acción principal (color de acento).
        public static void AplicarBoton(Button boton, bool principal)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.UseVisualStyleBackColor = false;
            boton.Cursor = Cursors.Hand;
            if (principal)
            {
                boton.BackColor = Acento;
                boton.ForeColor = TextoSobreAcento;
                boton.FlatAppearance.BorderColor = Acento;
                boton.FlatAppearance.MouseOverBackColor = ControlPaint.Light(Acento, 0.2f);
            }
            else
            {
                boton.BackColor = Superficie;
                boton.ForeColor = Texto;
                boton.FlatAppearance.BorderColor = Borde;
                boton.FlatAppearance.MouseOverBackColor = BotonHover;
            }
            boton.FlatAppearance.BorderSize = 1;
        }

        // Aplica el tema a una tabla (DataGridView): fondo, celdas y cabeceras.
        // Parámetro: tabla, la tabla a pintar.
        static void AplicarTabla(DataGridView tabla)
        {
            tabla.EnableHeadersVisualStyles = false;
            tabla.BackgroundColor = Superficie;
            tabla.GridColor = Borde;
            tabla.BorderStyle = BorderStyle.None;
            tabla.DefaultCellStyle.BackColor = Superficie;
            tabla.DefaultCellStyle.ForeColor = Texto;
            tabla.DefaultCellStyle.SelectionBackColor = Acento;
            tabla.DefaultCellStyle.SelectionForeColor = TextoSobreAcento;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Fondo;
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Texto;
            tabla.RowHeadersDefaultCellStyle.BackColor = Fondo;
            tabla.RowHeadersDefaultCellStyle.ForeColor = Texto;
        }

        // Aplica el tema a una barra de menú y a todos sus submenús.
        // Parámetro: menu, la barra de menú del formulario.
        static void AplicarMenu(MenuStrip menu)
        {
            menu.RenderMode = ToolStripRenderMode.Professional;
            menu.Renderer = new ToolStripProfessionalRenderer(new ColoresMenu());
            menu.BackColor = Superficie;
            menu.ForeColor = Texto;
            foreach (ToolStripItem item in menu.Items)
                AplicarItemMenu(item);
        }

        // Pone el color de texto del tema en una opción de menú y en sus opciones hijas.
        // Parámetro: item, la opción de menú.
        static void AplicarItemMenu(ToolStripItem item)
        {
            item.ForeColor = Texto;
            ToolStripMenuItem conHijos = item as ToolStripMenuItem;
            if (conHijos != null)
            {
                foreach (ToolStripItem hijo in conHijos.DropDownItems)
                    AplicarItemMenu(hijo);
            }
        }

        // Lee del disco el último tema elegido. Devuelve Claro si no hay nada guardado o el fichero no se puede leer.
        static TipoTema CargarPreferencia()
        {
            try
            {
                if (File.Exists(rutaPreferencias) && File.ReadAllText(rutaPreferencias).Trim() == "Radar")
                    return TipoTema.Radar;
            }
            catch (Exception)
            {
                // Si no se puede leer, simplemente se usa el tema por defecto.
            }
            return TipoTema.Claro;
        }

        // Guarda en disco el tema activo. Si falla (por ejemplo, sin permisos) no pasa nada: solo no se recordará.
        static void GuardarPreferencia()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(rutaPreferencias));
                File.WriteAllText(rutaPreferencias, actual.ToString());
            }
            catch (Exception)
            {
            }
        }

        // Colores para los menús desplegables, tomados del tema activo.
        class ColoresMenu : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin { get { return Superficie; } }
            public override Color MenuStripGradientEnd { get { return Superficie; } }
            public override Color ToolStripDropDownBackground { get { return Superficie; } }
            public override Color ImageMarginGradientBegin { get { return Superficie; } }
            public override Color ImageMarginGradientMiddle { get { return Superficie; } }
            public override Color ImageMarginGradientEnd { get { return Superficie; } }
            public override Color MenuBorder { get { return Borde; } }
            public override Color MenuItemBorder { get { return Borde; } }
            public override Color MenuItemSelected { get { return BotonHover; } }
            public override Color MenuItemSelectedGradientBegin { get { return BotonHover; } }
            public override Color MenuItemSelectedGradientEnd { get { return BotonHover; } }
            public override Color MenuItemPressedGradientBegin { get { return BotonHover; } }
            public override Color MenuItemPressedGradientEnd { get { return BotonHover; } }
            public override Color SeparatorDark { get { return Borde; } }
            public override Color SeparatorLight { get { return Superficie; } }
            public override Color CheckBackground { get { return BotonHover; } }
            public override Color CheckSelectedBackground { get { return BotonHover; } }
        }
    }
}
