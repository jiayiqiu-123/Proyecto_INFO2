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
        public FormInformacionAvion()
        {
            InitializeComponent();
        }

        // Setter
        public void SetVuelo(FlightPlan vuelo)
        {
            this.vuelo = vuelo;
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
            mi_base.Iniciar();
            DataTable compania = mi_base.BuscarCompania(vuelo.GetCompany());
            if (compania.Rows.Count > 0)
            {
                // fila 0 = la compañía encontrada
                telefono = compania.Rows[0]["telefono"].ToString();
                email = compania.Rows[0]["email"].ToString();
            }
            mi_base.Cerrar();

            lblInformacion.Text =
                "Identificador: " + vuelo.GetId() + "\n" +
                "Compañía: " + vuelo.GetCompany() + "\n" +
                "Teléfono: " + telefono + "\n" +
                "Email: " + email + "\n" +
                "Velocidad: " + vuelo.GetVelocidad().ToString("F2") + "\n" +
                "Altitud: FL" + (vuelo.GetAltitud() / 100).ToString("D3") + "\n" +
                "Posición actual: (" + posicionActual.GetX().ToString("F2") + ", " + posicionActual.GetY().ToString("F2") + ")\n" +
                "Destino: (" + posicionDestino.GetX().ToString("F2") + ", " + posicionDestino.GetY().ToString("F2") + ")";
        }
    }
}
