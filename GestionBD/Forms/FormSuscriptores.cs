using GestionBD.Datos;
using GestionBD.Estructura;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace GestionBD
{
    public partial class FormSuscriptores : Form
    {
        public FormSuscriptores()
        {
            InitializeComponent();
            cargarDatos();
        }

        private void cargarDatos()
        {
            dgvSuscriptores.DataSource = SuscriptorDAO.ObtenerSuscriptores();
        }

        private bool buscarEnDataGrid(string documento)
        {
            foreach (DataGridViewRow row in dgvSuscriptores.Rows)
            {
                if (row.Cells["documento"].Value != null &&
                    row.Cells["documento"].Value.ToString() == documento)
                {
                    row.Selected = true;
                    dgvSuscriptores.FirstDisplayedScrollingRowIndex = row.Index;
                    return true;
                }
            }
            return false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string documento = txtDocumento.Text.Trim();

            if (documento == "")
            {
                MessageBox.Show("Por favor ingrese un documento válido.");
                return;
            }

            bool encontrado = buscarEnDataGrid(documento);

            if (!encontrado)
                MessageBox.Show("El documento no existe en la lista.");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string documento = txtDocumento.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            if (documento == "" || nombre == "" || direccion == "")
            {
                MessageBox.Show("Por favor complete todos los campos.");
                return;
            }

            if (SuscriptorDAO.existeDocumento(documento))
            {
                MessageBox.Show("El documento ya existe, ingrese uno diferente.");
                return;
            }

            SuscriptorDAO.añadirSuscriptor(documento, nombre, direccion);
            cargarDatos();

            txtDocumento.Clear();
            txtNombre.Clear();
            txtDireccion.Clear();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            string documento = txtDocumento.Text.Trim();

            if (documento == "")
            {
                MessageBox.Show("Por favor ingrese un documento válido.");
                return;
            }

            using (var conexion = ConexionBD.ObtenerConexion())
            {
                List<string> camposActualizar = new List<string>();
                var comando = new Npgsql.NpgsqlCommand();
                comando.Connection = conexion;

                if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    camposActualizar.Add("nombre = @nombre");
                    comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                }

                if (!string.IsNullOrWhiteSpace(txtDireccion.Text))
                {
                    camposActualizar.Add("direccion = @direccion");
                    comando.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                }

                if (camposActualizar.Count == 0)
                {
                    MessageBox.Show("Por favor ingrese al menos un campo para actualizar.");
                    return;
                }

                string query = $"UPDATE suscriptores SET {string.Join(", ", camposActualizar)} WHERE documento = @documento";

                comando.CommandText = query;
                comando.Parameters.AddWithValue("@documento", documento);

                comando.ExecuteNonQuery();
            }

            cargarDatos();

            txtDocumento.Clear();
            txtNombre.Clear();
            txtDireccion.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string documento = txtDocumento.Text.Trim();

            if (documento == "")
            {
                MessageBox.Show("Por favor ingrese un documento válido.");
                return;
            }

            bool eliminado = SuscriptorDAO.eliminarSuscriptor(documento);

            if (!eliminado)
            {
                return;
            }

            cargarDatos();

            txtDocumento.Clear();
            txtNombre.Clear();
            txtDireccion.Clear();
        }

        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permitir números (aunque sea string)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;

        }

    }
}