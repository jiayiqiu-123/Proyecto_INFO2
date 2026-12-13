using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using System.Drawing;

namespace FlightLib
{
    public class FlightPlanList
    {
        // Vuelos de la simulación. Se usa una List (y no un vector de tamaño fijo) porque el número de vuelos
        // cambia: se añaden de uno en uno, se cargan de fichero y se copian en cada paso para la línea de tiempo.
        List<FlightPlan> vuelos = new List<FlightPlan>();
        const int MaxVuelos = 100;   // límite de vuelos que admite la simulación
        float distanciaSeguridad = 0;
        double tiempoCiclo;

        // lista con todos los cambios de velocidad que se han hecho
        List<CambioVelocidad> cambiosVelocidad = new List<CambioVelocidad>();

        // apunta en la lista un cambio de velocidad
        public void AnadirCambioVelocidad(FlightPlan vuelo, double velocidadNueva)
        {
            CambioVelocidad cambio = new CambioVelocidad(vuelo.GetId(), vuelo.GetCompany(), vuelo.GetVelocidad(), velocidadNueva);
            cambiosVelocidad.Add(cambio);
        }

        // return de la lista
        public List<CambioVelocidad> GetCambiosVelocidad()
        {
            return cambiosVelocidad;
        }

        // GETTERS
        public int GetNumber()
        {
            return vuelos.Count;
        }
        // Devuelve la distancia de seguridad general (la de un avión Medium).
        public float GetDistanciaSeguridad()
        {
            return distanciaSeguridad;
        }

        // Radio del círculo de seguridad de un vuelo: la distancia de seguridad general multiplicada por el
        // factor de su categoría (Heavy x1.5, Medium x1, Light x0.75).
        public float GetRadioSeguridad(FlightPlan vuelo)
        {
            return distanciaSeguridad * vuelo.GetFactorSeguridad();
        }

        // Distancia mínima que tiene que haber entre dos vuelos para que sus círculos de seguridad no se toquen:
        // la suma de los dos radios (si los dos son Medium, es 2 veces la distancia de seguridad, como antes).
        public float GetSeparacionMinima(FlightPlan vuelo1, FlightPlan vuelo2)
        {
            return GetRadioSeguridad(vuelo1) + GetRadioSeguridad(vuelo2);
        }
        // Devuelve el tiempo de ciclo: los segundos que avanza la simulación en cada paso.
        public double GetTiempoCiclo()
        {
            return tiempoCiclo;
        }

        // SETTERS
        public void SetTiempoCiclo(double t)
        {
            this.tiempoCiclo = t;
        }
        // Cambia la distancia de seguridad general. Parámetro: d, la nueva distancia.
        public void SetDistanciaSeguridad(float d)
        {
            this.distanciaSeguridad = d;
        }
        // Añade un vuelo al final de la lista.
        // Parámetro: p, el vuelo que se añade. Devuelve 0 si se ha añadido o -1 si la lista ya está llena.
        public int AddFlightPlan(FlightPlan p)
        {
            if (vuelos.Count >= MaxVuelos)
                return -1;
            vuelos.Add(p);
            return 0;
        }

        //MÉTODOS

