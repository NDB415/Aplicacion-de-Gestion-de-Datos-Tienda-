using System;
using System.Collections.Generic;
using System.Text;



namespace ProyectoM_1.Clases
{
    internal class Vehiculo
    {

        private int idVehiculo;
        private string marca;
        private string modelo;
        private int anio;
        private decimal precio;
        private CategoriaVehiculo categoria;
        private char estado;

        public int IdVehiculo { get => idVehiculo; set => idVehiculo = value; }
        public string Marca { get => marca; set => marca = value; }
        public string Modelo { get => modelo; set => modelo = value; }
        public int Anio { get => anio; set => anio = value; }
        public decimal Precio { get => precio; set => precio = value; }
        internal CategoriaVehiculo Categoria { get => categoria; set => categoria = value; }
        public char Estado { get => estado; set => estado = value; }

        public Vehiculo(int id, string marca, string modelo, int anio, decimal precio,
                        CategoriaVehiculo categoria, char estado)
        {
            IdVehiculo = id;
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
            Precio = precio;
            Categoria = categoria;
            Estado = estado;
        }

        public override string ToString()
        {
            return $"{IdVehiculo}|{Marca}|{Modelo}|{Anio}|{Precio}|{Categoria.IdCategoria}|{Estado}";
        }

        public static Vehiculo FromString(string data, CategoriaVehiculo categoria)
        {
            var parts = data.Split('|');
            return new Vehiculo(
                int.Parse(parts[0]),
                parts[1],
                parts[2],
                int.Parse(parts[3]),
                decimal.Parse(parts[4]),
                categoria,
                char.Parse(parts[6])
            );
        }

    }
}
