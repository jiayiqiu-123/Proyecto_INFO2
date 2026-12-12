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
    public partial class FormCompanias : Form
    {
        Gestion mi_base = new Gestion();

        // carga las compañías de la base de datos y las pone en la tabla
        private void MostrarCompanias()
        {
            dgvCompanias.DataSource = mi_base.GetCompanias();
        }
        public FormCompanias()
        {
            InitializeComponent();
        }

        private void dvgCompanias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FormCompanias_Load(object sender, EventArgs e)
        {
            // para que se abra la base de datos con la información de las compañías al abrir al ventana
            mi_base.Iniciar();
            MostrarCompanias();
        }

        private void btnAnadir_Click(object sender, EventArgs e)
        {
            // el nombre no puede tener espacios
            if (txtNombre.Text.Contains(" "))
            {
                MessageBox.Show("El nombre no puede tener espacios.");
                return;
            }
            // si se ha escrito un email, tiene que tener @
            if (txtEmail.Text != "")
            {
                if (txtEmail.Text.Contains("@") == false)
                {
                    MessageBox.Show("El email no es correcto.");
                    return;
                }
            }

            int resultado = mi_base.AnadirCompania(txtNombre.Text, txtTelefono.Text, txtEmail.Text);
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
                txtNombre.Text = "";
                txtTelefono.Text = "";
                txtEmail.Text = "";
                MostrarCompanias();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // para borrar solo hace falta el nombre
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Escribe el nombre de la compañía que quieres borrar.");
                return;
            }

            int resultado = mi_base.EliminarCompania(txtNombre.Text);
            if (resultado == -1)
            {
                MessageBox.Show("No existe ninguna compañía con ese nombre.");
            }
            else
            {
                MessageBox.Show("Compañía borrada.");
                txtNombre.Text = "";
                txtTelefono.Text = "";
                txtEmail.Text = "";
                MostrarCompanias();
            }
        }

        private void FormCompanias_FormClosing(object sender, FormClosingEventArgs e)
        {
            // al cerrar la ventana: cerramos la base de datos
            mi_base.Cerrar();
        }

    }
}
