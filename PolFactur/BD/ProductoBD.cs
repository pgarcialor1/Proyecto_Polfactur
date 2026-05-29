using MySql.Data.MySqlClient;
using PolFactur.Clases;
using System;
using System.Collections.Generic;

namespace PolFactur.BD
{
    public class ProductoBD
    {
        public List<Producto> ObtenerProductos()
        {
            List<Producto> listaProductos = new List<Producto>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT 
                                    p.IdProducto,
                                    p.IdProveedor,
                                    pr.NombreEmpresa AS Proveedor,
                                    p.NombreProducto,
                                    p.Descripcion,
                                    p.PrecioCompra,
                                    p.PrecioVenta,
                                    p.Stock,
                                    p.Activo
                                FROM productos p
                                INNER JOIN proveedores pr ON p.IdProveedor = pr.IdProveedor
                                WHERE p.Activo = 1";

            conexion.Open();

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Producto producto = new Producto();

                producto.IdProducto = Convert.ToInt32(reader["IdProducto"]);
                producto.IdProveedor = Convert.ToInt32(reader["IdProveedor"]);
                producto.Proveedor = reader["Proveedor"].ToString();
                producto.NombreProducto = reader["NombreProducto"].ToString();
                producto.Descripcion = reader["Descripcion"].ToString();
                producto.PrecioCompra = Convert.ToDecimal(reader["PrecioCompra"]);
                producto.PrecioVenta = Convert.ToDecimal(reader["PrecioVenta"]);
                producto.Stock = Convert.ToInt32(reader["Stock"]);
                producto.Activo = reader["Activo"].ToString() == "1";

                listaProductos.Add(producto);
            }

            conexion.Close();

            return listaProductos;
        }

        public List<Producto> ObtenerProductosInactivos()
        {
            List<Producto> lista = new List<Producto>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT 
                                    p.IdProducto,
                                    p.IdProveedor,
                                    pr.NombreEmpresa AS Proveedor,
                                    p.NombreProducto,
                                    p.Descripcion,
                                    p.PrecioCompra,
                                    p.PrecioVenta,
                                    p.Stock,
                                    p.Activo
                                FROM productos p
                                INNER JOIN proveedores pr ON p.IdProveedor = pr.IdProveedor
                                WHERE p.Activo = 0";

            conexion.Open();

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Producto producto = new Producto();

                producto.IdProducto = Convert.ToInt32(reader["IdProducto"]);
                producto.IdProveedor = Convert.ToInt32(reader["IdProveedor"]);
                producto.Proveedor = reader["Proveedor"].ToString();
                producto.NombreProducto = reader["NombreProducto"].ToString();
                producto.Descripcion = reader["Descripcion"].ToString();
                producto.PrecioCompra = Convert.ToDecimal(reader["PrecioCompra"]);
                producto.PrecioVenta = Convert.ToDecimal(reader["PrecioVenta"]);
                producto.Stock = Convert.ToInt32(reader["Stock"]);
                producto.Activo = reader["Activo"].ToString() == "1";

                lista.Add(producto);
            }

            conexion.Close();

            return lista;
        }

        public void InsertarProducto(Producto producto)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"INSERT INTO productos
                                (IdProveedor, NombreProducto, Descripcion, PrecioCompra, PrecioVenta, Stock, Activo)
                                VALUES
                                (@IdProveedor, @NombreProducto, @Descripcion, @PrecioCompra, @PrecioVenta, @Stock, @Activo)";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProveedor", producto.IdProveedor);
            comando.Parameters.AddWithValue("@NombreProducto", producto.NombreProducto);
            comando.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
            comando.Parameters.AddWithValue("@PrecioCompra", producto.PrecioCompra);
            comando.Parameters.AddWithValue("@PrecioVenta", producto.PrecioVenta);
            comando.Parameters.AddWithValue("@Stock", producto.Stock);
            comando.Parameters.AddWithValue("@Activo", producto.Activo);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void ActualizarProducto(Producto producto)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE productos
                                SET IdProveedor = @IdProveedor,
                                    NombreProducto = @NombreProducto,
                                    Descripcion = @Descripcion,
                                    PrecioCompra = @PrecioCompra,
                                    PrecioVenta = @PrecioVenta,
                                    Stock = @Stock,
                                    Activo = @Activo
                                WHERE IdProducto = @IdProducto";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProveedor", producto.IdProveedor);
            comando.Parameters.AddWithValue("@NombreProducto", producto.NombreProducto);
            comando.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
            comando.Parameters.AddWithValue("@PrecioCompra", producto.PrecioCompra);
            comando.Parameters.AddWithValue("@PrecioVenta", producto.PrecioVenta);
            comando.Parameters.AddWithValue("@Stock", producto.Stock);
            comando.Parameters.AddWithValue("@Activo", producto.Activo);
            comando.Parameters.AddWithValue("@IdProducto", producto.IdProducto);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void DesactivarProducto(int idProducto)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "UPDATE productos SET Activo = 0 WHERE IdProducto = @IdProducto";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProducto", idProducto);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void ReactivarProducto(int idProducto)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "UPDATE productos SET Activo = 1 WHERE IdProducto = @IdProducto";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProducto", idProducto);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void EliminarProductoDefinitivo(int idProducto)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "DELETE FROM productos WHERE IdProducto = @IdProducto";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProducto", idProducto);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void DescontarStock(int idProducto, int cantidad)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE productos 
                                SET Stock = Stock - @Cantidad
                                WHERE IdProducto = @IdProducto";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Cantidad", cantidad);
            comando.Parameters.AddWithValue("@IdProducto", idProducto);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void SumarStock(int idProducto, int cantidad)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE productos 
                                SET Stock = Stock + @Cantidad
                                WHERE IdProducto = @IdProducto";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Cantidad", cantidad);
            comando.Parameters.AddWithValue("@IdProducto", idProducto);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public int ObtenerStock(int idProducto)
        {
            int stock = 0;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = "SELECT Stock FROM productos WHERE IdProducto = @IdProducto";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProducto", idProducto);

            conexion.Open();

            object resultado = comando.ExecuteScalar();

            if (resultado != null)
                stock = Convert.ToInt32(resultado);

            conexion.Close();

            return stock;
        }

        public bool ProductoTieneFacturas(int idProducto)
        {
            bool tieneFacturas = false;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT COUNT(*) 
                                FROM facturas_lineas 
                                WHERE IdProducto = @IdProducto";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdProducto", idProducto);

            conexion.Open();

            int total = Convert.ToInt32(comando.ExecuteScalar());

            if (total > 0)
                tieneFacturas = true;

            conexion.Close();

            return tieneFacturas;
        }
    }
}