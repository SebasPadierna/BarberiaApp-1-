using System;

namespace BarberiaApp.Modelos
{
    // Hereda de Persona
    public class Barbero : Persona
    {
        public string Especialidad { get; set; }

        public Barbero(int id, string nombre, string telefono, string especialidad)
            : base(id, nombre, telefono)
        {
            Especialidad = especialidad;
        }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Barbero -> ID: {Id}, Nombre: {Nombre}, Tel: {Telefono}, Especialidad: {Especialidad}");
        }
    }
}
