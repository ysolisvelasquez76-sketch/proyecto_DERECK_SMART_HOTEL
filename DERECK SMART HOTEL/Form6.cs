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
    public partial class FrmNuevoCliente : Form
    {
        public FrmNuevoCliente()
        {
            InitializeComponent();
            ConfigurarPlaceholder(txtDNI, "Ingrese DNI");
            ConfigurarPlaceholder(txtNombres, "Ingrese nombres");
            ConfigurarPlaceholder(txtApellidos, "Ingrese apellidos");
            ConfigurarPlaceholder(txtTelefono, "Ingrese teléfono");
            ConfigurarPlaceholder(txtCorreo, "ejemplo@gmail.com");

        }
        private void ConfigurarPlaceholder(TextBox caja, string texto)
        {
            caja.Text = texto;
            caja.ForeColor = Color.Gray;

            caja.Enter += (sender, e) =>
            {
                if (caja.Text == texto)
                {
                    caja.Text = "";
                    caja.ForeColor = Color.MidnightBlue;
                }
            };

            caja.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(caja.Text))
                {
                    caja.Text = texto;
                    caja.ForeColor = Color.Gray;
                }
            };
        }
        private void lblDNI_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmNuevoCliente_Load(object sender, EventArgs e)
        {

        }

        private void lblSubtitulo_Click(object sender, EventArgs e)
        {

        }

        private void txtDNI_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            FormMenuPrincipal menu = new FormMenuPrincipal();
            menu.Show();

            this.Hide();
        }
    }
}
