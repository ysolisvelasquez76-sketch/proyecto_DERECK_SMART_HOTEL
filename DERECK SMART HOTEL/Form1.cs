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
    public partial class Frmlogin : Form
    {
        public Frmlogin()
        {
            InitializeComponent();
            txtUsuario.Text = "Ingrese su usuario";
            txtUsuario.ForeColor = Color.Gray;

            txtUsuario.Enter += (s, e) =>
            {
                if (txtUsuario.Text == "Ingrese su usuario")
                {
                    txtUsuario.Text = "";
                    txtUsuario.ForeColor = Color.Black;
                }
            };

            txtUsuario.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    txtUsuario.Text = "Ingrese su usuario";
                    txtUsuario.ForeColor = Color.Gray;
                }
            };


            txtContrasena.UseSystemPasswordChar = false;
            txtContrasena.Text = "Ingrese su contraseña";
            txtContrasena.ForeColor = Color.Gray;

            txtContrasena.Enter += (s, e) =>
            {
                if (txtContrasena.Text == "Ingrese su contraseña")
                {
                    txtContrasena.Text = "";
                    txtContrasena.ForeColor = Color.Black;
                    txtContrasena.UseSystemPasswordChar = true;
                }
            };

            txtContrasena.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtContrasena.Text))
                {
                    txtContrasena.UseSystemPasswordChar = false;
                    txtContrasena.Text = "Ingrese su contraseña";
                    txtContrasena.ForeColor = Color.Gray;
                }
            };

        }

        private void picFondo_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblContrasena_Click(object sender, EventArgs e)
        {


        }

        private void piclogo_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string rol = cmbRol.Text.Trim();
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            // Validar que se hayan completado los campos
            if (string.IsNullOrWhiteSpace(rol) ||
                string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show(
                    "Seleccione un rol e ingrese su usuario y contraseña.",
                    "DERECK SMART HOTEL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validar las credenciales de prueba
            if (usuario == "admin" && contrasena == "Hotel123")
            {
                MessageBox.Show(
                    "¡Bienvenido a DERECK SMART HOTEL!",
                    "Inicio de sesión exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Abrir el menú principal
                FormMenuPrincipal menu = new FormMenuPrincipal();
                menu.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Usuario o contraseña incorrectos.",
                    "Error de inicio de sesión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnMostrarContraseña_Click(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar = 
            !txtContrasena.UseSystemPasswordChar;
        }

        private void Frmlogin_Load(object sender, EventArgs e)
        {
            cmbRol.Items.Clear();

            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Recepcionista");
            cmbRol.Items.Add("Cajero");
            cmbRol.Items.Add("Usuario");

            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.ForeColor = Color.Navy;
            cmbRol.BackColor = Color.White;

        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void txtContrasena_TextChanged(object sender, EventArgs e)
        {

        }  
        
    }
}
