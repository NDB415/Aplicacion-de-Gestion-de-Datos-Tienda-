using System;
using System.Collections.Generic;
using System.Text;



namespace ProyectoM_1.Clases
{
    internal class Sucursal
    {
        private int idSucursal;
        private string nombre;
        private string direccion;
        private string telefono;
        private Vendedor vendedorEncargado;
        private bool activo;

        public int IdSucursal { get => idSucursal; set => idSucursal = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        internal Vendedor VendedorEncargado { get => vendedorEncargado; set => vendedorEncargado = value; }
        public bool Activo { get => activo; set => activo = value; }

        public Sucursal(int id, string nombre, string direccion,
                        string telefono, Vendedor encargado, bool activo)
        {
            IdSucursal = id;
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            VendedorEncargado = encargado;
            Activo = activo;
        }

        public override string ToString()
        {
            return $"{IdSucursal}|{Nombre}|{Direccion}|{Telefono}|{VendedorEncargado.IdVendedor}|{Activo}";
        }

        public static Sucursal FromString(string data, Vendedor vendedor)
        {
            var parts = data.Split('|');
            return new Sucursal(
                int.Parse(parts[0]),
                parts[1],
                parts[2],
                parts[3],
                vendedor,
                bool.Parse(parts[5])
            );
        }

    }
}
