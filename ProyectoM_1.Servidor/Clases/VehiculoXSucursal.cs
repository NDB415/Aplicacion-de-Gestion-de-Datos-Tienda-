using System;
using System.Collections.Generic;
using System.Text;



namespace ProyectoM_1.Clases
{
    internal class VehiculoXSucursal
    {

        private Sucursal sucursal;
        private Vehiculo vehiculo;
        private int cantidad;

        internal Sucursal Sucursal { get => sucursal; set => sucursal = value; }
        internal Vehiculo Vehiculo { get => vehiculo; set => vehiculo = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }


        public VehiculoXSucursal(Sucursal sucursal, Vehiculo vehiculo, int cantidad)
        {
            Sucursal = sucursal;
            Vehiculo = vehiculo;
            Cantidad = cantidad;
        }

        public override string ToString()
        {
            return $"{Sucursal.IdSucursal}|{Vehiculo.IdVehiculo}|{Cantidad}";
        }

        public static VehiculoXSucursal FromString(string data, Sucursal sucursal, Vehiculo vehiculo)
        {
            var parts = data.Split('|');
            return new VehiculoXSucursal(sucursal, vehiculo, int.Parse(parts[2]));
        }
    }
}
