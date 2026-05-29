using MySql.Data.MySqlClient;
using PolFactur.Clases;
using System;
using System.Collections.Generic;

namespace PolFactur.BD
{
    public class ProveedorBD
    {
        public List<Proveedor> ObtenerProveedores()
        {
            List<Proveedor> listaProveedores = new List<Proveedor>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "SELECT * FROM proveedores WHERE Activo = 1";

            conexion.Open();

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Proveedor proveedor = new Proveedor();
                proveedor.IdProveedor = Convert.ToInt32(reader["IdProveedor"]);
                proveedor.NombreEmpresa = reader["NombreEmpresa"].ToString();
                proveedor.Cif = reader["Cif"].ToString();
                proveedor.Telefono = reader["Telefono"].ToString();
                proveedor.Email = reader["Email"].ToString();
                proveedor.Direccion = reader["Direccion"].ToString();
                proveedor.Ciudad = reader["Ciudad"].ToString();
                proveedor.Provincia = reader["Provincia"].ToString();
                proveedor.CodigoPostal = reader["CodigoPostal"].ToString();
                proveedor.PersonaContacto = reader["PersonaContacto"].ToString();
                proveedor.Activo = reader["Activo"].ToString() == "1";

                listaProveedores.Add(proveedor);
            }

            conexion.Close();
            return listaProveedores;
        }

        public List<Proveedor> ObtenerProveedoresInactivos()
        {
            List<Proveedor> lista = new List<Proveedor>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "SELECT * FROM proveedores WHERE Activo = 0";

            conexion.Open();

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Proveedor proveedor = new Proveedor();
                proveedor.IdProveedor = Convert.ToInt32(reader["IdProveedor"]);
                proveedor.NombreEmpresa = reader["NombreEmpresa"].ToString();
                proveedor.Cif = reader["Cif"].ToString();
                proveedor.Telefono = reader["Telefono"].ToString();
                proveedor.Email = reader["Email"].ToString();
                proveedor.Direccion = reader["Direccion"].ToString();
                proveedor.Ciudad = reader["Ciudad"].ToString();
                proveedor.Provincia = reader["Provincia"].ToString();
                proveedor.CodigoPostal = reader["CodigoPostal"].ToString();
                proveedor.PersonaContacto = reader["PersonaContacto"].ToString();
                proveedor.Activo = reader["Activo"].ToString() == "1";

                lista.Add(proveedor);
            }

            conexion.Close();
            return lista;
        }

        public void InsertarProveedor(Proveedor proveedor)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"INSERT INTO proveedores
                                (NombreEmpresa, Cif, Telefono, Email, Direccion, Ciudad, Provincia, CodigoPostal, PersonaContacto, Activo)
                                VALUES
                                (@NombreEmpresa, @Cif, @Telefono, @Email, @Direccion, @Ciudad, @Provincia, @CodigoPostal, @PersonaContacto, @Activo)";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@NombreEmpresa", proveedor.NombreEmpresa);
            comando.Parameters.AddWithValue("@Cif", proveedor.Cif);
            comando.Parameters.AddWithValue("@Telefono", proveedor.Telefono);
            comando.Parameters.AddWithValue("@Email", proveedor.Email);
            comando.Parameters.AddWithValue("@Direccion", proveedor.Direccion);
            comando.Parameters.AddWithValue("@Ciudad", proveedor.Ciudad);
            comando.Parameters.AddWithValue("@Provincia", proveedor.Provincia);
            comando.Parameters.AddWithValue("@CodigoPostal", proveedor.CodigoPostal);
            comando.Parameters.AddWithValue("@PersonaContacto", proveedor.PersonaContacto);
            comando.Parameters.AddWithValue("@Activo", true);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void ActualizarProveedor(Proveedor proveedor)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE proveedores
                                SET NombreEmpresa = @NombreEmpresa,
                                    Cif = @Cif,
                                    Telefono = @Telefono,
                                    Email = @Email,
                                    Direccion = @Direccion,
                                    Ciudad = @Ciudad,
                                    Provincia = @Provincia,
                                    CodigoPostal = @CodigoPostal,
                                    PersonaContacto = @PersonaContacto
                                WHERE IdProveedor = @IdProveedor";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@NombreEmpresa", proveedor.NombreEmpresa);
            comando.Parameters.AddWithValue("@Cif", proveedor.Cif);
            comando.Parameters.AddWithValue("@Telefono", proveedor.Telefono);
            comando.Parameters.AddWithValue("@Email", proveedor.Email);
            comando.Parameters.AddWithValue("@Direccion", proveedor.Direccion);
            comando.Parameters.AddWithValue("@Ciudad", proveedor.Ciudad);
            comando.Parameters.AddWithValue("@Provincia", proveedor.Provincia);
            comando.Parameters.AddWithValue("@CodigoPostal", proveedor.CodigoPostal);
            comando.Parameters.AddWithValue("@PersonaContacto", proveedor.PersonaContacto);
            comando.Parameters.AddWithValue("@IdProveedor", proveedor.IdProveedor);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void DesactivarProveedor(int idProveedor)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "UPDATE proveedores SET Activo = 0 WHERE IdProveedor = @IdProveedor";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProveedor", idProveedor);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void ReactivarProveedor(int idProveedor)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "UPDATE proveedores SET Activo = 1 WHERE IdProveedor = @IdProveedor";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProveedor", idProveedor);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void EliminarProveedorDefinitivo(int idProveedor)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "DELETE FROM proveedores WHERE IdProveedor = @IdProveedor";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProveedor", idProveedor);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public bool ProveedorTieneProductos(int idProveedor)
        {
            bool tieneProductos = false;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT COUNT(*) 
                                FROM productos 
                                WHERE IdProveedor = @IdProveedor";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProveedor", idProveedor);

            conexion.Open();

            int total = Convert.ToInt32(comando.ExecuteScalar());

            if (total > 0)
                tieneProductos = true;

            conexion.Close();

            return tieneProductos;
        }
    }
}