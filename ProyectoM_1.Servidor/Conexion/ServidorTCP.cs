using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using ProyectoJonathanDiaz_1.Clases;
using ProyectoM_1.Servidor.DB;

namespace ProyectoM_1.Servidor.Conexion
{
    internal class ServidorTCP
    {
        private TcpListener tcplistener;
        private bool activar;
        private int cantidad;
        private readonly AccesoDatos Accesodb;
        private readonly Action<string> registro;
        private readonly List<TcpClient> cantidadClientes = new();
        private readonly object bloqueo = new object();

        public ServidorTCP(Action<string> log)
        {
            registro = log;
            Accesodb = new AccesoDatos();
        }

        public void Iniciar()
        {
            tcplistener = new TcpListener(IPAddress.Any, 15500);
            tcplistener.Start(10);
            activar = true;
            registro("[SERVIDOR] Iniciado en 0.0.0.0:15500. Esperando clientes...");

            var hilo = new Thread(BucleAceptar)
            {
                IsBackground = true,
                Name = "Aceptador"
            };
            hilo.Start();
        }

        public void Detener()
        {
            activar = false;

            lock (bloqueo)
            {
                foreach (var c in cantidadClientes)
                    try { c.Close(); } catch { }
                cantidadClientes.Clear();
            }

            tcplistener?.Stop();
            registro("[SERVIDOR] Detenido. Todos los clientes desconectados.");
        }

        private void BucleAceptar()
        {
            while (activar)
            {
                try
                {
                    TcpClient cliente = tcplistener.AcceptTcpClient();

                    lock (bloqueo)
                        cantidadClientes.Add(cliente);

                    cantidad++;
                    string id = $"Cliente-{cantidad}";
                    registro($"[INFO] Clientes activos: {cantidadClientes.Count}");

                    var handler = new ManejadorClientes(cliente, Accesodb, registro, id,
                        () => {
                            lock (bloqueo)
                                cantidadClientes.Remove(cliente);
                            registro($"[INFO] Clientes activos: {cantidadClientes.Count}");
                        });

                    var hilo = new Thread(handler.Handle)
                    {
                        IsBackground = true,
                        Name = id
                    };
                    hilo.Start();
                }
                catch (SocketException) { if (!activar) break; }
                catch (Exception ex) { registro($"[ERROR] Aceptando cliente: {ex.Message}"); }
            }
        }
    }
}