        // Devuelve el vuelo que está en la posición i de la lista (FlightPlan),
        // o null si la posición no es válida (menor que 0 o mayor/igual que el número de vuelos).
        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= vuelos.Count)
            { return null; }
            else
            { return vuelos[i]; }
        }

        // Avanza un ciclo de simulación: guarda el estado actual (para poder deshacer) y mueve todos los vuelos.
        public void MoverTodosVuelos()
        {
            GuardarEstadoAnterior();
            futuroEstadosVuelo.Clear();
            int i = 0;
            while (i < vuelos.Count)
            {
                vuelos[i].Mover(tiempoCiclo);
                i++;
            }
        }
        // Comprueba si todos los vuelos han llegado a su destino.
        // Devuelve true si han llegado todos, o false en cuanto encuentra uno que todavía está en vuelo.
        public bool HasAllArrived()
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                if (!vuelos[i].HasArrived())
                    return false;
            }
            return true;
        }

        // Predice, a partir de las trayectorias completas, qué vuelos entrarán en conflicto (sus círculos de seguridad se tocarán).
        // Para cada pareja calcula el instante de mínima distancia entre ellos, suponiendo velocidad constante y línea recta.
        // Solo cuenta como conflicto si los dos vuelos están al mismo nivel de vuelo: si se ha separado su altitud,
        // los círculos pueden cruzarse en el plano pero los aviones ya no corren peligro.
        // Devuelve una nueva FlightPlanList con los vuelos implicados (sin repetidos), o null si no hay ningún conflicto.
        public FlightPlanList EncontrarConflicto()
        {
            FlightPlanList vuelosEnConflicto = new FlightPlanList();
            vuelosEnConflicto.SetDistanciaSeguridad(distanciaSeguridad);
            vuelosEnConflicto.SetTiempoCiclo(tiempoCiclo);

            // Cada pareja se compara una sola vez (j empieza en i + 1)
            for (int i = 0; i < vuelos.Count; i++)
            {
                for (int j = i + 1; j < vuelos.Count; j++)
                {
                    FlightPlan vuelo1 = vuelos[i];
                    FlightPlan vuelo2 = vuelos[j];

                    if (vuelo1.GetAltitud() == vuelo2.GetAltitud() && HayConflictoPrevisto(vuelo1, vuelo2))
                    {
                        if (!EstaEnLista(vuelosEnConflicto, vuelo1))
                            vuelosEnConflicto.AddFlightPlan(vuelo1);
                        if (!EstaEnLista(vuelosEnConflicto, vuelo2))
                            vuelosEnConflicto.AddFlightPlan(vuelo2);
                    }
                }
            }

            if (vuelosEnConflicto.GetNumber() == 0)
                return null;
            else
                return vuelosEnConflicto;
        }

        // Recibe un avión y devuelve true si ya está dentro de la distancia de seguridad de otro a distinta altitud.
        public bool HayConflictoVerticalActual(FlightPlan vuelo)
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                FlightPlan otroVuelo = vuelos[i];
                if (otroVuelo == vuelo)
                    continue;

                if (vuelo.GetAltitud() != otroVuelo.GetAltitud() && vuelo.Distance(otroVuelo) <= GetSeparacionMinima(vuelo, otroVuelo))
                    return true;
            }

            return false;
        }

        // Devuelve true si el vuelo está AHORA dentro de la distancia de seguridad de otro vuelo (a la misma altitud) --> esto para arreglar el problema de los circulos rojos no se mantengan 
        public bool HayConflictoActualMismaAltitud(FlightPlan vuelo)
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                FlightPlan otroVuelo = vuelos[i];
                // para ver que no se esté comparando el mismo vuelo consigo mismo
                if (otroVuelo != vuelo)
                { 
                    if (vuelo.GetAltitud() == otroVuelo.GetAltitud())
                    {
                        double distancia = vuelo.Distance(otroVuelo);
                        if (distancia <= GetSeparacionMinima(vuelo, otroVuelo))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Recibe un vuelo y devuelve rojo si comparte altitud, amarillo si el conflicto es a otra altitud o vacío si no hay conflicto.
        public Color GetColorAvisoConflicto(FlightPlan vuelo)
        {
            bool conflictoOtraAltitud = false;

            for (int i = 0; i < vuelos.Count; i++)
            {
                FlightPlan otroVuelo = vuelos[i];
                if (otroVuelo == vuelo)
                    continue;

                if (HayConflictoPrevisto(vuelo, otroVuelo))
                {
                    if (vuelo.GetAltitud() == otroVuelo.GetAltitud())
                        return Color.Red;
                    conflictoOtraAltitud = true;
                }
            }

            if (conflictoOtraAltitud)
                return Color.Yellow;
            return Color.Empty;
        }

        // Calcula si dos vuelos llegarán a estar a menos de su separación mínima (suma de sus radios de seguridad),
        // suponiendo línea recta y velocidad constante. Parámetros: los dos vuelos. Devuelve true si se prevé conflicto.
        private bool HayConflictoPrevisto(FlightPlan vuelo1, FlightPlan vuelo2)
        {
            // Posiciones iniciales y finales
            double xI1 = vuelo1.GetInitialPosition().GetX();
            double yI1 = vuelo1.GetInitialPosition().GetY();
            double deltaX1 = vuelo1.GetFinalPosition().GetX() - xI1;
            double deltaY1 = vuelo1.GetFinalPosition().GetY() - yI1;
            double longitud1 = Math.Sqrt(deltaX1 * deltaX1 + deltaY1 * deltaY1);

            double xI2 = vuelo2.GetInitialPosition().GetX();
            double yI2 = vuelo2.GetInitialPosition().GetY();
            double deltaX2 = vuelo2.GetFinalPosition().GetX() - xI2;
            double deltaY2 = vuelo2.GetFinalPosition().GetY() - yI2;
            double longitud2 = Math.Sqrt(deltaX2 * deltaX2 + deltaY2 * deltaY2);
            double velocidad1 = vuelo1.GetVelocidad();
            double velocidad2 = vuelo2.GetVelocidad();

            if (longitud1 == 0 || longitud2 == 0 || velocidad1 <= 0 || velocidad2 <= 0)
                return false;

            // Componentes de la velocidad
            double velocidadX1 = deltaX1 / longitud1 * velocidad1;
            double velocidadY1 = deltaY1 / longitud1 * velocidad1;
            double velocidadX2 = deltaX2 / longitud2 * velocidad2;
            double velocidadY2 = deltaY2 / longitud2 * velocidad2;
            // Diferencia inicial de posiciones y de velocidades
            double deltaXi = xI1 - xI2;
            double deltaYi = yI1 - yI2;
            double deltaVx = velocidadX1 - velocidadX2;
            double deltaVy = velocidadY1 - velocidadY2;
            // Instante de distancia mínima: t = -(deltaXi*deltaVx + deltaYi*deltaVy) / (deltaVx² + deltaVy²)
            double arriba = deltaXi * deltaVx + deltaYi * deltaVy;
            double abajo = deltaVx * deltaVx + deltaVy * deltaVy;
            double tDistMin;
            if (abajo == 0)
                tDistMin = 0;
            else
                tDistMin = -arriba / abajo;
            double tMax = Math.Min(longitud1 / velocidad1, longitud2 / velocidad2);

            if (tDistMin < 0)
                tDistMin = 0;
            if (tDistMin > tMax)
                tDistMin = tMax;

            // Posiciones en ese instante
            double distX = (xI1 + velocidadX1 * tDistMin) - (xI2 + velocidadX2 * tDistMin);
            double distY = (yI1 + velocidadY1 * tDistMin) - (yI2 + velocidadY2 * tDistMin);
            double distanciaMinima = Math.Sqrt(distX * distX + distY * distY);
            return distanciaMinima <= GetSeparacionMinima(vuelo1, vuelo2);
        }

        // Método auxiliar: comprueba si un vuelo(parametro2) ya está en la lista(parametro1)
        // Devuelve true si el vuelo (el mismo objeto) ya está en la lista, o false si no está.
        private bool EstaEnLista(FlightPlanList lista, FlightPlan vuelo)
        {
            for (int k = 0; k < lista.GetNumber(); k++)
            {
                if (lista.GetFlightPlan(k) == vuelo)
                    return true;
            }
            return false;
        }

        // Comprueba si, en este momento, hay dos vuelos cuyos círculos de seguridad se tocan (con las posiciones actuales).
        // A diferencia de EncontrarConflicto, no predice el futuro.
        // Devuelve true si hay al menos una pareja en conflicto, o false si no hay ninguna.
        public bool HayConflictoTiempoReal()
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                for (int j = i + 1; j < vuelos.Count; j++)
                {
                    FlightPlan vuelo1 = vuelos[i];
                    FlightPlan vuelo2 = vuelos[j];
                    double dist = vuelo1.Distance(vuelo2);

                    // Los círculos se tocan si la distancia entre centros es como mucho la suma de los dos radios
                    if (dist <= GetSeparacionMinima(vuelo1, vuelo2))
                        return true;
                }
            }
            return false;
        }
        // Indica si un vuelo tiene algún conflicto previsto con otro vuelo que esté a su mismo nivel.
        // Parámetro: vuelo, el vuelo que se comprueba. Devuelve true si hay al menos un conflicto.
        private bool TieneConflictoMismoNivel(FlightPlan vuelo)
        {
            foreach (FlightPlan otro in vuelos)
            {
                if (otro != vuelo && otro.GetAltitud() == vuelo.GetAltitud() && HayConflictoPrevisto(vuelo, otro))
                    return true;
            }
            return false;
        }

        // Recomienda cambios de velocidad para evitar los conflictos previstos, sin cambiar nada todavía.
        // Para cada vuelo en conflicto prueba primero a acelerarlo (x1.1 ... x3) y después a frenarlo (x0.9 ... x0.3),
        // y se queda con la primera velocidad con la que deja de tener conflictos (teniendo en cuenta los cambios ya
        // recomendados a los vuelos anteriores). Al terminar, todas las velocidades vuelven a su valor actual.
        // Devuelve la lista de cambios recomendados (vacía si no hay conflictos o no se encuentra solución por velocidad).
        public List<CambioVelocidad> RecomendarCambiosVelocidad()
        {
            List<CambioVelocidad> recomendaciones = new List<CambioVelocidad>();
            double[] factores = { 1.1, 1.2, 1.3, 1.4, 1.5, 1.75, 2.0, 2.5, 3.0, 0.9, 0.8, 0.7, 0.6, 0.5, 0.4, 0.3 };
            double[] velocidadesActuales = new double[vuelos.Count];
            for (int i = 0; i < vuelos.Count; i++)
                velocidadesActuales[i] = vuelos[i].GetVelocidad();

            for (int i = 0; i < vuelos.Count; i++)
            {
                FlightPlan vuelo = vuelos[i];
                if (!TieneConflictoMismoNivel(vuelo))
                    continue;

                bool encontrado = false;
                foreach (double factor in factores)
                {
                    vuelo.SetVelocidad(velocidadesActuales[i] * factor);   // prueba (temporal)
                    if (!TieneConflictoMismoNivel(vuelo))
                    {
                        recomendaciones.Add(new CambioVelocidad(vuelo.GetId(), vuelo.GetCompany(), velocidadesActuales[i], vuelo.GetVelocidad()));
                        encontrado = true;
                        break;
                    }
                }
                if (!encontrado)
                    vuelo.SetVelocidad(velocidadesActuales[i]);
            }

            // se deja todo como estaba: esto solo es una recomendación
            for (int i = 0; i < vuelos.Count; i++)
                vuelos[i].SetVelocidad(velocidadesActuales[i]);
            return recomendaciones;
        }

        // Aplica una lista de cambios de velocidad (normalmente los recomendados) y los apunta en el registro de cambios.
        // Parámetro: cambios, la lista de cambios a aplicar. No devuelve nada.
        public void AplicarCambiosVelocidad(List<CambioVelocidad> cambios)
        {
            foreach (CambioVelocidad cambio in cambios)
            {
                foreach (FlightPlan vuelo in vuelos)
                {
                    if (vuelo.GetId() == cambio.GetId())
                    {
                        AnadirCambioVelocidad(vuelo, cambio.GetVelocidadNueva());
                        vuelo.SetVelocidad(cambio.GetVelocidadNueva());
                        break;
                    }
                }
            }
        }

        // Conserva las altitudes actuales cuando es posible; cambia solo las que causan un conflicto.
        public void ResolverConflictos()
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                FlightPlan vuelo = vuelos[i];
                bool conflictoMismaAltitud = false;

                // El primer avión del par conserva su altitud; solo se reasignan aviones con un conflicto anterior.
                for (int j = 0; j < i; j++)
                {
                    FlightPlan otroVuelo = vuelos[j];
                    if (HayConflictoPrevisto(vuelo, otroVuelo) && vuelo.GetAltitud() == otroVuelo.GetAltitud())
                    {
                        conflictoMismaAltitud = true;
                        break;
                    }
                }

                if (!conflictoMismaAltitud)
                    continue;

                for (int altitud = 23000; altitud <= 39000; altitud += 1000)
                {
                    bool nivelOcupado = false;
                    for (int j = 0; j < vuelos.Count; j++)
                    {
                        if (i == j)
                            continue;

                        FlightPlan otroVuelo = vuelos[j];
                        if (HayConflictoPrevisto(vuelo, otroVuelo) && otroVuelo.GetAltitud() == altitud)
                        {
                            nivelOcupado = true;
                            break;
                        }
                    }

                    if (!nivelOcupado)
                    {
                        vuelo.SetAltitud(altitud);
                        break;
                    }
                }
            }

            bool[] duplicarVelocidad = new bool[vuelos.Count];
            for (int i = 0; i < vuelos.Count; i++)
            {
                for (int j = i + 1; j < vuelos.Count; j++)
                {
                    FlightPlan vuelo1 = vuelos[i];
                    FlightPlan vuelo2 = vuelos[j];
                    if (HayConflictoPrevisto(vuelo1, vuelo2) && vuelo1.GetAltitud() == vuelo2.GetAltitud())
                    {
                        duplicarVelocidad[i] = true;
                        duplicarVelocidad[j] = true;
                    }
                }
            }

            for (int i = 0; i < vuelos.Count; i++)
            {
                if (duplicarVelocidad[i])
                {
                    AnadirCambioVelocidad(vuelos[i], vuelos[i].GetVelocidad() * 2);
                    vuelos[i].SetVelocidad(vuelos[i].GetVelocidad() * 2);
                }
            }
        }

        // FUNCIÓN: guardar la lista de vuelos en la ruta indicada y en un fichero de texto para poder continuar la simulación para más tarde
        // ESTRUCTURA DEL FICHERO:
        //   - DISTANCIA distanciaSeguridad
        //   - CICLO tiempoCiclo
        //   - linea de vuelo: id company posicionX posicionY destinoX destinoY velocidad altitud categoria(H/M/L)
        // Se guarda la posición ACTUAL y la altitud actual para continuar la simulación al cargarla.
        public void GuardarEnArchivo(string ruta)
        {
            //abrimos el fichero para escribir en él
            StreamWriter w = new StreamWriter(ruta);
            // InvariantCulture: los decimales se escriben siempre con punto, sin depender de la configuración regional
            // primeras líneas: los parámetros de seguridad, cada uno con su título
            w.WriteLine("DISTANCIA " + distanciaSeguridad.ToString(CultureInfo.InvariantCulture));
            w.WriteLine("CICLO " + tiempoCiclo.ToString(CultureInfo.InvariantCulture));

            for (int i = 0; i < vuelos.Count; i++)
            {
                FlightPlan vuelo = vuelos[i];
                Position posicionActual = vuelo.GetCurrentPosition();
                Position posicionFinal = vuelo.GetFinalPosition();

                // Los datos se separan con espacios, así que los espacios dentro del identificador o de la compañía
                // (por ejemplo "Air Europa") se guardan como "_" y al cargar se vuelven a convertir en espacios.
                string linea = vuelo.GetId().Replace(' ', '_') + " " +
                    vuelo.GetCompany().Replace(' ', '_') + " " +
                    posicionActual.GetX().ToString(CultureInfo.InvariantCulture) + " " +
                    posicionActual.GetY().ToString(CultureInfo.InvariantCulture) + " " +
                    posicionFinal.GetX().ToString(CultureInfo.InvariantCulture) + " " +
                    posicionFinal.GetY().ToString(CultureInfo.InvariantCulture) + " " +
                    vuelo.GetVelocidad().ToString(CultureInfo.InvariantCulture) + " " +
                    vuelo.GetAltitud().ToString(CultureInfo.InvariantCulture) + " " +
                    vuelo.GetLetraCategoria();

                w.WriteLine(linea);
            }
            // siempre cerrar el fichero, si no lo escrito no puede guardarse correctamente
            w.Close();
        }

        // FUNCIÓN: leer un fichero de planes de vuelo con la ruta indicada y devolver un objeto FlightPlanList con todos los vuelos cargados
        // Sirve para los 2 tipos de ficheros:
        //   - un fichero de planes de vuelo normal (entrada desde windows)
        //   - una simulación guardada (con DISTANCIA y CICLO al principio)
        // ESTRUCTURA DEL FICHERO:
        //   - DISTANCIA distanciaSeguridad (opcional, solo en simulaciones guardadas)
        //   - CICLO tiempoCiclo (opcional, solo en simulaciones guardadas)
        //   - linea de vuelo: id, company, posicionX, posicionY, destinoX, destinoY, velocidad [altitud] [categoria H/M/L]
        // Los archivos antiguos sin altitud se cargan con FL320, y los que no tienen categoría como Medium.
        public FlightPlanList CargaDeFichero(string ruta)
        {
            // lista donde se guardarán los vuelos leídos del fichero
            FlightPlanList listaFichero = new FlightPlanList();
            // el StreamReader se declara fuera del try (vacío) para poder cerrarlo en los catch
            StreamReader r = null;

            try
            {
                // abrimos el fichero para lectura, si no existe o hay algún error se lanza una excepción y se va al catch
                r = new StreamReader(ruta);
                // lee primera línea
                string linea = r.ReadLine();

                // mientras queden líneas
                while (linea != null)
                {
                    // partimos la línea por espacios o tabuladores (varios seguidos cuentan como uno): cada trozo es un dato
                    string[] trozos = linea.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    if (trozos.Length == 0)
                    {
                        // línea vacía (por ejemplo, al final del fichero): se ignora
                    }
                    else if (trozos[0] == "DISTANCIA")
                    {
                        // la línea de distancia tiene que tener 2 datos: DISTANCIA y el número
                        if (trozos.Length != 2)
                        {
                            r.Close();
                            return null;
                        }
                        // línea de la distancia de seguridad (solo en simulaciones guardadas)
                        float distancia = Convert.ToSingle(trozos[1], CultureInfo.InvariantCulture);
                        if (distancia <= 0)
                        {
                            r.Close();
                            return null;
                        }
                        listaFichero.SetDistanciaSeguridad(distancia);
                    }

                    else if (trozos[0] == "CICLO")
                    {
                        // la línea de ciclo tiene que tener 2 datos: CICLO y el número
                        if (trozos.Length != 2)
                        {
                            r.Close();
                            return null;
                        }
                        // línea del tiempo de ciclo (solo en simulaciones guardadas)
                        double ciclo = Convert.ToDouble(trozos[1], CultureInfo.InvariantCulture);
                        if (ciclo <= 0)
                        {
                            r.Close();
                            return null;
                        }
                        listaFichero.SetTiempoCiclo(ciclo);
                    }

                    else
                    {
                        // una línea de vuelo tiene 7 datos, 8 si también trae la altitud y 9 si además trae la categoría
                        if (trozos.Length < 7 || trozos.Length > 9)
                        {
                            r.Close();
                            return null;
                        }

                        // línea de vuelo normal
                        // los "_" se vuelven a convertir en espacios (ver GuardarEnArchivo)
                        string id = trozos[0].Replace('_', ' ');
                        string company = trozos[1].Replace('_', ' ');
                        double posicionX = Convert.ToDouble(trozos[2], CultureInfo.InvariantCulture);
                        double posicionY = Convert.ToDouble(trozos[3], CultureInfo.InvariantCulture);
                        double destinoX = Convert.ToDouble(trozos[4], CultureInfo.InvariantCulture);
                        double destinoY = Convert.ToDouble(trozos[5], CultureInfo.InvariantCulture);
                        double velocidad = Convert.ToDouble(trozos[6], CultureInfo.InvariantCulture);

                        // los datos tienen que tener sentido: coordenadas dentro del espacio aéreo (800 x 550) y velocidad positiva
                        if (posicionX < 0 || posicionX > 800 || posicionY < 0 || posicionY > 550 ||
                            destinoX < 0 || destinoX > 800 || destinoY < 0 || destinoY > 550 || velocidad <= 0)
                        {
                            r.Close();
                            return null;
                        }

                        // creamos un nuevo FlightPlan con los datos leídos del fichero y lo añadimos a la lista de vuelos
                        FlightPlan vuelo = new FlightPlan(id, company, posicionX, posicionY, destinoX, destinoY, velocidad);
                        // si la línea trae altitud (8º dato), se comprueba que sea un nivel válido:
                        // de 23000 a 39000 pies, de 1000 en 1000 (FL230, FL240... FL390)
                        if (trozos.Length >= 8)
                        {
                            int altitud = Convert.ToInt32(trozos[7], CultureInfo.InvariantCulture);
                            if (altitud < 23000 || altitud > 39000 || (altitud - 23000) % 1000 != 0)
                            {
                                r.Close();
                                return null;
                            }
                            vuelo.SetAltitud(altitud);
                            vuelo.SetAltitudOriginal(altitud);
                        }
                        // si trae categoría (9º dato) tiene que ser H, M o L
                        if (trozos.Length == 9 && !vuelo.SetCategoriaDesdeLetra(trozos[8]))
                        {
                            r.Close();
                            return null;
                        }

                        int resultado = listaFichero.AddFlightPlan(vuelo);

                        // si el resultado es -1, significa que la lista está llena y no se pueden añadir más vuelos
                        if (resultado == -1)
                        {
                            r.Close();
                            return null;
                        }
                    }

                    // leemos la siguiente línea
                    linea = r.ReadLine();
                }

                // cerramos el fichero y devolvemos la lista llena
                r.Close();
                return listaFichero;
            }
            catch (FormatException)
            {
                // algún número del fichero tiene letras en vez de números
                r.Close();
                return null;
            }
            catch (OverflowException)
            {
                // algún número es demasiado grande (por ejemplo una altitud de 99999999999)
                r.Close();
                return null;
            }
            catch (IndexOutOfRangeException)
            {
                // a alguna línea le faltan datos (o hay una línea vacía)
                r.Close();
                return null;
            }
            catch (IOException)
            {
                // el fichero no existe o no se puede leer (por ejemplo, está abierto por otro programa)
                if (r != null)
                {
                    r.Close();
                }
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                // no hay permiso para abrir el fichero
                if (r != null)
                {
                    r.Close();
                }
                return null;
            }
            catch (ArgumentException)
            {
                // la ruta del fichero está vacía o no es válida
                if (r != null)
                {
                    r.Close();
                }
                return null;
            }
        }
        // Escribe en la consola los datos de todos los vuelos de la lista (se usa para pruebas).
        public void EscribeConsola()
        {
            int i = 0;
            while (i < vuelos.Count)
            {
                vuelos[i].EscribeConsola();
                i++;
            }
        }

        /// Pila que guarda las copias de estados anteriores para poder deshacer pasos
        Stack<List<FlightPlan>> historialEstadosVuelo = new Stack<List<FlightPlan>>();
        // Indica si hay algún estado anterior al que volver (sirve para activar o desactivar el botón Deshacer).
        
        Stack<List<FlightPlan>> futuroEstadosVuelo = new Stack<List<FlightPlan>>();
        /// Pila que guarda los estados "futuros" a los que se puede volver a avanzar tras retroceder
        
        // Devuelve el paso actual de la simulación (número de ciclos avanzados).
        public int GetPasoActual()
        {
            return historialEstadosVuelo.Count;
        }

        // Devuelve el último paso al que se puede llegar en la línea de tiempo.
        public int GetPasoMaximo()
        {
            return historialEstadosVuelo.Count + futuroEstadosVuelo.Count;
        }

        // Devuelve true si hay al menos un estado guardado en la pila, o false si está vacía.
        public bool PuedeDeshacer()
        {
            return historialEstadosVuelo.Count > 0;
        }

        // Indica si hay estados futuros guardados a los que se puede volver a avanzar.
        public bool PuedeRehacer()
        {
            return futuroEstadosVuelo.Count > 0;
        }

        // Avanza un paso: si hay futuro guardado lo recupera; si no, simula un ciclo nuevo.
        public void AvanzarPaso()
        {
            if (futuroEstadosVuelo.Count > 0)
                RehacerPaso();
            else
                MoverTodosVuelos();
        }
        // Crea una copia independiente de la lista actual de vuelos y la guarda en la pila antes de que los aviones avancen al siguiente paso.
        // La lista de la copia se crea ya con el tamaño justo, para no reservar más memoria de la necesaria.
        public void GuardarEstadoAnterior()
        {
            List<FlightPlan> copia = new List<FlightPlan>(vuelos.Count);
            foreach (FlightPlan vuelo in vuelos)
                copia.Add(vuelo.Clonar());
            historialEstadosVuelo.Push(copia);
        }

        // Retrocede un paso extrayendo de la pila la última lista de vuelos guardada y reemplazando la lista actual por esa copia anterior.
        public void DeshacerPaso()
        {
            if (historialEstadosVuelo.Count > 0)
            {
                futuroEstadosVuelo.Push(vuelos);
                vuelos = historialEstadosVuelo.Pop();
            }
        }

        // Avanza un paso sin simular: recupera el estado del futuro y guarda el actual en el historial.
        public void RehacerPaso()
        {
            if (futuroEstadosVuelo.Count > 0)
            {
                historialEstadosVuelo.Push(vuelos);
                vuelos = futuroEstadosVuelo.Pop();
            }
        }

        // Salta al paso indicado (para la barra de tiempo) deshaciendo o rehaciendo los pasos necesarios.
        public void IrAPaso(int paso)
        {
            if (paso < 0)
                return;

            while (GetPasoActual() > paso)
                DeshacerPaso();

            while (GetPasoActual() < paso && !HasAllArrived())
                AvanzarPaso();
        }

        // Vaciar las pilas de estados. Después ya no se puede deshacer ni rehacer ningún paso
        public void LimpiarHistorial()
        {
            historialEstadosVuelo.Clear();
            futuroEstadosVuelo.Clear();
        }

        // Calcula cuántos ciclos hacen falta para que lleguen todos los vuelos (duración total de la simulación).
        public int GetPasosTotales()
        {
            int maximo = 0;
            for (int i = 0; i < vuelos.Count; i++)
            {
                FlightPlan v = vuelos[i];
                if (v.GetVelocidad() <= 0 || tiempoCiclo <= 0)
                    continue;
                double distancia = v.GetInitialPosition().Distancia(v.GetFinalPosition());
                int pasos = (int)Math.Ceiling(distancia / (v.GetVelocidad() * tiempoCiclo));
                if (pasos > maximo)
                    maximo = pasos;
            }
            return maximo;
        }
    }
}
