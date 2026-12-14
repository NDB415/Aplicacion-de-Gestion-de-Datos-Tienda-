using System;
using System.Collections.Generic;
using System.Text;



namespace ProyectoM_1.Clases
{
    internal class CategoriaVehiculo
    {

        private int idCategoria;
        private string nombreCategoria;
        private string descripcion;

        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string NombreCategoria { get => nombreCategoria; set => nombreCategoria = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }

        public CategoriaVehiculo(int id, string nombre, string descripcion)
        {
            IdCategoria = id;
            NombreCategoria = nombre;
            Descripcion = descripcion;
        }

        public override string ToString()
        {
            return $"{IdCategoria}|{NombreCategoria}|{Descripcion}";
        }

        public static CategoriaVehiculo FromString(string data)
        {
            var parts = data.Split('|');
            return new CategoriaVehiculo(
                int.Parse(parts[0]),
                parts[1],
                parts[2]
            );
        }

    }
}
