using MySql.Data.MySqlClient;
using PolFactur.Clases;
using System;
using System.Collections.Generic;
using System.Data;

namespace PolFactur.BD
{
    public class FacturaBD
    {
        public int InsertarFactura(Factura factura)
        {
            int idFactura = 0;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            decimal total = factura.Total;
            decimal baseImponible = Math.Round(total / 1.21m, 2);
            decimal iva = Math.Round(total - baseImponible, 2);

            string consulta = @"INSERT INTO facturas 
                (NumeroFactura, IdCliente, FechaFactura, BaseImponible, Iva, Total, Observaciones, Estado)
                VALUES
                (@NumeroFactura, @IdCliente, @FechaFactura, @BaseImponible, @Iva, @Total, @Observaciones, @Estado);
                SELECT LAST_INSERT_ID();";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@NumeroFactura", factura.NumeroFactura);
            comando.Parameters.AddWithValue("@IdCliente", factura.IdCliente);
            comando.Parameters.AddWithValue("@FechaFactura", factura.Fecha);
            comando.Parameters.AddWithValue("@BaseImponible", baseImponible);
            comando.Parameters.AddWithValue("@Iva", iva);
            comando.Parameters.AddWithValue("@Total", total);
            comando.Parameters.AddWithValue("@Observaciones", "");
            comando.Parameters.AddWithValue("@Estado", "Emitida");

            conexion.Open();
            idFactura = Convert.ToInt32(comando.ExecuteScalar());
            conexion.Close();

            return idFactura;
        }

