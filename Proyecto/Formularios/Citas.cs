using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto.Formularios
{
    public partial class Citas : Form
    {
        public Citas()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Application.OpenForms["Form1"].Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AbrirFormcita(new editarcitas());
        }
        private void AbrirFormcita (object formcita) 
        {
            if (this.Panelcitas.Controls.Count > 0)
                this.Panelcitas.Controls.RemoveAt(0);
            Form fh = formcita as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.Panelcitas.Controls.Add(fh);
            this.Panelcitas.Tag = fh;
            fh.Show();
        
        }

        private void btnprogramarcitas_Click(object sender, EventArgs e)
        {
            AbrirFormcita(new programarcitas());

        }

        private void btnlistasdecitas_Click(object sender, EventArgs e)
        {
            AbrirFormcita(new listadecitas());
        }
    }

    public class Cita
    {
        public int Id { get; set; } // Código único
        public string NombrePaciente { get; set; }
        public DateTime Fecha { get; set; }
        // Otros campos necesarios
    }
}
