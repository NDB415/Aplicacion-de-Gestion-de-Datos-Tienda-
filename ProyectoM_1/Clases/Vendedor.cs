using ProyectoJonathanDiaz_1.Clases;
using System;
using System.Collections.Generic;
using System.Text;



namespace ProyectoM_1.Clases
{
    internal class Vendedor : Persona
    {
        private DateTime _fechaIngreso;
        private string _telefono;

        public DateTime FechaIngreso { get => _fechaIngreso; set => _fechaIngreso = value; }
        public string Telefono { get => _telefono; set => _telefono = value; }

        public int IdVendedor { get => Id; set => Id = value; }

        public Vendedor(int id, string identificacion, string nombre,
                        DateTime nacimiento, DateTime ingreso, string telefono)
            : base(id, identificacion, nombre, nacimiento)   // llama al constructor base
        {
            FechaIngreso = ingreso;
            Telefono = telefono;
        }

        // Implementación del método abstracto — POLIMORFISMO
        public override string ObtenerRol() => "Vendedor";

        public override string ToString()
            => $"{base.ToString()}|{FechaIngreso:yyyy-MM-dd}|{Telefono}";

        public static Vendedor FromString(string data)
        {
            var p = data.Split('|');
            return new Vendedor(int.Parse(p[0]), p[1], p[2],
                DateTime.Parse(p[3]), DateTime.Parse(p[4]), p[5]);
        }
    }
}
