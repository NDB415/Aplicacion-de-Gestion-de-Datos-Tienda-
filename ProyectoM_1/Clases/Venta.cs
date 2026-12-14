using ProyectoM_1.Clases;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoJonathanDiaz_1.Clases
{
    internal class Venta
    {
        private int _idVenta;
        private Cliente _cliente;
        private Sucursal _sucursal;
        private Vehiculo _vehiculo;
        private DateTime _fechaVenta;
        private decimal _monto;

        public int IdVenta { get => _idVenta; set => _idVenta = value; }
        public Cliente Cliente { get => _cliente; set => _cliente = value; }
        public Sucursal Sucursal { get => _sucursal; set => _sucursal = value; }
        public Vehiculo Vehiculo { get => _vehiculo; set => _vehiculo = value; }
        public DateTime FechaVenta { get => _fechaVenta; set => _fechaVenta = value; }
        public decimal Monto { get => _monto; set => _monto = value; }

        public Venta(int idVenta, Cliente cliente, Sucursal sucursal,
                     Vehiculo vehiculo, DateTime fechaVenta, decimal monto)
        {
            IdVenta = idVenta;
            Cliente = cliente;
            Sucursal = sucursal;
            Vehiculo = vehiculo;
            FechaVenta = fechaVenta;
            Monto = monto;
        }

        public override string ToString()
            => $"{IdVenta}|{Cliente.IdCliente}|{Sucursal.IdSucursal}|" +
               $"{Vehiculo.IdVehiculo}|{FechaVenta:yyyy-MM-dd HH:mm:ss}|{Monto}";
    }
}
