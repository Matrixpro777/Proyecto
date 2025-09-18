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
    public partial class programarcitas : Form
    {
        public programarcitas()
        {
            InitializeComponent();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var nuevaCita = new Cita
            {
                Id = GenerarIdUnico(),
                NombrePaciente = txtNombre.Text,
                Fecha = dateTimePicker1.Value
                // Asigna otros campos
            };
            CitasManager.AgregarCita(nuevaCita);

            MessageBox.Show($"Cita programada. Código: {nuevaCita.Id}");
        }

        private int GenerarIdUnico()
        {
            // Puedes usar el máximo Id actual + 1
            if (CitasManager.Citas.Count == 0)
                return 1;
            return CitasManager.Citas.Max(c => c.Id) + 1;
        }
    }
}
