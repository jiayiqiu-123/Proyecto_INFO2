using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimuladorDeWindowsForm
{
    public partial class FormInformacionAvion : Form
    {
        FlightPlan vuelo;
        Gestion mi_base = new Gestion();
        // Crea la ventana con el tema y el icono de la aplicación.
        public FormInformacionAvion()
        {
            InitializeComponent();

            // Apariencia común de Skylane: colores del tema activo e icono de la aplicación.
            Tema.Aplicar(this);
            this.Icon = LogoApp.Icono();
        }

        // Setter
        public void SetVuelo(FlightPlan vuelo)
        {
            this.vuelo = vuelo;
        }

        // Busca en la base de datos el teléfono y el email de una compañía.
        // Parámetro: nombre de la compañía. Devuelve { teléfono, email }, o null si la compañía no está registrada.
        // Lanza una excepción si la base de datos no se puede abrir.
        string[] BuscarContacto(string nombre)
        {
            mi_base.Iniciar();
            try
            {
                DataTable compania = mi_base.BuscarCompania(nombre);
                if (compania.Rows.Count == 0)
                    return null;
                // fila 0 = la compañía encontrada
                return new string[] { compania.Rows[0]["telefono"].ToString(), compania.Rows[0]["email"].ToString() };
            }
            finally
            {
                mi_base.Cerrar();
            }
        }

        // Al abrir el formulario, muestra los datos del vuelo en la etiqueta.
        private void FormInformacionAvion_Load(object sender, EventArgs e)
        {
            if (vuelo == null)
                return;
            Position posicionActual = vuelo.GetCurrentPosition();
            Position posicionDestino = vuelo.GetFinalPosition();

            // buscamos la compañía en la base de datos para sacar su teléfono y email para luego ponerlo en infomación
            string telefono = "No registrada";
            string email = "No registrada";
            try
            {
                string[] contacto = BuscarContacto(vuelo.GetCompany());
                if (contacto != null)
                {
                    telefono = contacto[0];
                    email = contacto[1];
                }
            }
            catch (Exception)
            {
                // si la base de datos no se puede abrir, se muestran el resto de datos igualmente
                telefono = "No disponible (error en la base de datos)";
                email = "No disponible (error en la base de datos)";
            }

            lblInformacion.Text =
                "Identificador: " + vuelo.GetId() + "\n" +
                "Compañía: " + vuelo.GetCompany() + "\n" +
                "Teléfono: " + telefono + "\n" +
                "Email: " + email + "\n" +
                "Categoría: " + vuelo.GetCategoria() + " (seguridad x" + vuelo.GetFactorSeguridad().ToString("0.##") + ")\n" +
                "Velocidad: " + vuelo.GetVelocidad().ToString("F2") + "\n" +
                "Altitud: FL" + (vuelo.GetAltitud() / 100).ToString("D3") + "\n" +
                "Posición actual: (" + posicionActual.GetX().ToString("F2") + ", " + posicionActual.GetY().ToString("F2") + ")\n" +
                "Destino: (" + posicionDestino.GetX().ToString("F2") + ", " + posicionDestino.GetY().ToString("F2") + ")";
        }
    }
}
