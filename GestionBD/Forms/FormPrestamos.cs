using GestionBD.Datos;
using GestionBD.Estructura;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionBD
{
    public partial class FormPrestamos : Form
    {
        public FormPrestamos()
        {
            InitializeComponent();
            cargarDatos();
            CargarSuscriptores();
            CargarLibros();
       
            dtpFechaDevolucion.Enabled = false;
        }

        private void cargarDatos()
        {
            dgvPrestamos.DataSource = PrestamoDAO.obtenerPrestamos();
        }


        private bool buscarEnDataGrid(string documento, int codigo)
        {
            foreach (DataGridViewRow row in dgvPrestamos.Rows)
            {
                if (row.Cells["documento"].Value != null &&
                    row.Cells["codigolibro"].Value != null)
                {
                    string documentoRow = row.Cells["documento"].Value.ToString();

                    int codigoRow = Convert.ToInt32(row.Cells["codigolibro"].Value);

                    if  (documentoRow == documento && codigoRow == codigo)
                    { 
                    row.Selected = true;
                    dgvPrestamos.FirstDisplayedScrollingRowIndex = row.Index;
                    return true;
                    }
                }
                
            }
            return false;

        }

        private void CargarSuscriptores()
        {
            var suscriptores = SuscriptorDAO.ObtenerSuscriptores();
            cbxSuscriptor.DataSource = suscriptores;
            cbxSuscriptor.DisplayMember = "nombre";
            cbxSuscriptor.ValueMember = "documento";
            cbxSuscriptor.SelectedIndex = -1;
        }

        private void CargarLibros()
        {
            var libros = LibroDAO.ObtenerLibros();
            cbxLibro.DataSource = libros;
            cbxLibro.DisplayMember = "titulo"; 
            cbxLibro.ValueMember = "codigo";
            cbxLibro.SelectedIndex = -1;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
           if (cbxSuscriptor == null || cbxLibro == null)
            {
                MessageBox.Show("Debe seleccionar un suscriptor y un libro.");
                return;
            }

           string documento = (string)cbxSuscriptor.SelectedValue;
           int codigo = (int)cbxLibro.SelectedValue;

            bool encontrado = buscarEnDataGrid(documento, codigo);

            if (!encontrado)
            {
                MessageBox.Show("El préstamo no existe en la lista.");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cbxSuscriptor.SelectedIndex == -1 || cbxLibro.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un suscriptor y un libro.");
                return;
            }

            string documento = (string)cbxSuscriptor.SelectedValue;
            int codigo = (int)cbxLibro.SelectedValue;
            DateTime fechaPrestamo = dtpFechaPrestamo.Value;

            // Si no se usa fecha de devolución:
            DateTime? fechaDevolucion = null;
            if (chkDevolucion.Checked)
                fechaDevolucion = dtpFechaDevolucion.Value;

            if (PrestamoDAO.TienePrestamoActivo(documento, codigo))
            {
                MessageBox.Show("El usuario ya realizo un prestamo de este libro");
                return;
            }

            string query = "INSERT INTO prestamos (docsuscriptor, codigolibro, fechaprestamo, fechadevolucion) VALUES (@documento, @codigo, @fechaprestamo, @fechadevolucion)";

             using (var conexion = ConexionBD.ObtenerConexion())
             {
                using (var comando = new NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@documento", documento);
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    comando.Parameters.AddWithValue("@fechaprestamo", fechaPrestamo);

                    if (fechaDevolucion.HasValue)
                        comando.Parameters.AddWithValue("@fechadevolucion", fechaDevolucion.Value);
                    else
                        comando.Parameters.AddWithValue("@fechadevolucion", DBNull.Value);

                    try
                    {
                        comando.ExecuteNonQuery();
                    }
                    catch (PostgresException ex) when (ex.SqlState == "23505")
                    {
                        MessageBox.Show("No se puede registrar el préstamo: esa fecha ya existe para el mismo libro.");
                    }
      
                    cargarDatos();
                }
             }
            

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (cbxSuscriptor.SelectedIndex == -1 || cbxLibro.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un suscriptor y un libro.");
                return;
            }

            string documento = (string)cbxSuscriptor.SelectedValue;
            int codigo = (int)cbxLibro.SelectedValue;
            DateTime fechaPrestamo = dtpFechaPrestamo.Value;

            DateTime? fechaDevolucion = null;
            if (chkDevolucion.Checked)
                fechaDevolucion = dtpFechaDevolucion.Value;

            string query = @"UPDATE prestamos 
                     SET fechaprestamo = @fechaPrestamo, 
                         fechadevolucion = @fechaDevolucion 
                     WHERE docsuscriptor = @documento 
                     AND codigolibro = @codigo;";

            using (var conexion = ConexionBD.ObtenerConexion())
            using (var comando = new NpgsqlCommand(query, conexion))
            {
                // Parámetros correctos
                comando.Parameters.AddWithValue("@documento", documento);
                comando.Parameters.AddWithValue("@codigo", codigo);

                comando.Parameters.AddWithValue("@fechaPrestamo", fechaPrestamo);

                if (fechaDevolucion.HasValue)
                    comando.Parameters.AddWithValue("@fechaDevolucion", fechaDevolucion.Value);
                else
                    comando.Parameters.AddWithValue("@fechaDevolucion", DBNull.Value);

                comando.ExecuteNonQuery();
                cargarDatos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (cbxSuscriptor.SelectedIndex == -1 || cbxLibro.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un suscriptor y un libro.");
                return;
            }

            string documento = (string)cbxSuscriptor.SelectedValue;
            int codigo = (int)cbxLibro.SelectedValue;
       
            string query = "DELETE FROM prestamos WHERE docsuscriptor = @documento AND codigolibro = @codigo";

      
            using (var conexion = ConexionBD.ObtenerConexion())
            {
          
                using (var comando = new NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@documento", documento);
                    comando.Parameters.AddWithValue("@codigo", codigo);

                    comando.ExecuteNonQuery();
                    cargarDatos();
                }
            }

        }

        private void chkDevolucion_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaDevolucion.Enabled = chkDevolucion.Checked;
        }

        private void FormPrestamos_Activated(object sender, EventArgs e)
        {
            CargarSuscriptores();
            CargarLibros();
        }
    }
}
