using GestionBD.Estructura;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace GestionBD.Datos
{
    internal class LibroDAO
    {
        //Metodo para obtener todos los empleados
        public static DataTable ObtenerLibros()
        {
            // Lógica para obtener empleados de la base de datos
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM libros";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    using (var adaptador = new Npgsql.NpgsqlDataAdapter(comando))
                    {
                        DataTable tablaLibros = new DataTable();
                        adaptador.Fill(tablaLibros);
                        return tablaLibros;
                    }
                }
            }
        } 
        public static void buscarLibro(int codigo)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM libros WHERE codigo = @codigo";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    comando.ExecuteNonQuery();
                }
            }
        } 

        public static void añadirLibro(int codigo, string titulo, string autor)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "INSERT INTO libros (codigo, titulo, autor) VALUES (@codigo, @titulo, @autor)";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    comando.Parameters.AddWithValue("@titulo", titulo);
                    comando.Parameters.AddWithValue("@autor", autor);
                    comando.ExecuteNonQuery();

                }
            }
        } 

        public static bool eliminarLibro (int codigo)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string queryCheck = "SELECT COUNT(*) FROM prestamos WHERE codigolibro = @codigo";

                using (var comandoCheck = new Npgsql.NpgsqlCommand(queryCheck, conexion))
                {
                    comandoCheck.Parameters.AddWithValue("@codigo", codigo);
                    int count = Convert.ToInt32(comandoCheck.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("No se puede eliminar el libro porque tiene préstamos asociados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                // Si no hay prestamos asociados se puede eliminar
                string query = "DELETE FROM libros WHERE codigo = @codigo";

                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    comando.ExecuteNonQuery();

                }

                return true;
            }
        } 

        public static bool existeCodigo(int codigo)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT COUNT(*) FROM libros WHERE codigo = @codigo";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    int count = Convert.ToInt32(comando.ExecuteScalar());
                    return count > 0;
                }
            }
        } 
    }
}
