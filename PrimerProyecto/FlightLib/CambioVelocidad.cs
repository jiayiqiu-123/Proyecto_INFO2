using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    // guardarmun cambio de velocidad de un vuelo (vuelo, compañía, velocidad antes/después)
    public class CambioVelocidad
    {
        string id;
        string compania;
        double velocidadAnterior;
        double velocidadNueva;

        // Crea el registro de un cambio de velocidad. Parámetros: id del vuelo, compañía, velocidad anterior y velocidad nueva.
        public CambioVelocidad(string id, string compania, double velocidadAnterior, double velocidadNueva)
        {
            this.id = id;
            this.compania = compania;
            this.velocidadAnterior = velocidadAnterior;
            this.velocidadNueva = velocidadNueva;
        }

        // Devuelve el identificador del vuelo afectado.
        public string GetId()
        { return id; }

        // Devuelve el nombre de la compañía del vuelo afectado.
        public string GetCompania()
        { return compania; }

        // Devuelve la velocidad que tenía el vuelo antes del cambio.
        public double GetVelocidadAnterior()
        { return velocidadAnterior; }

        // Devuelve la velocidad que tiene el vuelo después del cambio.
        public double GetVelocidadNueva()
        { return velocidadNueva; }
    }
}