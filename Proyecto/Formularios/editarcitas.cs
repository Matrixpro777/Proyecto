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
    public partial class editarcitas : Form
    {
        public editarcitas()
        {
            InitializeComponent();
        }

        private void editarcitas_Load(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtCodigo.Text);
            var cita = CitasManager.Citas.FirstOrDefault(c => c.Id == id);
            if (cita != null)
            {
                // Muestra los datos en los controles para editar
                txtNombre.Text = cita.NombrePaciente;
                dateTimePicker1.Value = cita.Fecha;
                // Otros campos
            }
            else
            {
                MessageBox.Show("No se encontró la cita.");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtCodigo.Text);
            var citaEditada = new Cita
            {
                Id = id,
                NombrePaciente = txtNombre.Text,
                Fecha = dateTimePicker1.Value
                // Otros campos
            };
            CitasManager.EditarCita(id, citaEditada);
            MessageBox.Show("Cita editada correctamente.");
        }
    }
}
