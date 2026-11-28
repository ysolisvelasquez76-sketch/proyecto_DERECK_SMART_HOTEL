using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DERECK_SMART_HOTEL
{
    public partial class Form7 : Form
    {
        public Form7()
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
        private void lblCorreo_Click(object sender, EventArgs e)
        {

        }

        private void lblTelefono_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cn = Conexion.ObtenerConexion())
                {
                    cn.Open();

                    MessageBox.Show(
                        "CONEXIÓN EXITOSA CON SQL SERVER",
                        "DERECK SMART HOTEL",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }
    }
}
