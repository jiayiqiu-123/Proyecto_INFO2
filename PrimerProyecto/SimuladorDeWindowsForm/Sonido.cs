using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace SimuladorDeWindowsForm
{
    // Reproduce efectos de sonido (como la alarma de conflicto) con la API MCI de Windows (winmm.dll).
    // Se usa en lugar de MediaPlayer de WPF porque cargar WPF en una aplicación Windows Forms cambia la
    // escala de toda la aplicación (los textos salen más grandes que sus controles y se cortan).
    // A diferencia de SoundPlayer, este sonido puede sonar a la vez que la música de fondo.
    public static class Sonido
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        static extern int mciSendString(string comando, StringBuilder respuesta, int longitud, IntPtr ventana);

        // Reproduce una vez un fichero .wav sin esperar a que termine.
        // Parámetros: fichero, ruta del .wav (relativa a la carpeta del programa o absoluta);
        // alias, nombre interno del sonido (permite volver a reproducirlo o cerrarlo).
        // Devuelve true si el sonido ha empezado a sonar y false si el fichero no existe o no se puede reproducir.
        public static bool Reproducir(string fichero, string alias)
        {
            string ruta = Path.GetFullPath(fichero);
            if (!File.Exists(ruta))
                return false;

            mciSendString("close " + alias, null, 0, IntPtr.Zero);   // por si todavía sonaba la vez anterior
            if (mciSendString("open \"" + ruta + "\" type waveaudio alias " + alias, null, 0, IntPtr.Zero) != 0)
                return false;
            return mciSendString("play " + alias, null, 0, IntPtr.Zero) == 0;
        }

        // Detiene y libera el sonido con ese alias. Parámetro: alias, el mismo que se usó en Reproducir.
        public static void Cerrar(string alias)
        {
            mciSendString("close " + alias, null, 0, IntPtr.Zero);
        }
    }
}
