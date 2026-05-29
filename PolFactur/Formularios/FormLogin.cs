using System;
using System.IO;
using System.Windows.Forms;
using PolFactur.BD;
using PolFactur.Clases;

namespace PolFactur.Formularios
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);
            CargarLogo();
        }

        private void CargarLogo()
        {
            try
            {
                string rutaLogo = Path.Combine(Application.StartupPath, "Recursos", "logo_polfactur.png");

                if (File.Exists(rutaLogo))
                {
                    picLogo.ImageLocation = rutaLogo;
                    picLogo.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    picLogo.Visible = false;
                }
            }
            catch
            {
                picLogo.Visible = false;
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string nombreUsuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (nombreUsuario == "")
            {
                MessageBox.Show("Introduce el usuario.");
                txtUsuario.Focus();
                return;
            }

            if (contrasena == "")
            {
                MessageBox.Show("Introduce la contraseña.");
                txtContrasena.Focus();
                return;
            }

            try
            {
                UsuarioBD usuarioBD = new UsuarioBD();
                Usuario usuario = usuarioBD.ValidarUsuario(nombreUsuario, contrasena);

                if (usuario != null)
                {
                    this.Hide();

                    FormPrincipal formPrincipal = new FormPrincipal(usuario.NombreUsuario, usuario.Rol);
                    DialogResult resultado = formPrincipal.ShowDialog();

                    if (resultado == DialogResult.Retry)
                    {
                        txtUsuario.Clear();
                        txtContrasena.Clear();
                        txtUsuario.Focus();

                        this.Show();
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido iniciar sesión.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}