using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DERECK_SMART_HOTEL
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            dgvReservasRecientes.Rows.Clear();

            dgvReservasRecientes.Rows.Add(
                "1", "Juan Pérez", "101",
                "10/10/2026", "12/10/2026", "Confirmado");

            dgvReservasRecientes.Rows.Add(
                "2", "María López", "203",
                "10/10/2026", "11/10/2026", "Check-in");

            dgvReservasRecientes.Rows.Add(
                "3", "Carlos Rojas", "105",
                "09/10/2026", "10/10/2026", "Check-out");

            dgvReservasRecientes.Rows.Add(
                "4", "Ana Torres", "301",
                "11/10/2026", "13/10/2026", "Confirmado");

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void dgvReservasRecientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlReservasRecientes_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
      
        }
    }
}
