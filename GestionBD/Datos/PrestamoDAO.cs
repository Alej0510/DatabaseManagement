using GestionBD.Estructura;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.Datos
{
    internal class PrestamoDAO
    {
        public static DataTable obtenerPrestamos()
        {
            // Lógica para obtener empleados de la base de datos
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT s.nombre, p.docsuscriptor AS \"documento\", l.titulo AS \"tituloLibro\", p.codigolibro, p.fechaprestamo, p.fechadevolucion FROM prestamos p JOIN suscriptores s ON p.docsuscriptor = s.documento JOIN libros l  ON p.codigolibro = l.codigo";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    using (var adaptador = new Npgsql.NpgsqlDataAdapter(comando))
                    {
                        DataTable tablaPrestamos = new DataTable();
                        adaptador.Fill(tablaPrestamos);
                        return tablaPrestamos;
                    }
                }
            }
        } //ObtenerEmpleados

        public static DataTable generarInformes()
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT suscriptores.nombre AS Suscriptor, libros.titulo AS Libro, prestamos.fechaprestamo, prestamos.fechadevolucion \r\nFROM prestamos  \r\nJOIN suscriptores ON prestamos.docsuscriptor = suscriptores.documento  \r\nJOIN libros ON prestamos.codigolibro = libros.codigo\r\nWHERE prestamos.fechadevolucion is null;";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    using (var adaptador = new Npgsql.NpgsqlDataAdapter(comando))
                    {
                        DataTable tablaInformes = new DataTable();
                        adaptador.Fill(tablaInformes);
                        return tablaInformes;
                    }
                }
            }
        }//Fin generarInformes

        public static bool TienePrestamoActivo(string documento, int codigo)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = @"
            SELECT COUNT(*) 
            FROM prestamos 
            WHERE docsuscriptor = @documento 
              AND codigolibro = @codigo
              AND fechadevolucion IS NULL";

                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@documento", documento);
                    comando.Parameters.AddWithValue("@codigo", codigo);

                    int count = Convert.ToInt32(comando.ExecuteScalar());
                    return count > 0;
                }
            }
        }


    }
}
