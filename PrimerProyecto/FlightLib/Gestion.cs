using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace FlightLib
{
    public class Gestion
    {
        SQLiteConnection cnx;
        string usuarioActual = "";

        //abre la conexión con la base de datos (hay que llamarlo antes de usar cualquier otro método)
        public void Iniciar()
        {
            //ruta desde bin\Debug hasta el fichero de la base de datos
            string rutaBaseDatos = "..\\..\\..\\BaseDatos\\proyecto.db";
            // Si el fichero no existe (por ejemplo, porque el nombre está mal escrito) se avisa con una excepción.
            // Sin esta comprobación SQLite crearía una base de datos vacía nueva y los errores aparecerían más tarde.
            if (!File.Exists(rutaBaseDatos))
                throw new FileNotFoundException("No se encuentra la base de datos: " + rutaBaseDatos);
            // FailIfMissing: tampoco se crea una base de datos nueva si el fichero desaparece justo antes de abrirlo
            string dataSource = "Data Source=" + rutaBaseDatos + ";FailIfMissing=True";
            //se crea el conector con esa ruta
            cnx = new SQLiteConnection(dataSource);
            //se abre la conexión
            cnx.Open();
            // crea la tabla de compañías nueva (si no está existiendo ya)
            string sqlTablaCompanias = "CREATE TABLE IF NOT EXISTS companias (nombre varchar PRIMARY KEY, telefono varchar, email varchar)";
            SQLiteCommand comandoTablaCompanias = new SQLiteCommand(sqlTablaCompanias, cnx);
            comandoTablaCompanias.ExecuteNonQuery();
        }

        //cierra la conexión con la base de datos
        public void Cerrar()
        {
            // si la conexión no se llegó a abrir (por ejemplo, porque no existe la base de datos) no hay nada que cerrar
            if (cnx != null)
                cnx.Close();
        }

        //devuelve el usuario que ha iniciado sesión
        public string GetUsuarioActual()
        {
            return usuarioActual;
        }
        //busca un usuario por su username y devuelve una tabla con el resultado
        //(0 filas si no existe, 1 fila si existe)
        public DataTable buscarUsuario(string username)
        {
            //tabla donde se guardará el resultado de la consulta
            DataTable dt = new DataTable();
            //consulta SQL: selecciona el usuario con ese username
            string sql = "SELECT * FROM usuarios WHERE username='" + username + "'";
            //el adaptador ejecuta la consulta sobre la conexión abierta
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            //se rellena la tabla con el resultado
            adp.Fill(dt);
            //se devuelve la tabla
            return dt;
        }

        //añade un usuario nuevo; devuelve 0 si lo añade y -1 si no puede
        public int nuevoUsuario(string username, string password)
        {
            DataTable consulta = buscarUsuario(username);
            //si la consulta devuelve alguna fila, el usuario ya existe
            if (consulta.Rows.Count > 0)
            {
                return -1;
            }

            //consulta SQL para insertar el usuario nuevo
            string sql = "INSERT INTO usuarios VALUES ('" + username + "', '" + password + "')";
            //comando que ejecutará la operación sobre la base de datos
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            //se ejecuta y se guarda cuántas filas se han modificado
            int affectedRows = command.ExecuteNonQuery();

            //si se ha insertado una fila, todo ha ido bien
            if (affectedRows == 1)
                return 0;
            else
                return -1;
        }
        //comprueba usuario y contraseña
        //devuelve 0 si son correctos, -1 si el usuario no existe y -2 si la contraseña es incorrecta
        public int comprobarLogin(string username, string password)
        {
            DataTable consulta = buscarUsuario(username);

            //si no hay ninguna fila, el usuario no existe
            if (consulta.Rows.Count == 0)
                return -1;

            //la contraseña guardada está en la fila 0, columna 1
            string guardada = consulta.Rows[0][1].ToString();

            //se compara la contraseña guardada con la escrita
            if (guardada == password)
            {
                //login correcto: se guarda quién ha entrado
                usuarioActual = username;
                return 0;
            }
            else
                return -2;
        }

        //registra un usuario nuevo comprobando antes los datos
        //devuelve 0 si se crea, -1 si el usuario está vacío, -2 si la contraseña está vacía
        //y -3 si el usuario ya existe o no se ha podido crear
        public int registrarUsuario(string username, string password)
        {
            //el usuario no puede estar vacío
            if (username == "")
                return -1;

            //la contraseña no puede estar vacía
            if (password == "")
                return -2;

            //se intenta añadir el usuario a la base de datos
            int r = nuevoUsuario(username, password);
            if (r == 0)
                return 0;
            else
                return -3;
        }

        // devolver la tabla con todas las compañías (nombre, teléfono, email)
        public DataTable GetCompanias()
        {
            // tabla donde se guardará el resultado de lo que consultemos
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);
            return dt;
        }

        // buscar una compañía por su nombre y se devuelve una tabla con el resultado (0 filas si no existe, 1 fila si existe)
        public DataTable BuscarCompania(string nombre)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias WHERE nombre='" + nombre + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);
            return dt;
        }

        // añadimos una compañía nueva (devuelve 0 si la añade, -1 si ya existe una del mismo nombre y -2 si no se puede crear)
        public int AnadirCompania(string nombre, string telefono, string email)
        {
            // para comprobar de base que NO se puede añadir una compañía con alguno de los datos vacíos
            if (nombre == "" || telefono == "" || email == "")
                return -2;

            // como el nombre es PRIMARY KEY, si ya existe una compañía con ese nombre no podemos añadir otra con el mismo
            DataTable consulta = BuscarCompania(nombre);
            // si la consulta devuelve alguna fila (que la fila no sea 0 por la condición que hemos dado antes)
            if (consulta.Rows.Count > 0)
            {
                return -1;
            }
            string sql = "INSERT INTO companias VALUES ('" + nombre + "', '" + telefono + "', '" + email + "')";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            command.ExecuteNonQuery();
            return 0;
        }

        // eliminar una compañía con el nombre dado (devuelve 0 si la borra, -1 si no existía de antemano)
        public int EliminarCompania(string nombre)
        {
            string sql = "DELETE FROM companias WHERE nombre='" + nombre + "'";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            int filasborradas = command.ExecuteNonQuery();
            if (filasborradas == 1)
                return 0;
            else
                return -1;
        }

        // modificar los datos de una compañía (el telefono o mail) de una compañía que ya existe (el nombre no porque es PRIMARY KEY)
        // (return 0 si la modifica, -1 si no extistia antes, -2 si algún dato es vacío)
        public int ModificarCompania(string nombre, string telefono, string email)
        {
            if (nombre == "" || telefono == "" || email == "")
            {
                return -2;
            }

            string sql = "UPDATE companias SET telefono='" + telefono + "', email='" + email + "' WHERE nombre='" + nombre + "'";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            int filasModificadas = command.ExecuteNonQuery();
            if (filasModificadas == 1)
                return 0;
            else
                return -1;
        }
    }
}
