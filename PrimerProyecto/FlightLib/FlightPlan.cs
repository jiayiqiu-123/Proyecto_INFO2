using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace FlightLib
{
    // Categoría del avión según su tamaño (estela turbulenta). Cuanto más grande es el avión,
    // más peligrosa es su estela y mayor tiene que ser su distancia de seguridad.
    public enum CategoriaAvion
    {
        Light,
        Medium,
        Heavy
    }

    public class FlightPlan

    {
        string id;
        string company;
        Position initialPosition;
        Position currentPosition;
        Position finalPosition;
        double velocidad;
        double velocidadoriginal;
        int altitud = 32000;
        int altitudOriginal = 32000;
        CategoriaAvion categoria = CategoriaAvion.Medium;   // por defecto, avión mediano (factor 1)
        Color color;
        static readonly Random generadorAleatorio = new Random();

        // CONSTRUCTORES 
        public FlightPlan(string id, string company, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.company = company;
            this.initialPosition = new Position(cpx, cpy);
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidadoriginal = velocidad;
            this.velocidad = velocidad;
            this.color = Color.Empty;
        }

        // GETTERS 
        public string GetId()
        { return id; }

        // Devuelve el nombre de la compañía del vuelo.
        public string GetCompany()
        { return company; }

        // Devuelve la posición de origen del vuelo.
        public Position GetInitialPosition()
        { return initialPosition; }

        // Devuelve la posición actual del vuelo.
        public Position GetCurrentPosition()
        { return currentPosition; }

        // Devuelve la posición de destino del vuelo.
        public Position GetFinalPosition()
        { return finalPosition; }

        // Devuelve la velocidad con la que se creó el vuelo (la que recupera "Reiniciar").
        public double GetVelocidadOriginal()
        { return velocidadoriginal; }

        // Devuelve la velocidad actual del vuelo.
        public double GetVelocidad()
        { return velocidad; }

        // Devuelve la altitud actual del vuelo, en pies.
        public int GetAltitud()
        { return altitud; }

        // Devuelve el color asignado al vuelo (Color.Empty si todavía no tiene).
        public Color GetColor()
        { return color; }

        // Devuelve la categoría del avión (Heavy, Medium o Light).
        public CategoriaAvion GetCategoria()
        { return categoria; }

        // Devuelve por cuánto se multiplica la distancia de seguridad general para este avión:
        // Heavy 1.5 (más grande y peligroso), Medium 1 (igual que la general) y Light 0.75 (más pequeño).
        public float GetFactorSeguridad()
        {
            if (categoria == CategoriaAvion.Heavy)
                return 1.5f;
            if (categoria == CategoriaAvion.Light)
                return 0.75f;
            return 1f;
        }

        // Letra con la que se guarda la categoría en los ficheros: H, M o L.
        public string GetLetraCategoria()
        {
            if (categoria == CategoriaAvion.Heavy)
                return "H";
            if (categoria == CategoriaAvion.Light)
                return "L";
            return "M";
        }

        // SETTERS

        // Cambia el identificador del vuelo. Parámetro: id, el nuevo identificador.
        public void SetId(string id)
        { this.id = id; }

        // Cambia la compañía del vuelo. Parámetro: company, el nombre de la compañía.
        public void SetCompany(string company)
        { this.company = company; }

        // Cambia la posición actual del vuelo. Parámetro: currentPosition, la nueva posición.
        public void SetCurrentPosition(Position currentPosition)
        { this.currentPosition = currentPosition; }

        // Cambia el destino del vuelo. Parámetro: finalPosition, la nueva posición de destino.
        public void SetFinalPosition(Position finalPosition)
        { this.finalPosition = finalPosition; }

        // Cambia la velocidad actual del vuelo. Parámetro: velocidad, la nueva velocidad.
        public void SetVelocidad(double velocidad)
        // Setter del atributo velocidad
        // es de tipo void porque no devuelve nada
        { this.velocidad = velocidad; }

        // Cambia la categoría del avión. Parámetro: categoria, Heavy, Medium o Light.
        public void SetCategoria(CategoriaAvion categoria)
        { this.categoria = categoria; }

        // Cambia la categoría a partir de su letra (H, M o L, en mayúscula o minúscula).
        // Devuelve true si la letra es válida y false si no lo es (en ese caso no cambia nada).
        public bool SetCategoriaDesdeLetra(string letra)
        {
            string l = letra.Trim().ToUpper();
            if (l == "H")
                categoria = CategoriaAvion.Heavy;
            else if (l == "M")
                categoria = CategoriaAvion.Medium;
            else if (l == "L")
                categoria = CategoriaAvion.Light;
            else
                return false;
            return true;
        }

        // Cambia la altitud actual del vuelo.
        public void SetAltitud(int altitud)
        {
            this.altitud = altitud;
        }

        // Guarda la altitud configurada para restaurarla al reiniciar.
        public void SetAltitudOriginal(int altitud)
        {
            this.altitudOriginal = altitud;
        }

        // Restaura la altitud configurada originalmente para el vuelo.
        public void RestaurarAltitudOriginal()
        {
            this.altitud = altitudOriginal;
        }

        // Asigna al vuelo un color aleatorio, solo si todavía no tiene ninguno. No devuelve nada.
        public void SetRandomColor()
        {
            if (this.color == Color.Empty)
            {
                Color color = Color.FromArgb(
                    generadorAleatorio.Next(40, 221),
                    generadorAleatorio.Next(40, 221),
                    generadorAleatorio.Next(40, 221));

                this.color = color;
            }
        }

        // METODOS (funciones)

        // Mueve el vuelo en línea recta hacia su destino durante el tiempo indicado como parámetro.
        // Si llega o se pasa del destino, se queda exactamente en el destino.
        public void Mover(double tiempo)
        {
            // Distancia que recorre el avión durante el tiempo indicado
            double distancia = tiempo * velocidad;

            // Vector desde la posición actual hasta el destino
            double dx = finalPosition.GetX() - currentPosition.GetX();
            double dy = finalPosition.GetY() - currentPosition.GetY();

            // Longitud de la trayectoria que falta
            double longitud = Math.Sqrt(dx * dx + dy * dy);
            if (longitud == 0)
                return;

            // Dirección de la trayectoria
            double direccionX = dx / longitud;
            double direccionY = dy / longitud;

            // Nueva posición según la ecuación del movimiento
            double x = currentPosition.GetX() + distancia * direccionX;
            double y = currentPosition.GetY() + distancia * direccionY;

            Position nuevaPosicion = new Position(x, y);

            // Si llega o se pasa del destino, lo dejamos exactamente en el destino
            if (currentPosition.Distancia(nuevaPosicion) >= longitud)
                nuevaPosicion = finalPosition;
            currentPosition = nuevaPosicion;
        }

        // Comprueba si el vuelo ha llegado a su destino.
        // Devuelve true si la posición actual coincide con el destino, o false si todavía está en vuelo.
        public bool HasArrived()
        {
            bool resultado = false;

            if (currentPosition.Distancia(finalPosition) == 0)
                resultado = true;
            return resultado;
        }

        // Devuelve el vuelo a su posición inicial. No cambia la velocidad. No devuelve nada.
        public void Restart()
        { currentPosition = initialPosition; }

        // Pone de nuevo la velocidad original del vuelo (deshace cualquier cambio de velocidad). No devuelve nada.
        public void RestaurarVelocidadesOriginales()
        {
            this.SetVelocidad(this.GetVelocidadOriginal());
        }

        // Calcula la distancia entre la posición actual de este vuelo y la del vuelo indicado como parámetro.
        // Devuelve la distancia (double).
        public double Distance(FlightPlan plan)
        {
            double twoPlansDistance = this.currentPosition.Distancia(plan.currentPosition);
            // este método lo que hace es coger la currentposition y hacer la distancia respecto a otro plan de vuelo "plan" que será un parámetro que le daremos
            return twoPlansDistance;
        }

        // escribe en consola los datos del plan de vuelo
        public void EscribeConsola()
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Velocidad: {0:F2}", velocidad);
            Console.WriteLine("Posición actual: ({0:F2},{1:F2})", currentPosition.GetX(), currentPosition.GetY());
            if (this.HasArrived())
                // se encarga de avisar si hemos llegado a nuestro destino
                Console.WriteLine("Hemos llegado a nuestro destino");
            Console.WriteLine("******************************");
        }
        // Crea una copia del objeto FlightPlan actual
        public FlightPlan Clonar()
        {
            FlightPlan copia = new FlightPlan
            (
                this.id,
                this.company,
                this.initialPosition.GetX(),
                this.initialPosition.GetY(),
                this.finalPosition.GetX(),
                this.finalPosition.GetY(),
                this.velocidadoriginal
            );
            copia.SetVelocidad(this.velocidad);
            copia.SetAltitud(this.altitud);
            copia.SetAltitudOriginal(this.altitudOriginal);
            copia.SetCategoria(this.categoria);
            copia.SetCurrentPosition(this.currentPosition.Clonar());
            copia.color = this.color;
            return copia;
        }
    }
}

// IMPORTANTE PARA ENTENDER EL CÓDIGO:
//---------------------------------------------------------------------------------------------------------------------------------------------
//EXPLICACIÓN DEL METODO SETVELOCIDAD:
// this es como hacer un self de python
// setvelocidad es un método, un objeto flight plan lo llamará y trabajará sobre él
// lo habitual es tener un set para cada atributo, osea haces un set de cada atributo como yo modificaciones quiera

//EXPLICACIÓN DEL METODO GETVELOCIDAD:
//los gets sirven para leer la velocidad y devolverlo
// public double(porque velocidad es double) getVelocidad("un get no necesita nada, por lo tanto no parametros")
// por lo tanto esto queda --> public double GetVelocidad()
// { return velocidad; }
//---------------------------------------------------------------------------------------------------------------------------------------------