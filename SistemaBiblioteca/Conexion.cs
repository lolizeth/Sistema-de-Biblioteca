using MySql.Data.MySqlClient;
using System;

namespace SistemaBiblioteca
{
    internal class Conexion
    {
        // Conexión a MySQL en localhost con usuario root y sin contraseña
        private string cadenaConexion = "Server=localhost;database=biblioteca;uid=root;password=lolo20;";

        public MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            return conexion;
        }
    }
}
