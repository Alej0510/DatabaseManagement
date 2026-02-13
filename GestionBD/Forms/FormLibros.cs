using GestionBD.Datos;
using GestionBD.Estructura;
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
    public partial class FormLibros : Form
    {
        public FormLibros()
        {
            InitializeComponent();
            cargarDatos();
        }

        private void cargarDatos()
        {
           dgvLibros.DataSource = LibroDAO.ObtenerLibros();
        }

        private bool buscarEnDataGrid (int codigo)
        {
            foreach (DataGridViewRow row in dgvLibros.Rows)
            {
                if (row.Cells["codigo"].Value != null && (int)row.Cells["codigo"].Value == codigo)
                {
                    row.Selected = true;
                    dgvLibros.FirstDisplayedScrollingRowIndex = row.Index;
                    return true;
                }
            }

            return false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCodigo.Text, out int codigo))
            {
                bool encontrado = buscarEnDataGrid(codigo);
                if (!encontrado)
                {
                    MessageBox.Show("El código no existe en la lista.");
                }
            }
            else
            {
                MessageBox.Show("Por favor ingrese un código válido.");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCodigo.Text, out int codigo))
            {
                MessageBox.Show("Por favor ingrese un codigo valido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("Por favor ingrese datos válidos para todos los campos.");
                return;
            }

            if (LibroDAO.existeCodigo(codigo))
            {
                MessageBox.Show("El código ya existe, ingrese uno diferente");
                return;
            }
            else
            {
                LibroDAO.añadirLibro(codigo, txtTitulo.Text, txtAutor.Text);
                cargarDatos();
                txtCodigo.Clear();
                txtAutor.Clear();
                txtTitulo.Clear();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCodigo.Text, out int codigo))
            {
                MessageBox.Show("Por favor ingrese un código válido.");
                return;
            }

            using (var conexion = ConexionBD.ObtenerConexion())
            {
                List<string> camposActualizar = new List<string>();

                var comando = new Npgsql.NpgsqlCommand();

                comando.Connection = conexion;

                if (!string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    camposActualizar.Add("titulo = @titulo");
                    comando.Parameters.AddWithValue("@titulo", txtTitulo.Text);
                }

                if (!string.IsNullOrWhiteSpace(txtAutor.Text))
                {
                    camposActualizar.Add("autor = @autor");
                    comando.Parameters.AddWithValue("@autor", txtAutor.Text);
                }

                if (camposActualizar.Count == 0)
                {
                    MessageBox.Show("Por favor ingrese al menos un campo para actualizar.");
                    return;
                }

                string query = $"UPDATE libros SET {string.Join(", ", camposActualizar)} WHERE codigo = @codigo";

                comando.CommandText = query;
                comando.Parameters.AddWithValue("@codigo", codigo);

                comando.ExecuteNonQuery();

                cargarDatos();

                txtCodigo.Clear();
                txtAutor.Clear();
                txtTitulo.Clear();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCodigo.Text, out int codigo))
            {

                bool eliminado = LibroDAO.eliminarLibro(codigo);

                if (!eliminado)
                {
                    return;
                }

                LibroDAO.eliminarLibro(codigo);
                cargarDatos();

                txtCodigo.Clear();
                txtAutor.Clear();
                txtTitulo.Clear();
            }
            else
            {
                MessageBox.Show("Por favor ingrese un codigo validoc.");
                return;
            }
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTitulo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtAutor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
