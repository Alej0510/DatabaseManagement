using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace GestionBD.Estructura
{
    internal class ConexionBD
    {
        private static string cadenaConexion = "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=Biblioteca";
        public static NpgsqlConnection ObtenerConexion()
        {
            try
            {
                NpgsqlConnection conexion = new NpgsqlConnection(cadenaConexion);
                conexion.Open();
                return conexion;
            }

            catch (Exception ex)
            {
                throw new Exception("Error al conectar con la base de datos: " + ex.Message);
            }
        }
    }
}
