using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolFactur.BD
{
    public class ConexionBD
    {
        private string cadenaConexion = "server=localhost;port=3307;database=polfacturbd;uid=polfactur;pwd=polfactur123;";

        public MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            return conexion;
        }
    }
}