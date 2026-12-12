using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using FlightLib;

namespace SimuladorDeWindowsForm
{
    // Tipos de línea disponibles para dibujar una trayectoria.
    public enum TipoLinea
    {
        Continua,
        Discontinua,
        Punteada
    }

    // Aspecto con el que se dibuja la trayectoria de un vuelo: color, grosor y tipo de línea.
    // Es solo información visual, por eso vive en el proyecto de la interfaz y no en FlightLib.
    public class EstiloTrayectoria
    {
        public Color Color;
        public float Grosor;
        public TipoLinea Linea;
        public bool UsarColorDelVuelo;   // true: se ignora Color y se usa el color propio de cada vuelo

        // Crea un estilo con los valores indicados.
        // Parámetros: color, grosor (en píxeles), linea (tipo de línea), usarColorDelVuelo (ver arriba).
        public EstiloTrayectoria(Color color, float grosor, TipoLinea linea, bool usarColorDelVuelo)
        {
            Color = color;
            Grosor = grosor;
            Linea = linea;
            UsarColorDelVuelo = usarColorDelVuelo;
        }

        // Devuelve el color con el que se debe dibujar este estilo para un vuelo concreto.
        // Parámetro: vuelo, el vuelo que se va a dibujar (puede ser null en la vista previa).
        public Color ColorPara(FlightPlan vuelo)
        {
            if (UsarColorDelVuelo && vuelo != null)
            {
                vuelo.SetRandomColor();   // solo asigna color si el vuelo aún no tiene uno
                return vuelo.GetColor();
            }
            return Color;
        }

        // Crea el lápiz para dibujar la trayectoria de un vuelo con este estilo.
        // Parámetro: vuelo, el vuelo que se va a dibujar. Devuelve un Pen que hay que liberar (using).
        public Pen CrearLapiz(FlightPlan vuelo)
        {
            Pen lapiz = new Pen(ColorPara(vuelo), Grosor);
            if (Linea == TipoLinea.Discontinua)
                lapiz.DashStyle = DashStyle.Dash;
            else if (Linea == TipoLinea.Punteada)
            {
                lapiz.DashStyle = DashStyle.Dot;
                lapiz.DashCap = DashCap.Round;
            }
            return lapiz;
        }

        // Devuelve una copia independiente de este estilo.
        public EstiloTrayectoria Copiar()
        {
            return new EstiloTrayectoria(Color, Grosor, Linea, UsarColorDelVuelo);
        }
    }

    // Guarda los estilos de trayectoria elegidos por el usuario durante la ejecución:
    // un estilo general para todos los vuelos y, opcionalmente, estilos propios para algunos vuelos.
    public static class EstilosTrayectoria
    {
        // Se lanza cada vez que cambia algún estilo, para que la simulación se repinte al momento.
        public static event EventHandler Cambiado;

        static EstiloTrayectoria general = EstiloPorDefecto();
        static readonly Dictionary<string, EstiloTrayectoria> porVuelo = new Dictionary<string, EstiloTrayectoria>();

        // Estilo inicial: color propio de cada vuelo, 1.5 píxeles y línea continua.
        static EstiloTrayectoria EstiloPorDefecto()
        {
            return new EstiloTrayectoria(Color.SteelBlue, 1.5f, TipoLinea.Continua, true);
        }

        // Estilo que se aplica a los vuelos sin estilo propio.
        public static EstiloTrayectoria General
        {
            get { return general; }
        }

        // Devuelve el estilo con el que hay que dibujar un vuelo (el suyo propio o, si no tiene, el general).
        // Parámetro: vuelo, el vuelo que se va a dibujar.
        public static EstiloTrayectoria Obtener(FlightPlan vuelo)
        {
            EstiloTrayectoria propio;
            if (vuelo != null && porVuelo.TryGetValue(vuelo.GetId(), out propio))
                return propio;
            return general;
        }

        // Indica si un vuelo tiene un estilo propio distinto del general.
        // Parámetro: id, identificador del vuelo.
        public static bool TieneEstiloPropio(string id)
        {
            return porVuelo.ContainsKey(id);
        }

        // Aplica un estilo a todos los vuelos. Se borran los estilos individuales para que todo quede igual.
        // Parámetro: estilo, el nuevo estilo general.
        public static void AplicarATodos(EstiloTrayectoria estilo)
        {
            general = estilo.Copiar();
            porVuelo.Clear();
            AvisarCambio();
        }

        // Aplica un estilo solo a un vuelo concreto.
        // Parámetros: id, identificador del vuelo; estilo, el estilo que se le quiere dar.
        public static void AplicarAVuelo(string id, EstiloTrayectoria estilo)
        {
            porVuelo[id] = estilo.Copiar();
            AvisarCambio();
        }

        // Vuelve al estilo por defecto para todos los vuelos.
        public static void Restablecer()
        {
            general = EstiloPorDefecto();
            porVuelo.Clear();
            AvisarCambio();
        }

        // Lanza el evento Cambiado si alguien lo está escuchando.
        static void AvisarCambio()
        {
            if (Cambiado != null)
                Cambiado(null, EventArgs.Empty);
        }
    }
}
