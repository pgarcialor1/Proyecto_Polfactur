using PolFactur.BD;
using PolFactur.Clases;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PolFactur.Formularios
{
    public partial class FormUsuarios : Form
    {
        private List<Usuario> listaUsuariosActual = new List<Usuario>();
        private string usuarioActual = "";
        private string rolActual = "Usuario";

        public FormUsuarios(string usuario, string rol)
        {
            InitializeComponent();
            usuarioActual = usuario;
            rolActual = rol;
        }

        private void FormUsuarios_Load(object sender, EventArgs e)
        {
            IconoApp.AplicarIcono(this);

            cmbRol.Items.Clear();
            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Usuario");
            cmbRol.SelectedIndex = 1;

            CargarUsuarios();
            ActualizarBotones();
        }

        private void CargarUsuarios()
        {
            UsuarioBD usuarioBD = new UsuarioBD();

            if (chkMostrarInactivos.Checked)
                listaUsuariosActual = usuarioBD.ObtenerUsuariosInactivos();
            else
                listaUsuariosActual = usuarioBD.ObtenerUsuariosActivos();

            AplicarFiltro();
            ActualizarBotones();
        }

        private void AplicarFiltro()
        {
            string textoBusqueda = NormalizarTexto(txtBuscar.Text);

            List<Usuario> listaFiltrada;

            if (textoBusqueda == "")
            {
                listaFiltrada = listaUsuariosActual;
            }
            else
            {
                listaFiltrada = listaUsuariosActual
                    .Where(u =>
                        NormalizarTexto(u.NombreUsuario).Contains(textoBusqueda) ||
                        NormalizarTexto(u.Rol).Contains(textoBusqueda)
                    )
                    .ToList();
            }

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = listaFiltrada;

            FormatearTablaUsuarios();
        }

        private void FormatearTablaUsuarios()
        {
            if (dgvUsuarios.Columns["IdUsuario"] != null)
                dgvUsuarios.Columns["IdUsuario"].Visible = false;

            if (dgvUsuarios.Columns["PasswordHash"] != null)
                dgvUsuarios.Columns["PasswordHash"].Visible = false;

            if (dgvUsuarios.Columns["PasswordSalt"] != null)
                dgvUsuarios.Columns["PasswordSalt"].Visible = false;

            if (dgvUsuarios.Columns["NombreUsuario"] != null)
                dgvUsuarios.Columns["NombreUsuario"].HeaderText = "Usuario";

            if (dgvUsuarios.Columns["Rol"] != null)
                dgvUsuarios.Columns["Rol"].HeaderText = "Rol";

            if (dgvUsuarios.Columns["Activo"] != null)
                dgvUsuarios.Columns["Activo"].Visible = false;

            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.AllowUserToAddRows = false;
        }

        private void ActualizarBotones()
        {
            bool mostrandoInactivos = chkMostrarInactivos.Checked;
            bool esAdministrador = rolActual == "Administrador";

            btnCrear.Enabled = esAdministrador && !mostrandoInactivos;
            btnActualizarRol.Enabled = esAdministrador && !mostrandoInactivos;

            if (mostrandoInactivos)
            {
                btnDesactivarEliminar.Text = "Eliminar";
                btnDesactivarEliminar.Enabled = esAdministrador;
                btnReactivar.Enabled = esAdministrador;
            }
            else
            {
                btnDesactivarEliminar.Text = "Desactivar";
                btnDesactivarEliminar.Enabled = esAdministrador;
                btnReactivar.Enabled = false;
            }

            AplicarEstiloBotonPrincipal(btnCrear);
            AplicarEstiloBotonPrincipal(btnActualizarRol);
            AplicarEstiloBotonSecundario(btnReactivar);
            AplicarEstiloBotonPeligro(btnDesactivarEliminar);
            AplicarEstiloBotonSecundario(btnLimpiarCampos);
        }

        private void AplicarEstiloBotonDeshabilitado(Button boton)
        {
            boton.BackColor = Color.Gainsboro;
            boton.ForeColor = Color.Gray;
            boton.FlatAppearance.BorderColor = Color.Silver;
        }

        private void AplicarEstiloBotonPrincipal(Button boton)
        {
            if (!boton.Enabled)
            {
                AplicarEstiloBotonDeshabilitado(boton);
                return;
            }

            boton.BackColor = Color.FromArgb(1, 151, 254);
            boton.ForeColor = Color.White;
            boton.FlatAppearance.BorderSize = 0;
        }

        private void AplicarEstiloBotonSecundario(Button boton)
        {
            if (!boton.Enabled)
            {
                AplicarEstiloBotonDeshabilitado(boton);
                return;
            }

            boton.BackColor = Color.White;
            boton.ForeColor = Color.FromArgb(1, 151, 254);
            boton.FlatAppearance.BorderColor = Color.FromArgb(1, 151, 254);
        }

        private void AplicarEstiloBotonPeligro(Button boton)
        {
            if (!boton.Enabled)
            {
                AplicarEstiloBotonDeshabilitado(boton);
                return;
            }

            boton.BackColor = Color.White;
            boton.ForeColor = Color.FromArgb(160, 60, 60);
            boton.FlatAppearance.BorderColor = Color.FromArgb(160, 60, 60);
        }

        private Usuario ObtenerUsuarioSeleccionado()
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un usuario.");
                return null;
            }

            return dgvUsuarios.CurrentRow.DataBoundItem as Usuario;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (rolActual != "Administrador")
            {
                MessageBox.Show("No tienes permisos para crear usuarios.");
                return;
            }

            string nombre = txtNombreUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Introduce el nombre de usuario.");
                txtNombreUsuario.Focus();
                return;
            }

            if (contrasena == "")
            {
                MessageBox.Show("Introduce una contraseña.");
                txtContrasena.Focus();
                return;
            }

            if (contrasena.Length < 4)
            {
                MessageBox.Show("La contraseña debe tener al menos 4 caracteres.");
                txtContrasena.Focus();
                return;
            }

            if (cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un rol.");
                cmbRol.Focus();
                return;
            }

            try
            {
                UsuarioBD usuarioBD = new UsuarioBD();

                if (usuarioBD.ExisteNombreUsuario(nombre, 0))
                {
                    MessageBox.Show("Ya existe un usuario con ese nombre.");
                    return;
                }

                usuarioBD.InsertarUsuario(nombre, contrasena, cmbRol.SelectedItem.ToString());

                MessageBox.Show("Usuario creado correctamente.");

                LimpiarCampos();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido crear el usuario.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnActualizarRol_Click(object sender, EventArgs e)
        {
            if (rolActual != "Administrador")
            {
                MessageBox.Show("No tienes permisos para actualizar roles.");
                return;
            }

            Usuario usuarioSeleccionado = ObtenerUsuarioSeleccionado();

            if (usuarioSeleccionado == null)
                return;

            if (cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un rol.");
                return;
            }

            string nuevoRol = cmbRol.SelectedItem.ToString();

            try
            {
                UsuarioBD usuarioBD = new UsuarioBD();

                if (usuarioSeleccionado.Rol == "Administrador" &&
                    nuevoRol == "Usuario" &&
                    usuarioBD.ContarAdministradoresActivos() <= 1)
                {
                    MessageBox.Show("No se puede cambiar el rol del último administrador activo.");
                    return;
                }

                usuarioBD.ActualizarRolUsuario(usuarioSeleccionado.IdUsuario, nuevoRol);

                MessageBox.Show("Rol actualizado correctamente.");
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido actualizar el rol.\n\nDetalle: " + ex.Message);
            }
        }

        private void btnDesactivarEliminar_Click(object sender, EventArgs e)
        {
            if (rolActual != "Administrador")
            {
                MessageBox.Show("No tienes permisos para realizar esta acción.");
                return;
            }

            if (chkMostrarInactivos.Checked)
                EliminarUsuarioDefinitivamente();
            else
                DesactivarUsuario();
        }

        private void DesactivarUsuario()
        {
            Usuario usuarioSeleccionado = ObtenerUsuarioSeleccionado();

            if (usuarioSeleccionado == null)
                return;

            if (usuarioSeleccionado.NombreUsuario == usuarioActual)
            {
                MessageBox.Show("No puedes desactivar el usuario con el que has iniciado sesión.");
                return;
            }

            try
            {
                UsuarioBD usuarioBD = new UsuarioBD();

                if (usuarioSeleccionado.Rol == "Administrador" &&
                    usuarioBD.ContarAdministradoresActivos() <= 1)
                {
                    MessageBox.Show("No se puede desactivar el último administrador activo.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Seguro que quieres desactivar este usuario?\n\n" +
                    "No se borrará de la base de datos, solo quedará inactivo.",
                    "Confirmar desactivación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    usuarioBD.DesactivarUsuario(usuarioSeleccionado.IdUsuario);

                    MessageBox.Show("Usuario desactivado correctamente.");
                    CargarUsuarios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido desactivar el usuario.\n\nDetalle: " + ex.Message);
            }
        }

        private void EliminarUsuarioDefinitivamente()
        {
            Usuario usuarioSeleccionado = ObtenerUsuarioSeleccionado();

            if (usuarioSeleccionado == null)
                return;

            if (usuarioSeleccionado.NombreUsuario == usuarioActual)
            {
                MessageBox.Show("No puedes eliminar definitivamente el usuario con el que has iniciado sesión.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres eliminar definitivamente este usuario?\n\n" +
                "Esta acción borrará el registro de la base de datos y no se podrá deshacer.",
                "Confirmar eliminación definitiva",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    UsuarioBD usuarioBD = new UsuarioBD();
                    usuarioBD.EliminarUsuarioDefinitivo(usuarioSeleccionado.IdUsuario);

                    MessageBox.Show("Usuario eliminado definitivamente.");
                    CargarUsuarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se ha podido eliminar definitivamente el usuario.\n\nDetalle: " + ex.Message);
                }
            }
        }

        private void btnReactivar_Click(object sender, EventArgs e)
        {
            if (rolActual != "Administrador")
            {
                MessageBox.Show("No tienes permisos para reactivar usuarios.");
                return;
            }

            Usuario usuarioSeleccionado = ObtenerUsuarioSeleccionado();

            if (usuarioSeleccionado == null)
                return;

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres reactivar este usuario?",
                "Confirmar reactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    UsuarioBD usuarioBD = new UsuarioBD();
                    usuarioBD.ReactivarUsuario(usuarioSeleccionado.IdUsuario);

                    MessageBox.Show("Usuario reactivado correctamente.");
                    CargarUsuarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se ha podido reactivar el usuario.\n\nDetalle: " + ex.Message);
                }
            }
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            Usuario usuarioSeleccionado = dgvUsuarios.CurrentRow?.DataBoundItem as Usuario;

            if (usuarioSeleccionado != null)
            {
                txtNombreUsuario.Text = usuarioSeleccionado.NombreUsuario;
                txtContrasena.Text = "";

                if (cmbRol.Items.Contains(usuarioSeleccionado.Rol))
                    cmbRol.SelectedItem = usuarioSeleccionado.Rol;
            }

            ActualizarBotones();
        }

        private void chkMostrarInactivos_CheckedChanged(object sender, EventArgs e)
        {
            LimpiarCampos();
            CargarUsuarios();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            AplicarFiltro();
        }

        private void btnLimpiarCampos_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombreUsuario.Text = "";
            txtContrasena.Text = "";

            if (cmbRol.Items.Count > 0)
                cmbRol.SelectedIndex = 1;

            dgvUsuarios.ClearSelection();
        }

        private string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return "";

            texto = texto.ToLower().Trim();

            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();

            foreach (char c in textoNormalizado)
            {
                UnicodeCategory categoria = CharUnicodeInfo.GetUnicodeCategory(c);

                if (categoria != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}