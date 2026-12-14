using Microsoft.Data.SqlClient;
using ProyectoM_1.Clases;
using ProyectoM_1.Servidor.Clases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Configuration;

namespace ProyectoM_1.Servidor.DB
{
    internal class AccesoDatos
    {
        private SqlConnection Conn()
        {
            string conexion = ConfigurationManager
                                .ConnectionStrings["ConexionBD"]
                                .ConnectionString;

            return new SqlConnection(conexion);
        }

        //  CATEGORÍA VEHÍCULO
        public void InsertarCategoria(CategoriaVehiculo c)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO CategoriaVehiculo (IdCategoria, NombreCategoria, Descripcion) " +
                "VALUES (@id, @nom, @desc)", con);
            cmd.Parameters.AddWithValue("@id", c.IdCategoria);
            cmd.Parameters.AddWithValue("@nom", c.NombreCategoria);
            cmd.Parameters.AddWithValue("@desc", c.Descripcion);
            cmd.ExecuteNonQuery();
        }

        public bool ExisteVehiculo(int idVehiculo)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Vehiculo WHERE IdVehiculo = @id", con);
            cmd.Parameters.AddWithValue("@id", idVehiculo);
            return (int)cmd.ExecuteScalar() > 0;
        }

        public List<CategoriaVehiculo> ConsultarCategorias()
        {
            var lista = new List<CategoriaVehiculo>();
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT IdCategoria, NombreCategoria, Descripcion " +
                "FROM CategoriaVehiculo ORDER BY IdCategoria", con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new CategoriaVehiculo(r.GetInt32(0), r.GetString(1), r.GetString(2)));
            return lista;
        }

        public CategoriaVehiculo ObtenerCategoriaPorId(int id)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT IdCategoria, NombreCategoria, Descripcion " +
                "FROM CategoriaVehiculo WHERE IdCategoria=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return new CategoriaVehiculo(r.GetInt32(0), r.GetString(1), r.GetString(2));
            return null;
        }

        //  VEHÍCULO
        public void InsertarVehiculo(Vehiculo v)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Vehiculo (IdVehiculo, Marca, Modelo, Ano, Precio, IdCategoria, Estado) " +
                "VALUES (@id, @marca, @modelo, @ano, @precio, @idCat, @estado)", con);
            cmd.Parameters.AddWithValue("@id", v.IdVehiculo);
            cmd.Parameters.AddWithValue("@marca", v.Marca);
            cmd.Parameters.AddWithValue("@modelo", v.Modelo);
            cmd.Parameters.AddWithValue("@ano", v.Anio);
            cmd.Parameters.AddWithValue("@precio", v.Precio);
            cmd.Parameters.AddWithValue("@idCat", v.Categoria.IdCategoria);
            cmd.Parameters.AddWithValue("@estado", v.Estado.ToString());
            cmd.ExecuteNonQuery();
        }

        public List<Vehiculo> ConsultarVehiculos()
        {
            var lista = new List<Vehiculo>();
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT v.IdVehiculo, v.Marca, v.Modelo, v.Ano, v.Precio, v.Estado, " +
                "       c.IdCategoria, c.NombreCategoria, c.Descripcion " +
                "FROM Vehiculo v " +
                "INNER JOIN CategoriaVehiculo c ON v.IdCategoria = c.IdCategoria " +
                "ORDER BY v.IdVehiculo", con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var cat = new CategoriaVehiculo(r.GetInt32(6), r.GetString(7), r.GetString(8));
                lista.Add(new Vehiculo(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetInt32(3), r.GetDecimal(4), cat, r.GetString(5)[0]));
            }
            return lista;
        }

        public Vehiculo ObtenerVehiculoPorId(int id)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT v.IdVehiculo, v.Marca, v.Modelo, v.Ano, v.Precio, v.Estado, " +
                "       c.IdCategoria, c.NombreCategoria, c.Descripcion " +
                "FROM Vehiculo v " +
                "INNER JOIN CategoriaVehiculo c ON v.IdCategoria = c.IdCategoria " +
                "WHERE v.IdVehiculo=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                var cat = new CategoriaVehiculo(r.GetInt32(6), r.GetString(7), r.GetString(8));
                return new Vehiculo(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetInt32(3), r.GetDecimal(4), cat, r.GetString(5)[0]);
            }
            return null;
        }

        //  VENDEDOR
        public void InsertarVendedor(Vendedor v)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Vendedor (IdVendedor, Identificacion, NombreCompleto, " +
                "FechaNacimiento, FechaIngreso, Telefono) " +
                "VALUES (@id, @ident, @nom, @fnac, @fing, @tel)", con);
            cmd.Parameters.AddWithValue("@id", v.IdVendedor);
            cmd.Parameters.AddWithValue("@ident", v.Identificacion);
            cmd.Parameters.AddWithValue("@nom", v.NombreCompleto);
            cmd.Parameters.AddWithValue("@fnac", v.FechaNacimiento);
            cmd.Parameters.AddWithValue("@fing", v.FechaIngreso);
            cmd.Parameters.AddWithValue("@tel", v.Telefono);
            cmd.ExecuteNonQuery();
        }

        public List<Vendedor> ConsultarVendedores()
        {
            var lista = new List<Vendedor>();
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT IdVendedor, Identificacion, NombreCompleto, " +
                "FechaNacimiento, FechaIngreso, Telefono " +
                "FROM Vendedor ORDER BY IdVendedor", con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new Vendedor(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetDateTime(3), r.GetDateTime(4), r.GetString(5)));
            return lista;
        }

        public Vendedor ObtenerVendedorPorId(int id)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT IdVendedor, Identificacion, NombreCompleto, " +
                "FechaNacimiento, FechaIngreso, Telefono " +
                "FROM Vendedor WHERE IdVendedor=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return new Vendedor(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetDateTime(3), r.GetDateTime(4), r.GetString(5));
            return null;
        }

        //  SUCURSAL
        public void InsertarSucursal(Sucursal s)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Sucursal (IdSucursal, Nombre, Direccion, Telefono, IdVendedor, Activo) " +
                "VALUES (@id, @nom, @dir, @tel, @idVend, @activo)", con);
            cmd.Parameters.AddWithValue("@id", s.IdSucursal);
            cmd.Parameters.AddWithValue("@nom", s.Nombre);
            cmd.Parameters.AddWithValue("@dir", s.Direccion);
            cmd.Parameters.AddWithValue("@tel", s.Telefono);
            cmd.Parameters.AddWithValue("@idVend", s.VendedorEncargado.IdVendedor);
            cmd.Parameters.AddWithValue("@activo", s.Activo);
            cmd.ExecuteNonQuery();
        }

        public List<Sucursal> ConsultarSucursales()
        {
            var lista = new List<Sucursal>();
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT s.IdSucursal, s.Nombre, s.Direccion, s.Telefono, s.Activo, " +
                "       v.IdVendedor, v.Identificacion, v.NombreCompleto, " +
                "       v.FechaNacimiento, v.FechaIngreso, v.Telefono " +
                "FROM Sucursal s " +
                "INNER JOIN Vendedor v ON s.IdVendedor = v.IdVendedor " +
                "ORDER BY s.IdSucursal", con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var vend = new Vendedor(r.GetInt32(5), r.GetString(6), r.GetString(7),
                    r.GetDateTime(8), r.GetDateTime(9), r.GetString(10));
                lista.Add(new Sucursal(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetString(3), vend, r.GetBoolean(4)));
            }
            return lista;
        }

        public Sucursal ObtenerSucursalPorId(int id)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT s.IdSucursal, s.Nombre, s.Direccion, s.Telefono, s.Activo, " +
                "       v.IdVendedor, v.Identificacion, v.NombreCompleto, " +
                "       v.FechaNacimiento, v.FechaIngreso, v.Telefono " +
                "FROM Sucursal s " +
                "INNER JOIN Vendedor v ON s.IdVendedor = v.IdVendedor " +
                "WHERE s.IdSucursal=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                var vend = new Vendedor(r.GetInt32(5), r.GetString(6), r.GetString(7),
                    r.GetDateTime(8), r.GetDateTime(9), r.GetString(10));
                return new Sucursal(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetString(3), vend, r.GetBoolean(4));
            }
            return null;
        }

        public bool SucursalActiva(int idSucursal)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT Activo FROM Sucursal WHERE IdSucursal=@id", con);
            cmd.Parameters.AddWithValue("@id", idSucursal);
            var result = cmd.ExecuteScalar();
            return result != null && (bool)result;
        }

        //  CLIENTE
        public void InsertarCliente(Cliente c)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Cliente (IdCliente, Identificacion, NombreCompleto, " +
                "FechaNacimiento, FechaRegistro, Activo) " +
                "VALUES (@id, @ident, @nom, @fnac, @freg, @activo)", con);
            cmd.Parameters.AddWithValue("@id", c.IdCliente);
            cmd.Parameters.AddWithValue("@ident", c.Identificacion);
            cmd.Parameters.AddWithValue("@nom", c.NombreCompleto);
            cmd.Parameters.AddWithValue("@fnac", c.FechaNacimiento);
            cmd.Parameters.AddWithValue("@freg", c.FechaRegistro);
            cmd.Parameters.AddWithValue("@activo", c.Activo);
            cmd.ExecuteNonQuery();
        }

        public List<Cliente> ConsultarClientes()
        {
            var lista = new List<Cliente>();
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT IdCliente, Identificacion, NombreCompleto, " +
                "FechaNacimiento, FechaRegistro, Activo " +
                "FROM Cliente ORDER BY IdCliente", con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new Cliente(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetDateTime(3), r.GetDateTime(4), r.GetBoolean(5)));
            return lista;
        }

        //  VEHÍCULO × SUCURSAL
        /*public void InsertarVehiculoXSucursal(VehiculoXSucursal vxs)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO VehiculoXSucursal (IdSucursal, IdVehiculo, Cantidad) " +
                "VALUES (@idSuc, @idVeh, @cant)", con);
            cmd.Parameters.AddWithValue("@idSuc", vxs.Sucursal.IdSucursal);
            cmd.Parameters.AddWithValue("@idVeh", vxs.Vehiculo.IdVehiculo);
            cmd.Parameters.AddWithValue("@cant", vxs.Cantidad);
            cmd.ExecuteNonQuery();
        }*/
        public void InsertarVehiculoXSucursal(VehiculoXSucursal vxs)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                // Si ya existe el par (sucursal, vehiculo) suma la cantidad
                // Si no existe, inserta nuevo registro
                "IF EXISTS (SELECT 1 FROM VehiculoxSucursal " +
                "           WHERE IdSucursal = @idSuc AND IdVehiculo = @idVeh) " +
                "    UPDATE VehiculoxSucursal SET Cantidad = Cantidad + @cant " +
                "    WHERE IdSucursal = @idSuc AND IdVehiculo = @idVeh " +
                "ELSE " +
                "    INSERT INTO VehiculoxSucursal (IdSucursal, IdVehiculo, Cantidad) " +
                "    VALUES (@idSuc, @idVeh, @cant)", con);
            cmd.Parameters.AddWithValue("@idSuc", vxs.Sucursal.IdSucursal);
            cmd.Parameters.AddWithValue("@idVeh", vxs.Vehiculo.IdVehiculo);
            cmd.Parameters.AddWithValue("@cant", vxs.Cantidad);
            cmd.ExecuteNonQuery();
        }


        public List<VehiculoXSucursal> ConsultarVehiculosXSucursal()
        {
            var lista = new List<VehiculoXSucursal>();
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT vxs.Cantidad, " +
                "       s.IdSucursal, s.Nombre, s.Direccion, s.Telefono, s.Activo, " +
                "       v.IdVehiculo, v.Marca, v.Modelo, v.Ano, v.Precio, v.Estado, " +
                "       c.IdCategoria, c.NombreCategoria, c.Descripcion, " +
                "       vd.IdVendedor, vd.Identificacion, vd.NombreCompleto, " +
                "       vd.FechaNacimiento, vd.FechaIngreso, vd.Telefono " +
                "FROM VehiculoXSucursal vxs " +
                "INNER JOIN Sucursal s          ON vxs.IdSucursal = s.IdSucursal " +
                "INNER JOIN Vehiculo v          ON vxs.IdVehiculo = v.IdVehiculo " +
                "INNER JOIN CategoriaVehiculo c ON v.IdCategoria  = c.IdCategoria " +
                "INNER JOIN Vendedor vd         ON s.IdVendedor   = vd.IdVendedor " +
                "ORDER BY s.IdSucursal, v.IdVehiculo", con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var vd = new Vendedor(r.GetInt32(15), r.GetString(16), r.GetString(17),
                                       r.GetDateTime(18), r.GetDateTime(19), r.GetString(20));
                var suc = new Sucursal(r.GetInt32(1), r.GetString(2), r.GetString(3),
                                       r.GetString(4), vd, r.GetBoolean(5));
                var cat = new CategoriaVehiculo(r.GetInt32(12), r.GetString(13), r.GetString(14));
                var veh = new Vehiculo(r.GetInt32(6), r.GetString(7), r.GetString(8),
                                       r.GetInt32(9), r.GetDecimal(10), cat, r.GetString(11)[0]);
                lista.Add(new VehiculoXSucursal(suc, veh, r.GetInt32(0)));
            }
            return lista;
        }

        //  VENTA
        public void RegistrarVenta(Venta v)
        {
            using var con = Conn(); con.Open();
            using var trans = con.BeginTransaction(); // transacción atómica
            try
            {
                using var cmdV = new SqlCommand(
                    "INSERT INTO Venta (IdCliente, IdSucursal, IdVehiculo, FechaVenta, Monto) " +
                    "VALUES (@idCli, @idSuc, @idVeh, @fecha, @monto)", con, trans);
                cmdV.Parameters.AddWithValue("@idCli", v.Cliente.IdCliente);
                cmdV.Parameters.AddWithValue("@idSuc", v.Sucursal.IdSucursal);
                cmdV.Parameters.AddWithValue("@idVeh", v.Vehiculo.IdVehiculo);
                cmdV.Parameters.AddWithValue("@fecha", v.FechaVenta);
                cmdV.Parameters.AddWithValue("@monto", v.Monto);
                cmdV.ExecuteNonQuery();

                using var cmdI = new SqlCommand(
                    "UPDATE VehiculoXSucursal SET Cantidad = Cantidad - 1 " +
                    "WHERE IdSucursal = @idSuc AND IdVehiculo = @idVeh", con, trans);
                cmdI.Parameters.AddWithValue("@idSuc", v.Sucursal.IdSucursal);
                cmdI.Parameters.AddWithValue("@idVeh", v.Vehiculo.IdVehiculo);
                cmdI.ExecuteNonQuery();

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }


        public int ObtenerStock(int idSucursal, int idVehiculo)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT Cantidad FROM VehiculoXSucursal " +
                "WHERE IdSucursal = @idSuc AND IdVehiculo = @idVeh", con);
            cmd.Parameters.AddWithValue("@idSuc", idSucursal);
            cmd.Parameters.AddWithValue("@idVeh", idVehiculo);
            var result = cmd.ExecuteScalar();
            return result == null ? 0 : (int)result;
        }

        public List<Vehiculo> ConsultarVehiculosPorSucursal(int idSucursal)
        {
            var lista = new List<Vehiculo>();
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT v.IdVehiculo, v.Marca, v.Modelo, v.Ano, v.Precio, v.Estado, " +
                "       c.IdCategoria, c.NombreCategoria, c.Descripcion, " +
                "       vxs.Cantidad " +
                "FROM VehiculoXSucursal vxs " +
                "INNER JOIN Vehiculo v          ON vxs.IdVehiculo = v.IdVehiculo " +
                "INNER JOIN CategoriaVehiculo c ON v.IdCategoria  = c.IdCategoria " +
                "WHERE vxs.IdSucursal = @idSuc AND vxs.Cantidad > 0 " +
                "ORDER BY v.IdVehiculo", con);
            cmd.Parameters.AddWithValue("@idSuc", idSucursal);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var cat = new CategoriaVehiculo(r.GetInt32(6), r.GetString(7), r.GetString(8));
                lista.Add(new Vehiculo(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetInt32(3), r.GetDecimal(4), cat, r.GetString(5)[0]));
            }
            return lista;
        }

        public bool ClienteActivo(int idCliente)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT Activo FROM Cliente WHERE IdCliente = @id", con);
            cmd.Parameters.AddWithValue("@id", idCliente);
            var result = cmd.ExecuteScalar();
            return result != null && (bool)result;
        }

        public Cliente ObtenerClientePorId(int id)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT IdCliente, Identificacion, NombreCompleto, " +
                "FechaNacimiento, FechaRegistro, Activo " +
                "FROM Cliente WHERE IdCliente = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return new Cliente(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetDateTime(3), r.GetDateTime(4), r.GetBoolean(5));
            return null;
        }

        public Cliente ObtenerClientePorIdentificacion(string identificacion)
        {
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT IdCliente, Identificacion, NombreCompleto, " +
                "FechaNacimiento, FechaRegistro, Activo " +
                "FROM Cliente WHERE Identificacion = @ident", con);
            cmd.Parameters.AddWithValue("@ident", identificacion);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return new Cliente(r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.GetDateTime(3), r.GetDateTime(4), r.GetBoolean(5));
            return null;
        }

        public List<Venta> ConsultarVentasPorCliente(int idCliente)
        {
            var lista = new List<Venta>();
            using var con = Conn(); con.Open();
            using var cmd = new SqlCommand(
                "SELECT vt.IdVenta, vt.FechaVenta, vt.Monto, " +
                "       cl.IdCliente, cl.Identificacion, cl.NombreCompleto, " +
                "       cl.FechaNacimiento, cl.FechaRegistro, cl.Activo, " +
                "       su.IdSucursal, su.Nombre, su.Direccion, su.Telefono, su.Activo, " +
                "       vd.IdVendedor, vd.Identificacion, vd.NombreCompleto, " +
                "       vd.FechaNacimiento, vd.FechaIngreso, vd.Telefono, " +
                "       ve.IdVehiculo, ve.Marca, ve.Modelo, ve.Ano, ve.Precio, ve.Estado, " +
                "       ca.IdCategoria, ca.NombreCategoria, ca.Descripcion " +
                "FROM Venta vt " +
                "INNER JOIN Cliente          cl ON vt.IdCliente  = cl.IdCliente " +
                "INNER JOIN Sucursal         su ON vt.IdSucursal = su.IdSucursal " +
                "INNER JOIN Vendedor         vd ON su.IdVendedor = vd.IdVendedor " +
                "INNER JOIN Vehiculo         ve ON vt.IdVehiculo = ve.IdVehiculo " +
                "INNER JOIN CategoriaVehiculo ca ON ve.IdCategoria = ca.IdCategoria " +
                "WHERE vt.IdCliente = @idCli " +
                "ORDER BY vt.FechaVenta DESC", con);
            cmd.Parameters.AddWithValue("@idCli", idCliente);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var cli = new Cliente(r.GetInt32(3), r.GetString(4), r.GetString(5),
                    r.GetDateTime(6), r.GetDateTime(7), r.GetBoolean(8));

                var vd = new Vendedor(r.GetInt32(14), r.GetString(15), r.GetString(16),
                    r.GetDateTime(17), r.GetDateTime(18), r.GetString(19));

                var suc = new Sucursal(r.GetInt32(9), r.GetString(10), r.GetString(11),
                    r.GetString(12), vd, r.GetBoolean(13));

                var cat = new CategoriaVehiculo(r.GetInt32(26), r.GetString(27), r.GetString(28));

                var veh = new Vehiculo(r.GetInt32(20), r.GetString(21), r.GetString(22),
                    r.GetInt32(23), r.GetDecimal(24), cat, r.GetString(25)[0]);

                lista.Add(new Venta(r.GetInt32(0), cli, suc, veh, r.GetDateTime(1), r.GetDecimal(2)));
            }
            return lista;
        }

    }
}
