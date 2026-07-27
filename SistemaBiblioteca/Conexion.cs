using MySql.Data.MySqlClient;
using System;

namespace SistemaBiblioteca
{
    internal class Conexion
    {
        
        private string cadenaConexion = "Server=localhost;database=biblioteca;uid=root;password=lolo20;";

        public MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            return conexion;
        }
    }
}
