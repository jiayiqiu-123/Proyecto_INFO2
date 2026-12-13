using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using FlightLib;
using System.Diagnostics;

namespace SimuladorDeWindowsForm
{
    // Muestra el listado de cambios de velocidad realizados (a mano o al resolver conflictos)
    // y, para cada cambio, el teléfono y el email de la compañía afectada, sacados de la base de datos.
    public partial class FormCambiosVelocidad : Form
    {
        List<CambioVelocidad> cambios = new List<CambioVelocidad>();

        // Crea la ventana con el tema y el icono de la aplicación.
        public FormCambiosVelocidad()
        {
            InitializeComponent();
            Tema.Aplicar(this);
            this.Icon = LogoApp.Icono();
            lblResumen.ForeColor = Tema.TextoSecundario;
        }

        // Recibe la lista de cambios que se quiere mostrar.
        // Parámetro: lista, normalmente ListaVuelos.GetCambiosVelocidad().
        public void SetCambios(List<CambioVelocidad> lista)
        {
            if (lista != null)
                cambios = lista;
        }

        // Al abrir la ventana se rellena la tabla: una fila por cambio, con los datos de contacto de la compañía.
        private void FormCambiosVelocidad_Load(object sender, EventArgs e)
        {
            tablaCambios.Rows.Clear();
            if (cambios.Count == 0)
            {
                lblResumen.Text = "Todavía no se ha realizado ningún cambio de velocidad.";
                return;
            }

            // Contactos de las compañías. Si la base de datos no se puede abrir, se sigue mostrando la tabla igualmente.
            Dictionary<string, string[]> contactos;
            bool baseDisponible = true;
            try
            {
                contactos = LeerContactos();
            }
            catch (Exception)
            {
                contactos = new Dictionary<string, string[]>();
                baseDisponible = false;
            }

            for (int i = 0; i < cambios.Count; i++)
            {
                CambioVelocidad cambio = cambios[i];
                string[] contacto;
                if (!contactos.TryGetValue(cambio.GetCompania(), out contacto))
                    contacto = baseDisponible ? new string[] { "No registrada", "No registrada" } : new string[] { "No disponible", "No disponible" };

                tablaCambios.Rows.Add(i + 1, cambio.GetId(), cambio.GetCompania(),
                    cambio.GetVelocidadAnterior().ToString("F0"), cambio.GetVelocidadNueva().ToString("F0"),
                    contacto[0], contacto[1]);
            }

            lblResumen.Text = cambios.Count == 1
                ? "Se ha realizado 1 cambio de velocidad."
                : "Se han realizado " + cambios.Count + " cambios de velocidad.";
            if (!baseDisponible)
                lblResumen.Text += " (No se ha podido abrir la base de datos de compañías.)";
        }

        // Busca en la base de datos el teléfono y el email de cada compañía que aparece en los cambios.
        // Abre la base una sola vez. Devuelve un diccionario nombre de compañía -> { teléfono, email }
        // (solo con las compañías registradas). Lanza una excepción si la base de datos no se puede abrir.
        Dictionary<string, string[]> LeerContactos()
        {
            Dictionary<string, string[]> contactos = new Dictionary<string, string[]>();
            Gestion baseDatos = new Gestion();
            baseDatos.Iniciar();
            try
            {
                foreach (CambioVelocidad cambio in cambios)
                {
                    string nombre = cambio.GetCompania();
                    if (contactos.ContainsKey(nombre))
                        continue;
                    DataTable compania = baseDatos.BuscarCompania(nombre);
                    if (compania.Rows.Count > 0)
                        contactos[nombre] = new string[] { compania.Rows[0]["telefono"].ToString(), compania.Rows[0]["email"].ToString() };
                }
            }
            finally
            {
                baseDatos.Cerrar();
            }
            return contactos;
        }

        // Cierra la ventana.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // para avisar a las compañías afectadas por cambios (abre con un mensaje a la compañía)
        private void btnAvisar_Click(object sender, EventArgs e)
        {
            if (tablaCambios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona en la tabla el cambio de velocidad que quieres avisar.");
                return;
            }

            // remember!!: columnas: 1 = vuelo, 2 = compañía, 3 = velocidad anterior, 4 = velocidad nueva, 6 = email
            DataGridViewRow fila = tablaCambios.SelectedRows[0];
            string vuelo = fila.Cells[1].Value.ToString();
            string compania = fila.Cells[2].Value.ToString();
            string velocidadAnterior = fila.Cells[3].Value.ToString();
            string velocidadNueva = fila.Cells[4].Value.ToString();
            string email = fila.Cells[6].Value.ToString();

            // si la compañía no está en la base de datos
            if (!email.Contains("@"))
            {
                MessageBox.Show("La compañía " + compania + " no tiene email registrado.\nAñádela en Opciones → Compañías aéreas.");
                return;
            }

            // asunto y texto del correo
            string asunto = "Cambio de velocidad del vuelo " + vuelo;
            string mensaje =
                "Estimada compañía " + compania + ":\r\n\r\n" +
                "Le informamos de que, para mantener la distancia de seguridad con otros vuelos, " +
                "la velocidad del vuelo " + vuelo + " ha sido modificada de " + velocidadAnterior +
                " a " + velocidadNueva + ".\r\n\r\n" +
                "Un saludo,\r\n" +
                "Control de tráfico aéreo";

            // enlace de Gmail que abre directamente la ventana de "Redactar" con todo escrito
            string enlace = "https://mail.google.com/mail/?view=cm&fs=1" +
                "&to=" + Uri.EscapeDataString(email) +
                "&su=" + Uri.EscapeDataString(asunto) +
                "&body=" + Uri.EscapeDataString(mensaje);

            Clipboard.SetText(mensaje);
            try
            {
                Process.Start(enlace);
            }
            catch (Exception)
            {
                // si no se ha podido abrir el navegador, el mensaje ya está copiado y se puede pegar en cualquier correo
                MessageBox.Show("No se ha podido abrir Gmail.\n" +
                    "El mensaje ya está copiado: puedes pegarlo (Ctrl + V) en tu correo y enviarlo a " + email + ".");
            }
        }
    }
}
