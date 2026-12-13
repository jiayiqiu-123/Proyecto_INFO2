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
        FlightPlan[] vector = new FlightPlan[100];
        int number = 0;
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
            return number;
        }
        public float GetDistanciaSeguridad()
        {
            return distanciaSeguridad;
        }
        public double GetTiempoCiclo()
        {
            return tiempoCiclo;
        }

        // SETTERS
        public void SetTiempoCiclo(double t)
        {
            this.tiempoCiclo = t;
        }
        public void SetDistanciaSeguridad(float d)
        {
            this.distanciaSeguridad = d;
        }
        public int AddFlightPlan(FlightPlan p)
        {
            if (number == 100)
            { return -1; }
            else
            {
                vector[number] = p;
                number++;
                return 0;
            }
        }

        //MÉTODOS

        // Devuelve el vuelo que está en la posición i de la lista (FlightPlan),
        // o null si la posición no es válida (menor que 0 o mayor/igual que el número de vuelos).
        // esto es un getter para devolver un FlightPlan de la lista, que esté en la posición i de vector
        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= number)
            { return null; }
            else
            { return vector[i]; }


        }


        // Avanza un ciclo de simulación: guarda el estado actual (para poder deshacer) y mueve todos los vuelos.
        public void MoverTodosVuelos()
        {
            GuardarEstadoAnterior();
            futuroEstadosVuelo.Clear();
            int i = 0;
            while (i < number)
            {
                vector[i].Mover(tiempoCiclo);
                i++;
            }
        }
        // Comprueba si todos los vuelos han llegado a su destino.
        // Devuelve true si han llegado todos, o false en cuanto encuentra uno que todavía está en vuelo.
        public bool HasAllArrived()
        {
            for (int i = 0; i < number; i++)
            {
                if (!vector[i].HasArrived())
                    return false;
            }
            return true;
        }

        // Predice, a partir de las trayectorias completas, qué vuelos entrarán en conflicto (sus círculos de seguridad se tocarán).
        // Para cada pareja calcula el instante de mínima distancia entre ellos, suponiendo velocidad constante y línea recta.
        // Devuelve una nueva FlightPlanList con los vuelos implicados (sin repetidos), o null si no hay ningún conflicto.
        public FlightPlanList EncontrarConflicto()
        {
            FlightPlanList vuelosEnConflicto = new FlightPlanList();
            vuelosEnConflicto.SetDistanciaSeguridad(distanciaSeguridad);
            vuelosEnConflicto.SetTiempoCiclo(tiempoCiclo);

            // Cada pareja se compara una sola vez (j empieza en i + 1)
            for (int i = 0; i < number; i++)
            {
                for (int j = i + 1; j < number; j++)
                {
                    FlightPlan vuelo1 = vector[i];
                    FlightPlan vuelo2 = vector[j];

                    if (HayConflictoPrevisto(vuelo1, vuelo2))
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
            for (int i = 0; i < number; i++)
            {
                FlightPlan otroVuelo = vector[i];
                if (otroVuelo == vuelo)
                    continue;

                if (vuelo.GetAltitud() != otroVuelo.GetAltitud() && vuelo.Distance(otroVuelo) <= distanciaSeguridad * 2)
                    return true;
            }

            return false;
        }

        // Devuelve true si el vuelo está AHORA dentro de la distancia de seguridad de otro vuelo (a la misma altitud) --> esto para arreglar el problema de los circulos rojos no se mantengan 
        public bool HayConflictoActualMismaAltitud(FlightPlan vuelo)
        {
            for (int i = 0; i < number; i++)
            {
                FlightPlan otroVuelo = vector[i];
                // para ver que no se esté comparando el mismo vuelo consigo mismo
                if (otroVuelo != vuelo)
                { 
                    if (vuelo.GetAltitud() == otroVuelo.GetAltitud())
                    {
                        double distancia = vuelo.Distance(otroVuelo);
                        if (distancia <= distanciaSeguridad * 2)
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

            for (int i = 0; i < number; i++)
            {
                FlightPlan otroVuelo = vector[i];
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
            return distanciaMinima <= distanciaSeguridad * 2;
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
            for (int i = 0; i < number; i++)
            {
                for (int j = i + 1; j < number; j++)
                {
                    FlightPlan vuelo1 = vector[i];
                    FlightPlan vuelo2 = vector[j];
                    double dist = vuelo1.Distance(vuelo2);

                    // Los círculos se tocan si la distancia entre centros es como mucho 2 veces el radio de seguridad
                    if (dist <= distanciaSeguridad * 2)
                        return true;
                }
            }
            return false;
        }
        // Conserva las altitudes actuales cuando es posible; cambia solo las que causan un conflicto.
        public void ResolverConflictos()
        {
            for (int i = 0; i < number; i++)
            {
                FlightPlan vuelo = vector[i];
                bool conflictoMismaAltitud = false;

                // El primer avión del par conserva su altitud; solo se reasignan aviones con un conflicto anterior.
                for (int j = 0; j < i; j++)
                {
                    FlightPlan otroVuelo = vector[j];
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
                    for (int j = 0; j < number; j++)
                    {
                        if (i == j)
                            continue;

                        FlightPlan otroVuelo = vector[j];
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

            bool[] duplicarVelocidad = new bool[number];
            for (int i = 0; i < number; i++)
            {
                for (int j = i + 1; j < number; j++)
                {
                    FlightPlan vuelo1 = vector[i];
                    FlightPlan vuelo2 = vector[j];
                    if (HayConflictoPrevisto(vuelo1, vuelo2) && vuelo1.GetAltitud() == vuelo2.GetAltitud())
                    {
                        duplicarVelocidad[i] = true;
                        duplicarVelocidad[j] = true;
                    }
                }
            }

            for (int i = 0; i < number; i++)
            {
                if (duplicarVelocidad[i])
                {
                    AnadirCambioVelocidad(vector[i], vector[i].GetVelocidad() * 2);
                    vector[i].SetVelocidad(vector[i].GetVelocidad() * 2);
                }
            }
        }


        // FUNCIÓN: guardar la lista de vuelos en la ruta indicada y en un fichero de texto para poder continuar la simulación para más tarde
        // ESTRUCTURA DEL FICHERO:
        //   - DISTANCIA distanciaSeguridad
        //   - CICLO tiempoCiclo
        //   - linea de vuelo: id company posicionX posicionY destinoX destinoY velocidad altitud
        // Se guarda la posición ACTUAL y la altitud actual para continuar la simulación al cargarla.
        public void GuardarEnArchivo(string ruta)
        {
            //abrimos el fichero para escribir en él
            StreamWriter w = new StreamWriter(ruta);
            // InvariantCulture: los decimales se escriben siempre con punto, sin depender de la configuración regional
            // primeras líneas: los parámetros de seguridad, cada uno con su título
            w.WriteLine("DISTANCIA " + distanciaSeguridad.ToString(CultureInfo.InvariantCulture));
            w.WriteLine("CICLO " + tiempoCiclo.ToString(CultureInfo.InvariantCulture));

            for (int i = 0; i < number; i++)
            {
                FlightPlan vuelo = vector[i];
                Position posicionActual = vuelo.GetCurrentPosition();
                Position posicionFinal = vuelo.GetFinalPosition();

                string linea = vuelo.GetId() + " " +
                    vuelo.GetCompany() + " " +
                    posicionActual.GetX().ToString(CultureInfo.InvariantCulture) + " " +
                    posicionActual.GetY().ToString(CultureInfo.InvariantCulture) + " " +
                    posicionFinal.GetX().ToString(CultureInfo.InvariantCulture) + " " +
                    posicionFinal.GetY().ToString(CultureInfo.InvariantCulture) + " " +
                    vuelo.GetVelocidad().ToString(CultureInfo.InvariantCulture) + " " +
                    vuelo.GetAltitud().ToString(CultureInfo.InvariantCulture);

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
        //   - linea de vuelo: id, company, posicionX, posicionY, destinoX, destinoY, velocidad [altitud opcional]
        // Los archivos antiguos sin altitud se cargan con FL320.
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
                    // partimos la línea por los espacios: cada trozo es un dato
                    string[] trozos = linea.Split(' ');

                    if (trozos[0] == "DISTANCIA")
                    {
                        // la línea de distancia tiene que tener 2 datos: DISTANCIA y el número
                        if (trozos.Length != 2)
                        {
                            r.Close();
                            return null;
                        }
                        // línea de la distancia de seguridad (solo en simulaciones guardadas)
                        listaFichero.SetDistanciaSeguridad(Convert.ToSingle(trozos[1], CultureInfo.InvariantCulture));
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
                        listaFichero.SetTiempoCiclo(Convert.ToDouble(trozos[1], CultureInfo.InvariantCulture));
                    }

                    else
                    {
                        // una línea de vuelo tiene 7 datos, u 8 si también trae la altitud
                        if (trozos.Length != 7 && trozos.Length != 8)
                        {
                            r.Close();
                            return null;
                        }

                        // línea de vuelo normal
                        string id = trozos[0];
                        string company = trozos[1];
                        double posicionX = Convert.ToDouble(trozos[2], CultureInfo.InvariantCulture);
                        double posicionY = Convert.ToDouble(trozos[3], CultureInfo.InvariantCulture);
                        double destinoX = Convert.ToDouble(trozos[4], CultureInfo.InvariantCulture);
                        double destinoY = Convert.ToDouble(trozos[5], CultureInfo.InvariantCulture);
                        double velocidad = Convert.ToDouble(trozos[6], CultureInfo.InvariantCulture);

                        // creamos un nuevo FlightPlan con los datos leídos del fichero y lo añadimos a la lista de vuelos
                        FlightPlan vuelo = new FlightPlan(id, company, posicionX, posicionY, destinoX, destinoY, velocidad);
                        // si la línea trae altitud (8º dato), se comprueba que sea un nivel válido:
                        // de 23000 a 39000 pies, de 1000 en 1000 (FL230, FL240... FL390)
                        if (trozos.Length == 8)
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
            while (i < number)
            {
                vector[i].EscribeConsola();
                i++;
            }
        }

        /// Pila que guarda las copias de estados anteriores para poder deshacer pasos
        Stack<FlightPlan[]> historialEstadosVuelo = new Stack<FlightPlan[]>();
        // Indica si hay algún estado anterior al que volver (sirve para activar o desactivar el botón Deshacer).
        
        Stack<FlightPlan[]> futuroEstadosVuelo = new Stack<FlightPlan[]>();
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
        // Crea una copia independiente del array actual de vuelos (vector) y la guarda en la pila antes de que los aviones avancen al siguiente paso.
        public void GuardarEstadoAnterior()
        {
            FlightPlan[] copiaVector = new FlightPlan[100];
            for (int i = 0; i < number; i++)
            {
                copiaVector[i] = vector[i].Clonar();
            }
            historialEstadosVuelo.Push(copiaVector);
        }

        // Retrocede un paso extrayendo de la pila el último array de vuelos guardado y reemplazando el array actual (vector) por esa copia anterior.
        public void DeshacerPaso()
        {
            if (historialEstadosVuelo.Count > 0)
            {
                futuroEstadosVuelo.Push(vector);
                vector = historialEstadosVuelo.Pop();
            }
        }

        // Avanza un paso sin simular: recupera el estado del futuro y guarda el actual en el historial.
        public void RehacerPaso()
        {
            if (futuroEstadosVuelo.Count > 0)
            {
                historialEstadosVuelo.Push(vector);
                vector = futuroEstadosVuelo.Pop();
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
            for (int i = 0; i < number; i++)
            {
                FlightPlan v = vector[i];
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
