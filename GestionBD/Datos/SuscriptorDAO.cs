using GestionBD.Estructura;
using System;
using System.Data;
using System.Windows.Forms;

namespace GestionBD.Datos
{
    internal class SuscriptorDAO
    {
        public static DataTable ObtenerSuscriptores()
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM suscriptores";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    using (var adaptador = new Npgsql.NpgsqlDataAdapter(comando))
                    {
                        DataTable tablaSuscriptores = new DataTable();
                        adaptador.Fill(tablaSuscriptores);
                        return tablaSuscriptores;
                    }
                }
            }
        }

        public static void buscarSuscriptor(string documento)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM suscriptores WHERE documento = @documento";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@documento", documento);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public static void añadirSuscriptor(string documento, string nombre, string direccion)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "INSERT INTO suscriptores (documento, nombre, direccion) VALUES (@documento, @nombre, @direccion)";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@documento", documento);
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@direccion", direccion);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public static bool eliminarSuscriptor(string documento)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string queryCheck = "SELECT COUNT(*) FROM prestamos WHERE docsuscriptor = @documento";

                using (var comandoCheck = new Npgsql.NpgsqlCommand(queryCheck, conexion))
                {
                    comandoCheck.Parameters.AddWithValue("@documento", documento);
                    int count = Convert.ToInt32(comandoCheck.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("No se puede eliminar el suscriptor porque tiene préstamos asociados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                // Si no hay prestamos asociados se puede eliminar
                string query = "DELETE FROM suscriptores WHERE documento = @documento";

                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@documento", documento);
                    comando.ExecuteNonQuery();
                    
                }

                return true;
            }
        }

        public static bool existeDocumento(string documento)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT COUNT(*) FROM suscriptores WHERE documento = @documento";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@documento", documento);
                    int count = Convert.ToInt32(comando.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}