        public void InsertarLinea(FacturaLinea linea)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"INSERT INTO facturas_lineas
                        (IdFactura, IdProducto, Cantidad, PrecioUnitario, IvaPorcentaje, Subtotal)
                        VALUES 
                        (@IdFactura, @IdProducto, @Cantidad, @PrecioUnitario, @IvaPorcentaje, @Subtotal)";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@IdFactura", linea.IdFactura);
            comando.Parameters.AddWithValue("@IdProducto", linea.IdProducto);
            comando.Parameters.AddWithValue("@Cantidad", linea.Cantidad);
            comando.Parameters.AddWithValue("@PrecioUnitario", linea.Precio);
            comando.Parameters.AddWithValue("@IvaPorcentaje", 21.00);
            comando.Parameters.AddWithValue("@Subtotal", linea.TotalLinea);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public string ObtenerSiguienteNumeroFactura()
        {
            string numero = "F0001";

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT NumeroFactura 
                                FROM facturas 
                                WHERE NumeroFactura IS NOT NULL 
                                AND NumeroFactura <> '' 
                                ORDER BY IdFactura DESC 
                                LIMIT 1";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);

            conexion.Open();
            object resultado = comando.ExecuteScalar();
            conexion.Close();

            if (resultado != null)
            {
                string ultimoNumero = resultado.ToString().Trim();

                if (ultimoNumero.Length > 1 && ultimoNumero.StartsWith("F"))
                {
                    int numeroEntero;
                    bool convertido = int.TryParse(ultimoNumero.Substring(1), out numeroEntero);

                    if (convertido)
                    {
                        numeroEntero++;
                        numero = "F" + numeroEntero.ToString("D4");
                    }
                }
            }

            return numero;
        }

        public List<Factura> ObtenerFacturas()
        {
            List<Factura> listaFacturas = new List<Factura>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT 
                                    f.IdFactura,
                                    f.IdCliente,
                                    CONCAT(c.Nombre, ' ', c.Apellidos) AS Cliente,
                                    f.NumeroFactura,
                                    f.FechaFactura,
                                    f.Total,
                                    f.Estado
                                FROM facturas f
                                INNER JOIN clientes c ON f.IdCliente = c.IdCliente
                                ORDER BY f.IdFactura DESC";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);

            conexion.Open();
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Factura factura = new Factura();

                factura.IdFactura = Convert.ToInt32(reader["IdFactura"]);
                factura.IdCliente = Convert.ToInt32(reader["IdCliente"]);
                factura.Cliente = reader["Cliente"].ToString();
                factura.NumeroFactura = reader["NumeroFactura"].ToString();
                factura.Fecha = Convert.ToDateTime(reader["FechaFactura"]);
                factura.Total = Convert.ToDecimal(reader["Total"]);
                factura.Estado = reader["Estado"].ToString();
                factura.Activo = true;

                listaFacturas.Add(factura);
            }

            conexion.Close();

            return listaFacturas;
        }

        public List<Factura> ObtenerFacturasPorFecha(DateTime fechaDesde, DateTime fechaHasta)
        {
            List<Factura> listaFacturas = new List<Factura>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT 
                                    f.IdFactura,
                                    f.IdCliente,
                                    CONCAT(c.Nombre, ' ', c.Apellidos) AS cliente,
                                    f.NumeroFactura,
                                    f.FechaFactura,
                                    f.Total,
                                    f.Estado
                                FROM facturas f
                                INNER JOIN clientes c ON f.IdCliente = c.IdCliente
                                WHERE f.FechaFactura BETWEEN @FechaDesde AND @FechaHasta
                                ORDER BY f.IdFactura DESC";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@FechaDesde", fechaDesde.Date);
            comando.Parameters.AddWithValue("@FechaHasta", fechaHasta.Date.AddDays(1).AddSeconds(-1));

            conexion.Open();
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Factura factura = new Factura();

                factura.IdFactura = Convert.ToInt32(reader["IdFactura"]);
                factura.IdCliente = Convert.ToInt32(reader["IdCliente"]);
                factura.Cliente = reader["Cliente"].ToString();
                factura.NumeroFactura = reader["NumeroFactura"].ToString();
                factura.Fecha = Convert.ToDateTime(reader["FechaFactura"]);
                factura.Total = Convert.ToDecimal(reader["Total"]);
                factura.Estado = reader["Estado"].ToString();
                factura.Activo = true;

                listaFacturas.Add(factura);
            }

            conexion.Close();

            return listaFacturas;
        }

        public Factura ObtenerFacturaPorId(int idFactura)
        {
            Factura factura = null;

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT 
                                    f.IdFactura,
                                    f.IdCliente,
                                    CONCAT(c.Nombre, ' ', c.Apellidos) AS cliente,
                                    f.NumeroFactura,
                                    f.FechaFactura,
                                    f.Total,
                                    f.Estado
                                FROM facturas f
                                INNER JOIN clientes c ON f.IdCliente = c.IdCliente
                                WHERE f.IdFactura = @IdFactura";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdFactura", idFactura);

            conexion.Open();
            MySqlDataReader reader = comando.ExecuteReader();

            if (reader.Read())
            {
                factura = new Factura();

                factura.IdFactura = Convert.ToInt32(reader["IdFactura"]);
                factura.IdCliente = Convert.ToInt32(reader["IdCliente"]);
                factura.Cliente = reader["Cliente"].ToString();
                factura.NumeroFactura = reader["NumeroFactura"].ToString();
                factura.Fecha = Convert.ToDateTime(reader["FechaFactura"]);
                factura.Total = Convert.ToDecimal(reader["Total"]);
                factura.Estado = reader["Estado"].ToString();
                factura.Activo = true;
            }

            conexion.Close();

            return factura;
        }

        public DataTable ObtenerLineasFactura(int idFactura)
        {
            DataTable dt = new DataTable();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT 
                                    fl.IdProducto,
                                    p.NombreProducto,
                                    fl.Cantidad,
                                    fl.PrecioUnitario,
                                    fl.Subtotal
                                FROM facturas_lineas fl
                                INNER JOIN productos p ON fl.IdProducto = p.IdProducto
                                WHERE fl.IdFactura = @IdFactura";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdFactura", idFactura);

            conexion.Open();

            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            adapter.Fill(dt);

            conexion.Close();

            return dt;
        }

        public List<FacturaLinea> ObtenerLineasFacturaStock(int idFactura)
        {
            List<FacturaLinea> listaLineas = new List<FacturaLinea>();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT 
                            IdProducto,
                            Cantidad,
                            PrecioUnitario,
                            Subtotal
                        FROM facturas_lineas
                        WHERE IdFactura = @IdFactura";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdFactura", idFactura);

            conexion.Open();
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                FacturaLinea linea = new FacturaLinea();

                linea.IdProducto = Convert.ToInt32(reader["IdProducto"]);
                linea.Cantidad = Convert.ToInt32(reader["Cantidad"]);
                linea.Precio = Convert.ToDecimal(reader["PrecioUnitario"]);
                linea.TotalLinea = Convert.ToDecimal(reader["Subtotal"]);

                listaLineas.Add(linea);
            }

            conexion.Close();

            return listaLineas;
        }

        public DataTable ObtenerCabeceraFactura(int idFactura)
        {
            DataTable dt = new DataTable();

            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"SELECT 
                        f.NumeroFactura,
                        CONCAT(c.Nombre, ' ', c.Apellidos) AS Cliente,
                        c.DniNif,
                        c.Direccion,
                        c.Telefono,
                        c.Email,
                        f.FechaFactura,
                        f.BaseImponible,
                        f.Iva,
                        f.Total,
                        f.Estado
                    FROM facturas f
                    INNER JOIN clientes c ON f.IdCliente = c.IdCliente
                    WHERE f.IdFactura = @IdFactura";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdFactura", idFactura);

            conexion.Open();

            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            adapter.Fill(dt);

            conexion.Close();

            return dt;
        }

        public void MarcarFacturaComoPagada(int idFactura)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE facturas 
                                SET Estado = 'Pagada' 
                                WHERE IdFactura = @IdFactura";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdFactura", idFactura);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void AnularFactura(int idFactura)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE facturas 
                                SET Estado = 'Anulada' 
                                WHERE IdFactura = @IdFactura";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdFactura", idFactura);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }

        public void CambiarFacturaAEmitida(int idFactura)
        {
            ConexionBD conexionBD = new ConexionBD();
            MySqlConnection conexion = conexionBD.ObtenerConexion();

            string consulta = @"UPDATE facturas 
                                SET Estado = 'Emitida' 
                                WHERE IdFactura = @IdFactura";

            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdFactura", idFactura);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
        }
    }
}