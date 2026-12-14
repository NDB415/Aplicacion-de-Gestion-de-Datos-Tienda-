using ProyectoJonathanDiaz_1.Clases;
using ProyectoM_1.Clases;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;


namespace ProyectoJonathanDiaz_1.Conexion
{
    internal class ClienteTCP :IDisposable
    {
        private TcpClient tcp;
        private StreamReader lectura;
        private StreamWriter escritura;
        private readonly SemaphoreSlim semaforo = new SemaphoreSlim(1, 1);

        // ── Conexión ───────────────────────────────────────────────────────
        public void Conectar()
        {
            tcp = new TcpClient();
            tcp.Connect("127.0.0.1", 15500);
            var stream = tcp.GetStream();
            lectura = new StreamReader(stream);
            escritura = new StreamWriter(stream) { AutoFlush = true };
        }

        public void Desconectar() { try { tcp?.Close(); } catch { } }
        public void Dispose() => Desconectar();

        // ── Envío simple (respuesta de una línea) ──────────────────────────
        private string Enviar(string msg)
        {
            semaforo.Wait();
            try
            {
                escritura.WriteLine(msg);
                return lectura.ReadLine();
            }
            finally
            {
                semaforo.Release();
            }
        }

        private List<string[]> Consultar(string cmd)
        {
            semaforo.Wait();
            var lista = new List<string[]>();
            try
            {
                escritura.WriteLine(cmd);
                string prefijo = Protocolo.FILA + ";";
                string linea;

                while ((linea = lectura.ReadLine()) != null)
                {
                    if (linea.Trim() == Protocolo.FIN) break;
                    if (linea.StartsWith(prefijo) && linea.Length > prefijo.Length)
                    {
                        string contenido = linea.Substring(prefijo.Length);
                        if (!string.IsNullOrWhiteSpace(contenido))
                            lista.Add(contenido.Split('§'));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Consultar ERROR] {ex.Message}");
            }
            finally
            {
                semaforo.Release();
            }
            return lista;
        }

        //  CATEGORÍA VEHÍCULO
        public string RegistrarCategoria(CategoriaVehiculo c)
            => Enviar($"{Protocolo.INSERT_CATEGORIA};{c.IdCategoria};{c.NombreCategoria};{c.Descripcion}");

        public List<CategoriaVehiculo> ConsultarCategorias()
        {
            var filas = Consultar(Protocolo.CONSULTAR_CATEGORIAS);
            var lista = new List<CategoriaVehiculo>();
            foreach (var f in filas)
                lista.Add(new CategoriaVehiculo(int.Parse(f[0]), f[1], f[2]));
            return lista;
        }

        //  VEHÍCULO
        public string RegistrarVehiculo(Vehiculo v)
            => Enviar($"{Protocolo.INSERT_VEHICULO};{v.IdVehiculo};{v.Marca};{v.Modelo};" +
                      $"{v.Anio};{v.Precio};{v.Categoria.IdCategoria};{v.Estado}");

        public List<string[]> ConsultarVehiculos()
            => Consultar(Protocolo.CONSULTAR_VEHICULOS);

        //  VENDEDOR
        public string RegistrarVendedor(Vendedor v)
            => Enviar($"{Protocolo.INSERT_VENDEDOR};{v.IdVendedor};{v.Identificacion};" +
                      $"{v.NombreCompleto};{v.FechaNacimiento:yyyy-MM-dd};{v.FechaIngreso:yyyy-MM-dd};{v.Telefono}");

        public List<Vendedor> ConsultarVendedores()
        {
            var filas = Consultar(Protocolo.CONSULTAR_VENDEDORES);
            var lista = new List<Vendedor>();
            foreach (var f in filas)
                lista.Add(new Vendedor(int.Parse(f[0]), f[1], f[2],
                    DateTime.Parse(f[3]), DateTime.Parse(f[4]), f[5]));
            return lista;
        }


        //  SUCURSAL
        public string RegistrarSucursal(Sucursal s)
            => Enviar($"{Protocolo.INSERT_SUCURSAL};{s.IdSucursal};{s.Nombre};{s.Direccion};" +
                      $"{s.Telefono};{s.VendedorEncargado.IdVendedor};{s.Activo}");

        public List<string[]> ConsultarSucursales()
            => Consultar(Protocolo.CONSULTAR_SUCURSALES);

        //  CLIENTE
        public string RegistrarCliente(Cliente c)
            => Enviar($"{Protocolo.INSERT_CLIENTE};{c.IdCliente};{c.Identificacion};" +
                      $"{c.NombreCompleto};{c.FechaNacimiento:yyyy-MM-dd};{c.FechaRegistro:yyyy-MM-dd};{c.Activo}");

        public List<Cliente> ConsultarClientes()
        {
            var filas = Consultar(Protocolo.CONSULTAR_CLIENTES);
            var lista = new List<Cliente>();
            foreach (var f in filas)
                lista.Add(new Cliente(int.Parse(f[0]), f[1], f[2],
                    DateTime.Parse(f[3]), DateTime.Parse(f[4]), bool.Parse(f[5])));
            return lista;
        }

        //  VEHÍCULO × SUCURSAL
        public string RegistrarVehiculoXSucursal(int idSucursal, int idVehiculo, int cantidad)
            => Enviar($"{Protocolo.INSERT_VEH_SUC};{idSucursal};{idVehiculo};{cantidad}");

        public List<string[]> ConsultarVehiculosXSucursal()
            => Consultar(Protocolo.CONSULTAR_VEH_SUC);


        //  VENTAS
        public List<string[]> ConsultarVehiculosPorSucursal(int idSucursal)
            => Consultar($"{Protocolo.CONSULTAR_VEH_POR_SUC};{idSucursal}");

        public string RegistrarVenta(int idCliente, int idSucursal, int idVehiculo)
            => Enviar($"{Protocolo.REGISTRAR_VENTA};{idCliente};{idSucursal};{idVehiculo}");

        public string BuscarCliente(string identificacion)
            => Enviar($"{Protocolo.BUSCAR_CLIENTE};{identificacion}");

        public List<string[]> ConsultarVentasPorCliente(int idCliente)
        => Consultar($"{Protocolo.CONSULTAR_VENTAS_CLIENTE};{idCliente}");
    }
}
