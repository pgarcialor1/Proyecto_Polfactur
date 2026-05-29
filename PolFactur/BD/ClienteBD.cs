using MySql.Data.MySqlClient;
using PolFactur.Clases;
using System;
using System.Collections.Generic;

namespace PolFactur.BD
{
    public class ClienteBD
    {
        public List<Cliente> ObtenerClientes()
        {
            List<Cliente> listaClientes = new List<Cliente>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "SELECT * FROM clientes WHERE Activo = 1";

            conexion.Open();

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Cliente cliente = new Cliente();
                cliente.IdCliente = Convert.ToInt32(reader["IdCliente"]);
                cliente.Nombre = reader["Nombre"].ToString();
                cliente.Apellidos = reader["Apellidos"].ToString();
                cliente.DniNif = reader["DniNif"].ToString();
                cliente.Telefono = reader["Telefono"].ToString();
                cliente.Email = reader["Email"].ToString();
                cliente.Direccion = reader["Direccion"].ToString();
                cliente.Ciudad = reader["Ciudad"].ToString();
                cliente.Provincia = reader["Provincia"].ToString();
                cliente.CodigoPostal = reader["CodigoPostal"].ToString();
                cliente.Activo = reader["Activo"].ToString() == "1";

                listaClientes.Add(cliente);
            }

            conexion.Close();

            return listaClientes;
        }

        public List<Cliente> ObtenerClientesInactivos()
        {
            List<Cliente> listaClientes = new List<Cliente>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "SELECT * FROM clientes WHERE Activo = 0";

            conexion.Open();

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Cliente cliente = new Cliente();
                cliente.IdCliente = Convert.ToInt32(reader["IdCliente"]);
                cliente.Nombre = reader["Nombre"].ToString();
                cliente.Apellidos = reader["Apellidos"].ToString();
                cliente.DniNif = reader["DniNif"].ToString();
                cliente.Telefono = reader["Telefono"].ToString();
                cliente.Email = reader["Email"].ToString();
                cliente.Direccion = reader["Direccion"].ToString();
                cliente.Ciudad = reader["Ciudad"].ToString();
                cliente.Provincia = reader["Provincia"].ToString();
                cliente.CodigoPostal = reader["CodigoPostal"].ToString();
                cliente.Activo = reader["Activo"].ToString() == "1";

                listaClientes.Add(cliente);
            }

            conexion.Close();

            return listaClientes;
        }

        public void InsertarCliente(Cliente cliente)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"INSERT INTO clientes
                                (Nombre, Apellidos, DniNif, Telefono, Email, Direccion, Ciudad, Provincia, CodigoPostal, Activo)
                                VALUES
                                (@Nombre, @Apellidos, @DniNif, @Telefono, @Email, @Direccion, @Ciudad, @Provincia, @CodigoPostal, @Activo)";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            comando.Parameters.AddWithValue("@Apellidos", cliente.Apellidos);
            comando.Parameters.AddWithValue("@DniNif", cliente.DniNif);
            comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
            comando.Parameters.AddWithValue("@Email", cliente.Email);
            comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);
            comando.Parameters.AddWithValue("@Ciudad", cliente.Ciudad);
            comando.Parameters.AddWithValue("@Provincia", cliente.Provincia);
            comando.Parameters.AddWithValue("@CodigoPostal", cliente.CodigoPostal);
            comando.Parameters.AddWithValue("@Activo", true);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void ActualizarCliente(Cliente cliente)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE clientes
                                SET Nombre = @Nombre,
                                    Apellidos = @Apellidos,
                                    DniNif = @DniNif,
                                    Telefono = @Telefono,
                                    Email = @Email,
                                    Direccion = @Direccion,
                                    Ciudad = @Ciudad,
                                    Provincia = @Provincia,
                                    CodigoPostal = @CodigoPostal
                                WHERE IdCliente = @IdCliente";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            comando.Parameters.AddWithValue("@Apellidos", cliente.Apellidos);
            comando.Parameters.AddWithValue("@DniNif", cliente.DniNif);
            comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
            comando.Parameters.AddWithValue("@Email", cliente.Email);
            comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);
            comando.Parameters.AddWithValue("@Ciudad", cliente.Ciudad);
            comando.Parameters.AddWithValue("@Provincia", cliente.Provincia);
            comando.Parameters.AddWithValue("@CodigoPostal", cliente.CodigoPostal);
            comando.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void DesactivarCliente(int idCliente)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "UPDATE clientes SET Activo = 0 WHERE IdCliente = @IdCliente";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdCliente", idCliente);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void ReactivarCliente(int idCliente)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "UPDATE clientes SET Activo = 1 WHERE IdCliente = @IdCliente";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdCliente", idCliente);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void EliminarClienteDefinitivo(int idCliente)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "DELETE FROM clientes WHERE IdCliente = @IdCliente";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdCliente", idCliente);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public bool ClienteTieneFacturas(int idCliente)
        {
            bool tieneFacturas = false;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT COUNT(*) 
                                FROM facturas 
                                WHERE IdCliente = @IdCliente";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdCliente", idCliente);

            conexion.Open();

            int total = Convert.ToInt32(comando.ExecuteScalar());

            if (total > 0)
                tieneFacturas = true;

            conexion.Close();

            return tieneFacturas;
        }
    }
}