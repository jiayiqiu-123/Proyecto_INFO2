// =====================================================================================
//  APUNTES (resumen de teoría para el examen). Este fichero solo tiene comentarios:
//  no hace nada en el programa.
// =====================================================================================
//
// ---------------------------------------- BLO-3 ----------------------------------------
//
//  LIST                                            VECTOR
//    Crear    : List<Tipo> l = new List<Tipo>();     Persona[] v = new Persona[10];
//    Añadir   : l.Add(objeto);                       v[i] = objeto;
//    Acceder  : Tipo t = l[indice];                  Tipo o = v[i];
//    Número   : l.Count
//    Bucles   : foreach (Tipo e in l) { ... e ... }
//               while (i < l.Count) { ... l[i] ... i++; }
//               for (int i = 0; i < l.Count; i++) { ... l[i] ... }
//    Quitar   : l.Remove(objeto);
//    Ordenar  : l.Sort();
//
//  QUEUE (cola: el primero que entra es el primero que sale)
//    Crear    : Queue<Tipo> q = new Queue<Tipo>();
//    Añadir   : q.Enqueue(objeto);
//    Acceder  : Tipo t = q.Dequeue();     (lo saca de la cola)
//    Número   : q.Count
//    Bucles   : foreach (Tipo e in q) { ... e ... }
//               while (0 < q.Count) { ... e = q.Dequeue(); ... }
//               NO: while (i < q.Count)  /  NO: for (int i = 0; i < q.Count; i++)
//               (al hacer Dequeue, Count baja y el bucle se salta elementos)
//
//  STACK (pila: el último que entra es el primero que sale)
//    Crear    : Stack<Tipo> s = new Stack<Tipo>();
//    Añadir   : s.Push(objeto);
//    Acceder  : Tipo t = s.Pop();         (lo saca de la pila)
//    Número   : s.Count
//    Bucles   : foreach (Tipo e in s) { ... e ... }
//               while (0 < s.Count) { ... e = s.Pop(); ... }
//
//  * foreach es lo más sencillo para recorrerlo todo una vez.
//
//  FICHEROS
//    StreamReader R = new StreamReader("fichero.txt");
//    string linea = R.ReadLine();          // null cuando se acaba el fichero
//    R.Close();
//
//    StreamWriter W = new StreamWriter("fichero.txt");
//    W.WriteLine("...");                   // escribe y salta de línea
//    W.Write("...");                       // escribe palabra por palabra (sin saltar de línea)
//    W.Close();
//
// ---------------------------------------- BLO-4 ----------------------------------------
//
//  ABRIR LA BASE DE DATOS (SQLite)
//    string dataSource = "Data Source=fichero.db";
//    cnx = new SQLiteConnection(dataSource);
//    cnx.Open();
//      ...
//    cnx.Close();
//
//  CREAR LA BASE DE DATOS SI NO EXISTE
//    public void CreateNewDatabase()
//    {
//        if (!System.IO.File.Exists("Viajes.db"))
//        {
//            SQLiteConnection.CreateFile("Viajes.db");
//        }
//    }
//
//  CREAR UNA TABLA
//    public void CreateTable()
//    {
//        string sql = "CREATE TABLE IF NOT EXISTS misViajes (origen varchar(20), destino varchar(20), precio real)";
//        SQLiteCommand command = new SQLiteCommand(sql, cnx);
//        command.ExecuteNonQuery();
//    }
//
//  INSERT, DELETE, UPDATE
//    string query = "INSERT INTO ...";
//    SQLiteCommand command = new SQLiteCommand(query, cnx);
//    int rows = command.ExecuteNonQuery();          // devuelve cuántas filas ha cambiado
//
//    INSERT INTO clientes VALUES ('...', '...', 25)
//    UPDATE clientes SET nombre = 'Pepe' WHERE DNI = '...'
//    DELETE FROM clientes WHERE DNI = '...'
//
//  SELECT
//    DataTable dt = new DataTable();
//    string sql = "SELECT ...";
//    SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
//    int rows = adp.Fill(dt);
//
//    SELECT count(*) FROM clientes
//    SELECT * FROM clientes WHERE edad > 18 ORDER BY edad ASC     (DESC = de mayor a menor)
//    SELECT * FROM clientes WHERE edad > 18 AND edad < 30
//    SELECT max(edad) FROM clientes
//
//  BUCLE SENCILLO SOBRE EL RESULTADO
//    DataTable dt = new DataTable();
//    [...]
//    int i = 0;
//    while (i < dt.Rows.Count)
//    {
//        double precio = Convert.ToDouble(dt.Rows[i]["precio"]);
//        [...]
//        i++;
//    }
//
// ------------------------------------- SPLIT -------------------------------------------
//
//    string linea = Console.ReadLine();
//    string[] trozos = linea.Split(' ');
//    if (trozos.Length > ...)
//    {
//        ...
//    }
//    else
//    {
//        try
//        {
//            ...
//        }
//        catch (FormatException) { ... }            // letras donde iba un número
//        catch (FileNotFoundException) { ... }      // el fichero no existe
//        catch (SQLiteException) { ... }            // error de la base de datos
//    }
//
// ------------------------------------- FORM --------------------------------------------
//
//    namespace Interfaz
//    {
//        public partial class Form1 : Form          // (Form1, Form2, Form3 ...)
//        {
//            public Form1()
//            {
//                InitializeComponent();
//            }
//        }
//    }
//
// ------------------------------------ RECUERDA -----------------------------------------
//
//  * En string sql = "..." los textos (string) van entre comillas simples:
//        "... WHERE nombre = '" + variable + "'"
//  * Pasar todos los trozos a lo que toca (número, texto...) antes de meterlos en el string del SQL.
//  * Lo que sale de dt.Rows[i]["precio"] es un object: hay que convertirlo (Convert.ToDouble...).
//  * Conversiones:  Convert.ToInt32(texto);   Convert.ToDouble(texto);   numero.ToString();
//  * Al escribir en un fichero, no olvidar los espacios entre los datos.
//
// =====================================================================================
