using ProyectoJonathanDiaz_1.Conexion;
using ProyectoM_1.Clases;
using ProyectoM_1.Servidor.Clases;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ProyectoM_1.Servidor.DB
{
    internal class ManejadorClientes
    {

        private readonly TcpClient tcp;
        private readonly AccesoDatos db;
        private readonly Action<string> log;
        private readonly string clientId;
        private static readonly object lockVenta = new object();
        private readonly Action alDesconectar;

        public ManejadorClientes(TcpClient tcp, AccesoDatos db, Action<string> log,
                             string clientId, Action alDesconectar = null) 
        {
            this.tcp = tcp;
            this.db = db;
            this.log = log;
            this.clientId = clientId;
            this.alDesconectar = alDesconectar;
        }

        public void Handle()
        {
            log($"[CONEXIÓN] {clientId} conectado desde {tcp.Client.RemoteEndPoint}.");
            try
            {
                using var stream = tcp.GetStream();
                using var reader = new StreamReader(stream);
                using var writer = new StreamWriter(stream) { AutoFlush = true };

                string linea;
                while ((linea = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(linea))
                        ProcesarMensaje(linea.Trim(), writer);
                }
            }
            catch (Exception ex)
            {
                log($"[ERROR] {clientId}: {ex.Message}");
            }
            finally
            {
                tcp.Close();
                alDesconectar?.Invoke();
                log($"[DESCONEXIÓN] {clientId} se desconectó.");
            }
        }

        private void ProcesarMensaje(string msg, StreamWriter w)
        {
            var p = msg.Split(';');
            string cmd = p[0].ToUpperInvariant();

            try
            {
                switch (cmd)
                {
                    case Protocolo.INSERT_CATEGORIA:
                        {
                            var c = new CategoriaVehiculo(int.Parse(p[1]), p[2], p[3]);
                            db.InsertarCategoria(c);
                            w.WriteLine($"{Protocolo.OK};Categoría registrada correctamente.");
                            log($"[REGISTRO] Categoría '{c.NombreCategoria}' (ID {c.IdCategoria}) — {clientId}.");
                            break;
                        }
                    case Protocolo.CONSULTAR_CATEGORIAS:
                        {
                            var lista = db.ConsultarCategorias();
                            foreach (var c in lista)
                                w.WriteLine($"{Protocolo.FILA};{c.IdCategoria}§{c.NombreCategoria}§{c.Descripcion}");
                            w.WriteLine(Protocolo.FIN);
                            log($"[CONSULTA] Categorías — {clientId} ({lista.Count} registros).");
                            break;
                        }

                    /*case Protocolo.INSERT_VEHICULO:
                        {
                            var cat = db.ObtenerCategoriaPorId(int.Parse(p[6]));
                            if (cat == null) { w.WriteLine($"{Protocolo.ERROR};Categoría no existe."); break; }
                            var v = new Vehiculo(int.Parse(p[1]), p[2], p[3],
                                int.Parse(p[4]), decimal.Parse(p[5]), cat, p[7][0]);
                            db.InsertarVehiculo(v);
                            w.WriteLine($"{Protocolo.OK};Vehículo registrado correctamente.");
                            log($"[REGISTRO] Vehículo '{v.Marca} {v.Modelo}' (ID {v.IdVehiculo}) — {clientId}.");
                            break;
                        }*/

                    case Protocolo.INSERT_VEHICULO:
                        {
                            if (db.ExisteVehiculo(int.Parse(p[1])))
                            {
                                w.WriteLine($"{Protocolo.ERROR};Ya existe un vehículo con ese ID.");
                                break;
                            }
                            var cat = db.ObtenerCategoriaPorId(int.Parse(p[6]));
                            if (cat == null) { w.WriteLine($"{Protocolo.ERROR};Categoría no existe."); break; }
                            var v = new Vehiculo(int.Parse(p[1]), p[2], p[3],
                                int.Parse(p[4]), decimal.Parse(p[5]), cat, p[7][0]);
                            db.InsertarVehiculo(v);
                            w.WriteLine($"{Protocolo.OK};Vehículo registrado correctamente.");
                            log($"[REGISTRO] Vehículo '{v.Marca} {v.Modelo}' (ID {v.IdVehiculo}) — {clientId}.");
                            break;
                        }
                    case Protocolo.CONSULTAR_VEHICULOS:
                        {
                            var lista = db.ConsultarVehiculos();
                            foreach (var v in lista)
                                w.WriteLine($"{Protocolo.FILA};" +
                                    $"{v.IdVehiculo}§{v.Marca}§{v.Modelo}§{v.Anio}§{v.Precio}§{v.Estado}§" +
                                    $"{v.Categoria.IdCategoria}§{v.Categoria.NombreCategoria}§{v.Categoria.Descripcion}");
                            w.WriteLine(Protocolo.FIN);
                            log($"[CONSULTA] Vehículos — {clientId} ({lista.Count} registros).");
                            break;
                        }

                    case Protocolo.INSERT_VENDEDOR:
                        {
                            var v = new Vendedor(int.Parse(p[1]), p[2], p[3],
                                DateTime.Parse(p[4]), DateTime.Parse(p[5]), p[6]);
                            db.InsertarVendedor(v);
                            w.WriteLine($"{Protocolo.OK};Vendedor registrado correctamente.");
                            log($"[REGISTRO] Vendedor '{v.NombreCompleto}' (ID {v.IdVendedor}) — {clientId}.");
                            break;
                        }
                    case Protocolo.CONSULTAR_VENDEDORES:
                        {
                            var lista = db.ConsultarVendedores();
                            foreach (var v in lista)
                                w.WriteLine($"{Protocolo.FILA};" +
                                    $"{v.IdVendedor}§{v.Identificacion}§{v.NombreCompleto}§" +
                                    $"{v.FechaNacimiento:yyyy-MM-dd}§{v.FechaIngreso:yyyy-MM-dd}§{v.Telefono}");
                            w.WriteLine(Protocolo.FIN);
                            log($"[CONSULTA] Vendedores — {clientId} ({lista.Count} registros).");
                            break;
                        }

                    case Protocolo.INSERT_SUCURSAL:
                        {
                            var vend = db.ObtenerVendedorPorId(int.Parse(p[5]));
                            if (vend == null) { w.WriteLine($"{Protocolo.ERROR};Vendedor no existe."); break; }
                            var s = new Sucursal(int.Parse(p[1]), p[2], p[3], p[4], vend, bool.Parse(p[6]));
                            db.InsertarSucursal(s);
                            w.WriteLine($"{Protocolo.OK};Sucursal registrada correctamente.");
                            log($"[REGISTRO] Sucursal '{s.Nombre}' (ID {s.IdSucursal}) — {clientId}.");
                            break;
                        }
                    case Protocolo.CONSULTAR_SUCURSALES:
                        {
                            var lista = db.ConsultarSucursales();
                            foreach (var s in lista)
                                w.WriteLine($"{Protocolo.FILA};" +
                                    $"{s.IdSucursal}§{s.Nombre}§{s.Direccion}§{s.Telefono}§{s.Activo}§" +
                                    $"{s.VendedorEncargado.IdVendedor}§{s.VendedorEncargado.Identificacion}§" +
                                    $"{s.VendedorEncargado.NombreCompleto}");
                            w.WriteLine(Protocolo.FIN);
                            log($"[CONSULTA] Sucursales — {clientId} ({lista.Count} registros).");
                            break;
                        }

                    case Protocolo.INSERT_CLIENTE:
                        {
                            var c = new Cliente(int.Parse(p[1]), p[2], p[3],
                                DateTime.Parse(p[4]), DateTime.Parse(p[5]), bool.Parse(p[6]));
                            db.InsertarCliente(c);
                            w.WriteLine($"{Protocolo.OK};Cliente registrado correctamente.");
                            log($"[REGISTRO] Cliente '{c.NombreCompleto}' (ID {c.IdCliente}) — {clientId}.");
                            break;
                        }
                    case Protocolo.CONSULTAR_CLIENTES:
                        {
                            var lista = db.ConsultarClientes();
                            foreach (var c in lista)
                                w.WriteLine($"{Protocolo.FILA};" +
                                    $"{c.IdCliente}§{c.Identificacion}§{c.NombreCompleto}§" +
                                    $"{c.FechaNacimiento:yyyy-MM-dd}§{c.FechaRegistro:yyyy-MM-dd}§{c.Activo}");
                            w.WriteLine(Protocolo.FIN);
                            log($"[CONSULTA] Clientes — {clientId} ({lista.Count} registros).");
                            break;
                        }

                    case Protocolo.INSERT_VEH_SUC:
                        {
                            int idSuc = int.Parse(p[1]);
                            if (!db.SucursalActiva(idSuc))
                            {
                                w.WriteLine($"{Protocolo.ERROR};La sucursal seleccionada no está activa.");
                                log($"[ERROR] Intento de asociar vehículo a sucursal inactiva ({idSuc}) — {clientId}.");
                                break;
                            }
                            var suc = db.ObtenerSucursalPorId(idSuc);
                            var veh = db.ObtenerVehiculoPorId(int.Parse(p[2]));
                            if (suc == null || veh == null)
                            {
                                w.WriteLine($"{Protocolo.ERROR};Sucursal o vehículo no encontrado.");
                                break;
                            }
                            db.InsertarVehiculoXSucursal(new VehiculoXSucursal(suc, veh, int.Parse(p[3])));
                            w.WriteLine($"{Protocolo.OK};Vehículo asociado a sucursal correctamente.");
                            log($"[REGISTRO] Vehículo {veh.IdVehiculo} → Sucursal '{suc.Nombre}' — {clientId}.");
                            break;
                        }
                    case Protocolo.CONSULTAR_VEH_SUC:
                        {
                            var lista = db.ConsultarVehiculosXSucursal();
                            foreach (var x in lista)
                                w.WriteLine($"{Protocolo.FILA};" +
                                    $"{x.Sucursal.IdSucursal}§{x.Sucursal.Nombre}§" +
                                    $"{x.Vehiculo.IdVehiculo}§{x.Vehiculo.Marca}§{x.Vehiculo.Modelo}§" +
                                    $"{x.Vehiculo.Categoria.NombreCategoria}§{x.Cantidad}");
                            w.WriteLine(Protocolo.FIN);
                            log($"[CONSULTA] VehículoXSucursal — {clientId} ({lista.Count} registros).");
                            break;
                        }

                    case Protocolo.CONSULTAR_VEH_POR_SUC:
                        {
                            int idSuc = int.Parse(p[1]);
                            var lista = db.ConsultarVehiculosPorSucursal(idSuc);
                            foreach (var v in lista)
                                w.WriteLine($"{Protocolo.FILA};" +
                                    $"{v.IdVehiculo}§{v.Marca}§{v.Modelo}§{v.Anio}§" +
                                    $"{v.Precio}§{v.Estado}§" +
                                    $"{v.Categoria.IdCategoria}§{v.Categoria.NombreCategoria}§{v.Categoria.Descripcion}");
                            w.WriteLine(Protocolo.FIN);
                            log($"[CONSULTA] Vehículos en sucursal {idSuc} — {clientId} ({lista.Count} registros).");
                            break;
                        }

                    case Protocolo.REGISTRAR_VENTA:
                        {
                            int idCli = int.Parse(p[1]);
                            int idSuc = int.Parse(p[2]);
                            int idVeh = int.Parse(p[3]);

                            lock (lockVenta)
                            {
                                if (!db.ClienteActivo(idCli))
                                {
                                    w.WriteLine($"{Protocolo.ERROR};El cliente no está activo.");
                                    log($"[ERROR] Venta rechazada — cliente {idCli} inactivo — {clientId}.");
                                    break;
                                }

                                int stock = db.ObtenerStock(idSuc, idVeh);
                                if (stock <= 0)
                                {
                                    w.WriteLine($"{Protocolo.ERROR};No hay stock disponible para ese vehículo en la sucursal.");
                                    log($"[ERROR] Venta rechazada — sin stock. Veh {idVeh} / Suc {idSuc} — {clientId}.");
                                    break;
                                }

                                var cli = db.ObtenerClientePorId(idCli);
                                var suc = db.ObtenerSucursalPorId(idSuc);
                                var veh = db.ObtenerVehiculoPorId(idVeh);

                                if (cli == null || suc == null || veh == null)
                                {
                                    w.WriteLine($"{Protocolo.ERROR};No se encontraron los datos requeridos.");
                                    break;
                                }

                                var venta = new Venta(0, cli, suc, veh, DateTime.Now, veh.Precio);
                                db.RegistrarVenta(venta);

                                w.WriteLine($"{Protocolo.OK};Venta registrada correctamente. " +
                                            $"Vehículo: {veh.Marca} {veh.Modelo} — Monto: ₡{veh.Precio:N2}");
                                log($"[VENTA] Cliente {idCli} compró vehículo {idVeh} en sucursal {idSuc} — {clientId}.");
                            }
                            break;
                        }

                    case Protocolo.BUSCAR_CLIENTE:
                        {
                            var cli = db.ObtenerClientePorIdentificacion(p[1]);
                            if (cli == null)
                            {
                                w.WriteLine($"{Protocolo.ERROR};No se encontró un cliente con esa identificación.");
                                break;
                            }
                            if (!cli.Activo)
                            {
                                w.WriteLine($"{Protocolo.ERROR};El cliente está inactivo.");
                                break;
                            }
                            w.WriteLine($"{Protocolo.OK};{cli.IdCliente}§{cli.Identificacion}§{cli.NombreCompleto}§" +
                                        $"{cli.FechaNacimiento:yyyy-MM-dd}§{cli.FechaRegistro:yyyy-MM-dd}§{cli.Activo}");
                            log($"[SESIÓN] Cliente '{cli.NombreCompleto}' inició sesión — {clientId}.");
                            break;
                        }

                    case Protocolo.CONSULTAR_VENTAS_CLIENTE:
                        {
                            int idCli = int.Parse(p[1]);
                            var lista = db.ConsultarVentasPorCliente(idCli);
                            foreach (var vt in lista)
                                w.WriteLine($"{Protocolo.FILA};" +
                                    $"{vt.IdVenta}§{vt.FechaVenta:yyyy-MM-dd HH:mm:ss}§{vt.Monto}§" +
                                    $"{vt.Vehiculo.Marca}§{vt.Vehiculo.Modelo}§{vt.Vehiculo.Anio}§" +
                                    $"{(vt.Vehiculo.Estado == 'N' ? "Nuevo" : "Usado")}§" +
                                    $"{vt.Vehiculo.Categoria.NombreCategoria}§" +
                                    $"{vt.Sucursal.Nombre}§{vt.Sucursal.Direccion}§" +
                                    $"{vt.Sucursal.VendedorEncargado.NombreCompleto}§" +
                                    $"{vt.Sucursal.VendedorEncargado.Identificacion}");
                            w.WriteLine(Protocolo.FIN);
                            log($"[CONSULTA] Ventas cliente {idCli} — {clientId} ({lista.Count} registros).");
                            break;
                        }

                    default:
                        w.WriteLine($"{Protocolo.ERROR};Comando desconocido: {cmd}");
                        log($"[ERROR] Comando desconocido '{cmd}' — {clientId}.");
                        break;
                }
            }
            catch (Exception ex)
            {
                w.WriteLine($"{Protocolo.ERROR};{ex.Message}");
                log($"[ERROR] Ejecutando '{cmd}' para {clientId}: {ex.Message}");
            }
        }
    }
}
