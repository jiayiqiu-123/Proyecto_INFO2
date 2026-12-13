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

        public CambioVelocidad(string id, string compania, double velocidadAnterior, double velocidadNueva)
        {
            this.id = id;
            this.compania = compania;
            this.velocidadAnterior = velocidadAnterior;
            this.velocidadNueva = velocidadNueva;
        }

        public string GetId()
        { return id; }

        public string GetCompania()
        { return compania; }

        public double GetVelocidadAnterior()
        { return velocidadAnterior; }

        public double GetVelocidadNueva()
        { return velocidadNueva; }
    }
}