using ProyectoJonathanDiaz_1.Clases;
using System;
using System.Collections.Generic;
using System.Text;



namespace ProyectoM_1.Clases
{
    internal class Cliente : Persona
    {
        private DateTime _fechaRegistro;
        private bool _activo;

        public DateTime FechaRegistro { get => _fechaRegistro; set => _fechaRegistro = value; }
        public bool Activo { get => _activo; set => _activo = value; }

        // IdCliente ahora usa el Id de la clase base
        public int IdCliente { get => Id; set => Id = value; }

        public Cliente(int id, string identificacion, string nombre,
                       DateTime nacimiento, DateTime registro, bool activo)
            : base(id, identificacion, nombre, nacimiento)   // llama al constructor base
        {
            FechaRegistro = registro;
            Activo = activo;
        }

        // Implementación del método abstracto — POLIMORFISMO
        public override string ObtenerRol() => "Cliente";

        public override string ToString()
            => $"{base.ToString()}|{FechaRegistro:yyyy-MM-dd}|{Activo}";

        public static Cliente FromString(string data)
        {
            var p = data.Split('|');
            return new Cliente(int.Parse(p[0]), p[1], p[2],
                DateTime.Parse(p[3]), DateTime.Parse(p[4]), bool.Parse(p[5]));
        }
    }
}
