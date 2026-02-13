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
    public partial class panelMenu : Form
    {
        public panelMenu()
        {
            InitializeComponent();
        }

        private void cbxMenu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void librosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Verificar si el formulario ya está abierto para evitar abrirlo varias veces
            Form form = this.MdiChildren.FirstOrDefault(f => f is FormLibros);

            if (form == null)
            { 
                FormLibros libros = new FormLibros();

                libros.MdiParent = this;
                libros.WindowState = FormWindowState.Maximized;
                libros.Show();

            }

            else
            {
                // Si ya esta abierto, llevarlo al frente
                form.Activate();
            }
        }

        private void suscriptoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Verificar si el formulario ya está abierto para evitar abrirlo varias veces
            Form form = this.MdiChildren.FirstOrDefault(f => f is FormSuscriptores);

            if (form == null)
            {
                FormSuscriptores suscriptores = new FormSuscriptores();

                suscriptores.MdiParent = this;
                suscriptores.WindowState = FormWindowState.Maximized;
                suscriptores.Show();

            }

            else
            {
                // Si ya esta abierto, llevarlo al frente
                form.Activate();
            }
        }

        private void préstamosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = this.MdiChildren.FirstOrDefault(f => f is FormPrestamos);

            if (form == null)
            {
                FormPrestamos prestamos = new FormPrestamos();

                prestamos.MdiParent = this;
                prestamos.WindowState = FormWindowState.Maximized;
                prestamos.Show();
            }
            else
            {
                // Si ya esta abierto, llevarlo al frente
                form.Activate();
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = this.MdiChildren.FirstOrDefault(f => f is FormInformes);

            if (form == null)
            {
                FormInformes informes = new FormInformes();

                informes.MdiParent = this;
                informes.WindowState = FormWindowState.Maximized;
                informes.Show();
            }
            else
            {
                // Si ya esta abierto, llevarlo al frente
                form.Activate();
            }
        }
    }
}
