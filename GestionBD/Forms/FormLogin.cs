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

namespace GestionBD.Forms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {

            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT COUNT(*) FROM usuarios WHERE nombre=@usuario AND password = @password";
                using (var comando = new Npgsql.NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                    comando.Parameters.AddWithValue("@password", txtContraseña.Text);

                    int existe = Convert.ToInt32(comando.ExecuteScalar());

                    if (existe == 1)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Credenciales incorrectas");
                        txtContraseña.Clear();
                        txtUsuario.Focus();
                        txtUsuario.Select();
                    }
                }
            }
        }
    }
}
