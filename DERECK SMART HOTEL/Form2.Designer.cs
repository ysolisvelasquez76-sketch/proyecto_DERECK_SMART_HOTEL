namespace DERECK_SMART_HOTEL
{
    partial class FormMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelLateral = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblIconoAdmin = new System.Windows.Forms.Label();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnConfiguracion = new System.Windows.Forms.Button();
            this.btnInicio = new System.Windows.Forms.Button();
            this.lblAdministrador = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnHabitaciones = new System.Windows.Forms.Button();
            this.btnTipoHabitaciones = new System.Windows.Forms.Button();
            this.btnReservas = new System.Windows.Forms.Button();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.btnCheckOut = new System.Windows.Forms.Button();
            this.btnPagos = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnCaja = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.picLogoHotel = new System.Windows.Forms.PictureBox();
            this.panelLateral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoHotel)).BeginInit();
            this.SuspendLayout();
            // 
            // panelLateral
            // 
            this.panelLateral.BackColor = System.Drawing.Color.DarkBlue;
            this.panelLateral.Controls.Add(this.pictureBox2);
            this.panelLateral.Controls.Add(this.pictureBox1);
            this.panelLateral.Controls.Add(this.lblIconoAdmin);
            this.panelLateral.Controls.Add(this.btnCerrarSesion);
            this.panelLateral.Controls.Add(this.btnConfiguracion);
            this.panelLateral.Controls.Add(this.btnInicio);
            this.panelLateral.Controls.Add(this.lblAdministrador);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Location = new System.Drawing.Point(0, 0);
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Size = new System.Drawing.Size(200, 828);
            this.panelLateral.TabIndex = 0;
            this.panelLateral.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DERECK_SMART_HOTEL.Properties.Resources.Logotipo_hotelero_Dereck_en_oro_y_blanco1;
            this.pictureBox2.Location = new System.Drawing.Point(12, 518);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(159, 219);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DERECK_SMART_HOTEL.Properties.Resources.Icono_de_perfil_azul_sobre_círculo_blanco;
            this.pictureBox1.Location = new System.Drawing.Point(33, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(113, 102);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // lblIconoAdmin
            // 
            this.lblIconoAdmin.AutoSize = true;
            this.lblIconoAdmin.BackColor = System.Drawing.Color.White;
            this.lblIconoAdmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIconoAdmin.ForeColor = System.Drawing.Color.Navy;
            this.lblIconoAdmin.Location = new System.Drawing.Point(43, 38);
            this.lblIconoAdmin.Name = "lblIconoAdmin";
            this.lblIconoAdmin.Size = new System.Drawing.Size(0, 51);
            this.lblIconoAdmin.TabIndex = 6;
            this.lblIconoAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIconoAdmin.Click += new System.EventHandler(this.lblIconoAdmin_Click);
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BackColor = System.Drawing.Color.DarkBlue;
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Location = new System.Drawing.Point(5, 250);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(190, 40);
            this.btnCerrarSesion.TabIndex = 5;
            this.btnCerrarSesion.Text = "⇥  Cerrar sesión";
            this.btnCerrarSesion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // btnConfiguracion
            // 
            this.btnConfiguracion.BackColor = System.Drawing.Color.DarkBlue;
            this.btnConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfiguracion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfiguracion.ForeColor = System.Drawing.Color.White;
            this.btnConfiguracion.Location = new System.Drawing.Point(5, 205);
            this.btnConfiguracion.Name = "btnConfiguracion";
            this.btnConfiguracion.Size = new System.Drawing.Size(190, 40);
            this.btnConfiguracion.TabIndex = 4;
            this.btnConfiguracion.Text = "⚙  Configuración";
            this.btnConfiguracion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfiguracion.UseVisualStyleBackColor = false;
            this.btnConfiguracion.Click += new System.EventHandler(this.btnConfiguracion_Click);
            // 
            // btnInicio
            // 
            this.btnInicio.BackColor = System.Drawing.Color.MediumBlue;
            this.btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInicio.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInicio.ForeColor = System.Drawing.Color.White;
            this.btnInicio.Location = new System.Drawing.Point(5, 160);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.Size = new System.Drawing.Size(190, 40);
            this.btnInicio.TabIndex = 3;
            this.btnInicio.Text = "⌂  Inicio";
            this.btnInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInicio.UseVisualStyleBackColor = false;
            this.btnInicio.Click += new System.EventHandler(this.btnInicio_Click);
            // 
            // lblAdministrador
            // 
            this.lblAdministrador.BackColor = System.Drawing.Color.Transparent;
            this.lblAdministrador.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdministrador.ForeColor = System.Drawing.Color.White;
            this.lblAdministrador.Location = new System.Drawing.Point(29, 108);
            this.lblAdministrador.Name = "lblAdministrador";
            this.lblAdministrador.Size = new System.Drawing.Size(154, 30);
            this.lblAdministrador.TabIndex = 1;
            this.lblAdministrador.Text = "Administrador ";
            this.lblAdministrador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAdministrador.Click += new System.EventHandler(this.lblAdministrador_Click);
            // 
            // lblUsuario
            // 
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.ForeColor = System.Drawing.Color.White;
            this.lblUsuario.Location = new System.Drawing.Point(49, 120);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(180, 25);
            this.lblUsuario.TabIndex = 2;
            this.lblUsuario.Text = "ADMIN";
            this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUsuario.Click += new System.EventHandler(this.lblUsuario_Click);
            // 
            // btnClientes
            // 
            this.btnClientes.BackColor = System.Drawing.Color.LightBlue;
            this.btnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClientes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClientes.ForeColor = System.Drawing.Color.Navy;
            this.btnClientes.Location = new System.Drawing.Point(340, 312);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(285, 105);
            this.btnClientes.TabIndex = 3;
            this.btnClientes.Text = "👥\r\nCLIENTES";
            this.btnClientes.UseVisualStyleBackColor = false;
            // 
            // btnHabitaciones
            // 
            this.btnHabitaciones.BackColor = System.Drawing.Color.PaleGreen;
            this.btnHabitaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHabitaciones.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHabitaciones.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnHabitaciones.Location = new System.Drawing.Point(732, 312);
            this.btnHabitaciones.Name = "btnHabitaciones";
            this.btnHabitaciones.Size = new System.Drawing.Size(285, 105);
            this.btnHabitaciones.TabIndex = 4;
            this.btnHabitaciones.Text = "🛏\r\n HABITACIONES";
            this.btnHabitaciones.UseVisualStyleBackColor = false;
            // 
            // btnTipoHabitaciones
            // 
            this.btnTipoHabitaciones.BackColor = System.Drawing.Color.LemonChiffon;
            this.btnTipoHabitaciones.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTipoHabitaciones.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnTipoHabitaciones.Location = new System.Drawing.Point(1114, 312);
            this.btnTipoHabitaciones.Name = "btnTipoHabitaciones";
            this.btnTipoHabitaciones.Size = new System.Drawing.Size(285, 105);
            this.btnTipoHabitaciones.TabIndex = 5;
            this.btnTipoHabitaciones.Text = "🏠 \r\nTIPO DE HABITACIONES";
            this.btnTipoHabitaciones.UseVisualStyleBackColor = false;
            this.btnTipoHabitaciones.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnReservas
            // 
            this.btnReservas.BackColor = System.Drawing.Color.MistyRose;
            this.btnReservas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReservas.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReservas.ForeColor = System.Drawing.Color.Firebrick;
            this.btnReservas.Location = new System.Drawing.Point(340, 465);
            this.btnReservas.Name = "btnReservas";
            this.btnReservas.Size = new System.Drawing.Size(285, 105);
            this.btnReservas.TabIndex = 6;
            this.btnReservas.Text = "🗓\r\n RESERVAS";
            this.btnReservas.UseVisualStyleBackColor = false;
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnCheckIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckIn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckIn.ForeColor = System.Drawing.Color.Teal;
            this.btnCheckIn.Location = new System.Drawing.Point(732, 465);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(285, 105);
            this.btnCheckIn.TabIndex = 7;
            this.btnCheckIn.Text = "🚪 \r\nCHECK-IN";
            this.btnCheckIn.UseVisualStyleBackColor = false;
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.BackColor = System.Drawing.Color.Lavender;
            this.btnCheckOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckOut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckOut.ForeColor = System.Drawing.Color.BlueViolet;
            this.btnCheckOut.Location = new System.Drawing.Point(1114, 448);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Size = new System.Drawing.Size(285, 105);
            this.btnCheckOut.TabIndex = 8;
            this.btnCheckOut.Text = "🚪 \r\nCHECK-OUT";
            this.btnCheckOut.UseVisualStyleBackColor = false;
            this.btnCheckOut.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnPagos
            // 
            this.btnPagos.BackColor = System.Drawing.Color.PapayaWhip;
            this.btnPagos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPagos.Location = new System.Drawing.Point(340, 637);
            this.btnPagos.Name = "btnPagos";
            this.btnPagos.Size = new System.Drawing.Size(190, 100);
            this.btnPagos.TabIndex = 9;
            this.btnPagos.Text = "💰 \r\nPAGOS";
            this.btnPagos.UseVisualStyleBackColor = false;
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.BackColor = System.Drawing.Color.LightCyan;
            this.btnUsuarios.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsuarios.ForeColor = System.Drawing.Color.Teal;
            this.btnUsuarios.Location = new System.Drawing.Point(624, 637);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(190, 100);
            this.btnUsuarios.TabIndex = 10;
            this.btnUsuarios.Text = "👤 \r\nUSUARIOS";
            this.btnUsuarios.UseVisualStyleBackColor = false;
            // 
            // btnCaja
            // 
            this.btnCaja.BackColor = System.Drawing.Color.MistyRose;
            this.btnCaja.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCaja.ForeColor = System.Drawing.Color.Firebrick;
            this.btnCaja.Location = new System.Drawing.Point(920, 637);
            this.btnCaja.Name = "btnCaja";
            this.btnCaja.Size = new System.Drawing.Size(190, 100);
            this.btnCaja.TabIndex = 11;
            this.btnCaja.Text = "🧾 \r\nCAJA";
            this.btnCaja.UseVisualStyleBackColor = false;
            // 
            // btnReportes
            // 
            this.btnReportes.BackColor = System.Drawing.Color.Gainsboro;
            this.btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReportes.ForeColor = System.Drawing.Color.SlateBlue;
            this.btnReportes.Location = new System.Drawing.Point(1209, 637);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(190, 100);
            this.btnReportes.TabIndex = 12;
            this.btnReportes.Text = "📊 \r\nREPORTES";
            this.btnReportes.UseVisualStyleBackColor = false;
            // 
            // picLogoHotel
            // 
            this.picLogoHotel.BackColor = System.Drawing.Color.White;
            this.picLogoHotel.Image = global::DERECK_SMART_HOTEL.Properties.Resources.wide_clean_banner_style_hotel_menu_header_image_o;
            this.picLogoHotel.Location = new System.Drawing.Point(200, 0);
            this.picLogoHotel.Name = "picLogoHotel";
            this.picLogoHotel.Size = new System.Drawing.Size(1257, 306);
            this.picLogoHotel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoHotel.TabIndex = 1;
            this.picLogoHotel.TabStop = false;
            this.picLogoHotel.UseWaitCursor = true;
            this.picLogoHotel.Click += new System.EventHandler(this.picLogoHotel_Click);
            // 
            // FormMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1457, 828);
            this.Controls.Add(this.btnReportes);
            this.Controls.Add(this.btnCaja);
            this.Controls.Add(this.btnUsuarios);
            this.Controls.Add(this.btnPagos);
            this.Controls.Add(this.btnCheckOut);
            this.Controls.Add(this.btnCheckIn);
            this.Controls.Add(this.btnReservas);
            this.Controls.Add(this.btnTipoHabitaciones);
            this.Controls.Add(this.btnHabitaciones);
            this.Controls.Add(this.btnClientes);
            this.Controls.Add(this.picLogoHotel);
            this.Controls.Add(this.panelLateral);
            this.Controls.Add(this.lblUsuario);
            this.Location = new System.Drawing.Point(820, 435);
            this.Name = "FormMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DERECK SMART HOTEL | Menu Principal";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormMenuPrincipal_Load);
            this.panelLateral.ResumeLayout(false);
            this.panelLateral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoHotel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.Label lblAdministrador;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnConfiguracion;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.PictureBox picLogoHotel;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnHabitaciones;
        private System.Windows.Forms.Button btnTipoHabitaciones;
        private System.Windows.Forms.Button btnReservas;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.Button btnPagos;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnCaja;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Label lblIconoAdmin;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}