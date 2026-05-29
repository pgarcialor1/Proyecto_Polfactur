using MySql.Data.MySqlClient;
using PolFactur.Clases;
using System;
using System.Collections.Generic;

namespace PolFactur.BD
{
    public class UsuarioBD
    {
        public Usuario ValidarUsuario(string nombreUsuario, string contrasena)
        {
            Usuario usuario = null;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT IdUsuario, NombreUsuario, PasswordHash, PasswordSalt, Rol, Activo
                                FROM usuarios
                                WHERE NombreUsuario = @NombreUsuario
                                AND Activo = 1";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

            conexion.Open();
            MySqlDataReader reader = comando.ExecuteReader();

            if (reader.Read())
            {
                string hashGuardado = reader["PasswordHash"].ToString();
                string saltGuardado = reader["PasswordSalt"].ToString();

                bool contrasenaCorrecta = Seguridad.VerificarContrasena(
                    contrasena,
                    saltGuardado,
                    hashGuardado
                );

                if (contrasenaCorrecta)
                {
                    usuario = new Usuario();
                    usuario.IdUsuario = Convert.ToInt32(reader["IdUsuario"]);
                    usuario.NombreUsuario = reader["NombreUsuario"].ToString();
                    usuario.PasswordHash = hashGuardado;
                    usuario.PasswordSalt = saltGuardado;
                    usuario.Rol = reader["Rol"].ToString();
                    usuario.Activo = Convert.ToBoolean(reader["Activo"]);
                }
            }

            conexion.Close();

            return usuario;
        }

        public List<Usuario> ObtenerUsuariosActivos()
        {
            List<Usuario> lista = new List<Usuario>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT IdUsuario, NombreUsuario, Rol, Activo
                                FROM usuarios
                                WHERE Activo = 1
                                ORDER BY NombreUsuario";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);

            conexion.Open();
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Usuario usuario = new Usuario();
                usuario.IdUsuario = Convert.ToInt32(reader["IdUsuario"]);
                usuario.NombreUsuario = reader["NombreUsuario"].ToString();
                usuario.Rol = reader["Rol"].ToString();
                usuario.Activo = Convert.ToBoolean(reader["Activo"]);

                lista.Add(usuario);
            }

            conexion.Close();

            return lista;
        }

        public List<Usuario> ObtenerUsuariosInactivos()
        {
            List<Usuario> lista = new List<Usuario>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT IdUsuario, NombreUsuario, Rol, Activo
                                FROM usuarios
                                WHERE Activo = 0
                                ORDER BY NombreUsuario";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);

            conexion.Open();
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Usuario usuario = new Usuario();
                usuario.IdUsuario = Convert.ToInt32(reader["IdUsuario"]);
                usuario.NombreUsuario = reader["NombreUsuario"].ToString();
                usuario.Rol = reader["Rol"].ToString();
                usuario.Activo = Convert.ToBoolean(reader["Activo"]);

                lista.Add(usuario);
            }

            conexion.Close();

            return lista;
        }

        public void InsertarUsuario(string nombreUsuario, string contrasena, string rol)
        {
            string salt = Seguridad.GenerarSalt();
            string hash = Seguridad.GenerarHash(contrasena, salt);

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"INSERT INTO usuarios
                                (NombreUsuario, PasswordHash, PasswordSalt, Rol, Activo)
                                VALUES
                                (@NombreUsuario, @PasswordHash, @PasswordSalt, @Rol, @Activo)";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
            comando.Parameters.AddWithValue("@PasswordHash", hash);
            comando.Parameters.AddWithValue("@PasswordSalt", salt);
            comando.Parameters.AddWithValue("@Rol", rol);
            comando.Parameters.AddWithValue("@Activo", true);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void ActualizarRolUsuario(int idUsuario, string rol)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE usuarios
                                SET Rol = @Rol
                                WHERE IdUsuario = @IdUsuario";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Rol", rol);
            comando.Parameters.AddWithValue("@IdUsuario", idUsuario);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void DesactivarUsuario(int idUsuario)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE usuarios
                                SET Activo = 0
                                WHERE IdUsuario = @IdUsuario";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdUsuario", idUsuario);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void ReactivarUsuario(int idUsuario)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE usuarios
                                SET Activo = 1
                                WHERE IdUsuario = @IdUsuario";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdUsuario", idUsuario);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void EliminarUsuarioDefinitivo(int idUsuario)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"DELETE FROM usuarios
                                WHERE IdUsuario = @IdUsuario";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdUsuario", idUsuario);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public bool ExisteNombreUsuario(string nombreUsuario, int idUsuarioExcluir)
        {
            bool existe = false;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT COUNT(*)
                                FROM usuarios
                                WHERE NombreUsuario = @NombreUsuario
                                AND IdUsuario <> @IdUsuarioExcluir";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
            comando.Parameters.AddWithValue("@IdUsuarioExcluir", idUsuarioExcluir);

            conexion.Open();

            int total = Convert.ToInt32(comando.ExecuteScalar());

            if (total > 0)
                existe = true;

            conexion.Close();

            return existe;
        }

        public int ContarAdministradoresActivos()
        {
            int total = 0;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT COUNT(*)
                                FROM usuarios
                                WHERE Rol = 'Administrador'
                                AND Activo = 1";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);

            conexion.Open();
            total = Convert.ToInt32(comando.ExecuteScalar());
            conexion.Close();

            return total;
        }
    }
}