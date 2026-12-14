using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoJonathanDiaz_1.Clases
{
    internal abstract class Persona
    {

        private int _id;
        private string _identificacion;
        private string _nombreCompleto;
        private DateTime _fechaNacimiento;

        public int Id { get => _id; set => _id = value; }
        public string Identificacion { get => _identificacion; set => _identificacion = value; }
        public string NombreCompleto { get => _nombreCompleto; set => _nombreCompleto = value; }
        public DateTime FechaNacimiento { get => _fechaNacimiento; set => _fechaNacimiento = value; }

        protected Persona(int id, string identificacion,
                          string nombreCompleto, DateTime fechaNacimiento)
        {
            Id = id;
            Identificacion = identificacion;
            NombreCompleto = nombreCompleto;
            FechaNacimiento = fechaNacimiento;
        }

        // Método abstracto — polimorfismo
        public abstract string ObtenerRol();

        // ToString base reutilizable
        public override string ToString()
            => $"{Id}|{Identificacion}|{NombreCompleto}|{FechaNacimiento:yyyy-MM-dd}";

    }
}
