using GestionBD.Datos;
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
    public partial class FormInformes : Form
    {
        public FormInformes()
        {
            InitializeComponent();
            cargarDatos();
        }

        private void cargarDatos()
        {
            dgvInformes.DataSource = PrestamoDAO.generarInformes();  
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormInformes_Activated(object sender, EventArgs e)
        {
            cargarDatos();
        }
    }
}
