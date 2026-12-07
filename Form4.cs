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
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void picIconoBuscar_Click(object sender, EventArgs e)
        {

        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ActualizarContador()
        {
            int total = dgvClientes.Rows
                .Cast<DataGridViewRow>()
                .Count(fila => !fila.IsNewRow);

            lblRegistros.Text = "Registros: " + total;
        }
        private void FrmClientes_Load(object sender, EventArgs e)
        {
            ActualizarContador();
        }

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            
        }
    }
}
