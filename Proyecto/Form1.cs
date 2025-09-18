using Proyecto.Formularios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Citas f2 = new Citas();
            f2.Show();
            this.Hide(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Pacientes f2 = new Pacientes();
            f2.Show();
            this.Hide(); 
        }
    }
}
