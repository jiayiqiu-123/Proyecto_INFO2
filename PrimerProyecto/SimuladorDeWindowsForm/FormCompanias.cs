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
    // Ventana para ver, añadir y borrar compañías aéreas de la base de datos.
    // La base de datos se abre al abrir la ventana y se cierra al cerrarla.
    public partial class FormCompanias : Form
    {
        Gestion mi_base = new Gestion();
        bool baseAbierta = false;   // true si se ha podido abrir la base de datos

        // Crea la ventana con el tema y el icono de la aplicación.
        public FormCompanias()
        {
            InitializeComponent();

            // Apariencia común de Skylane: colores del tema activo e icono de la aplicación.
            btnAnadir.Tag = "principal";   // botón de la acción principal, con el color de acento
            Tema.Aplicar(this);
            this.Icon = LogoApp.Icono();
        }

        // Carga las compañías de la base de datos y las pone en la tabla.
        private void MostrarCompanias()
        {
            dgvCompanias.DataSource = mi_base.GetCompanias();
        }

        // Al abrir la ventana se abre la base de datos y se muestran las compañías.
        // Si la base de datos no existe o está dañada, se avisa y se cierra la ventana (el programa sigue funcionando).
        private void FormCompanias_Load(object sender, EventArgs e)
        {
            try
            {
                mi_base.Iniciar();
                baseAbierta = true;
                MostrarCompanias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se puede abrir la base de datos de compañías.\n\n" + ex.Message,
                    "Skylane", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        // Comprueba que un teléfono solo tenga números (se permiten espacios y un "+" al principio).
        // Parámetro: telefono, el texto escrito. Devuelve true si es un teléfono válido.
        private bool TelefonoValido(string telefono)
        {
            string limpio = telefono.Replace(" ", "");
            if (limpio.StartsWith("+"))
                limpio = limpio.Substring(1);
            if (limpio.Length < 6 || limpio.Length > 15)
                return false;
            foreach (char c in limpio)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        // Botón Añadir: valida los datos y añade la compañía a la base de datos.
        private void btnAnadir_Click(object sender, EventArgs e)
        {
            // el nombre no puede tener espacios
            if (txtNombre.Text.Contains(" "))
            {
                MessageBox.Show("El nombre no puede tener espacios.");
                return;
            }
            // el teléfono tiene que ser un número (si se escriben letras se avisa)
            if (txtTelefono.Text != "" && !TelefonoValido(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono solo puede tener números (de 6 a 15 cifras, con un + opcional al principio).");
                return;
            }
            // si se ha escrito un email, tiene que tener @
            if (txtEmail.Text != "" && !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("El email no es correcto.");
                return;
            }

            int resultado;
            try
            {
                resultado = mi_base.AnadirCompania(txtNombre.Text, txtTelefono.Text, txtEmail.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en la base de datos: " + ex.Message);
                return;
            }

            if (resultado == -2)
            {
                MessageBox.Show("Rellena todos los campos.");
            }
            else if (resultado == -1)
            {
                MessageBox.Show("Ya existe una compañía con ese nombre.");
            }
            else
            {
                MessageBox.Show("Compañía añadida.");
                LimpiarCampos();
                MostrarCompanias();
            }
        }

        // Botón Eliminar: borra de la base de datos la compañía con el nombre escrito.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // para borrar solo hace falta el nombre
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Escribe el nombre de la compañía que quieres borrar.");
                return;
            }

            int resultado;
            try
            {
                resultado = mi_base.EliminarCompania(txtNombre.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al borrar en la base de datos: " + ex.Message);
                return;
            }

            if (resultado == -1)
            {
                MessageBox.Show("No existe ninguna compañía con ese nombre.");
            }
            else
            {
                MessageBox.Show("Compañía borrada.");
                LimpiarCampos();
                MostrarCompanias();
            }
        }

        // Vacía las tres cajas de texto.
        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtTelefono.Text = "";
            txtEmail.Text = "";
        }

        // Al cerrar la ventana se cierra la base de datos (solo si se llegó a abrir).
        private void FormCompanias_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (baseAbierta)
                mi_base.Cerrar();
        }

        // Botón Modificar: cambia el teléfono y el email de la compañía con el nombre escrito.
        private void btnModificar_Click(object sender, EventArgs e)
        {
            // para tener en cuenta que compañía vamos a modificar
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Selecciona una compañía de la tabla o escribe su nombre.");
                return;
            }

            if (txtTelefono.Text != "" && !TelefonoValido(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono solo puede tener números (de 6 a 15 cifras, con un + opcional al principio).");
                return;
            }
            if (txtEmail.Text != "" && !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("El email no es correcto.");
                return;
            }

            int resultado;
            try
            {
                resultado = mi_base.ModificarCompania(txtNombre.Text, txtTelefono.Text, txtEmail.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar en la base de datos: " + ex.Message);
                return;
            }

            if (resultado == -2)
            {
                MessageBox.Show("Rellena todos los campos.");
            }
            else if (resultado == -1)
            {
                MessageBox.Show("No existe ninguna compañía con ese nombre.");
            }
            else
            {
                MessageBox.Show("Compañía modificada.");
                LimpiarCampos();
                MostrarCompanias();
            }
        }

        // Al hacer clic en una fila de la tabla, copia los datos de esa compañía en las cajas de texto para poder modificarla o borrarla.
        private void dgvCompanias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvCompanias.Rows[e.RowIndex];
                // columnas: 0 = nombre, 1 = teléfono, 2 = email
                txtNombre.Text = fila.Cells[0].Value.ToString();
                txtTelefono.Text = fila.Cells[1].Value.ToString();
                txtEmail.Text = fila.Cells[2].Value.ToString();
            }
        }
    }
    
}
