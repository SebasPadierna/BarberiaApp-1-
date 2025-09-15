using System;

namespace BarberiaApp.Modelos
{
    // Hereda de Persona
    public class Cliente : Persona
    {
        public Cliente(int id, string nombre, string telefono)
            : base(id, nombre, telefono) { }

        // Polimorfismo: sobreescribe método abstracto
        public override void MostrarInfo()
        {
            Console.WriteLine($"Cliente -> ID: {Id}, Nombre: {Nombre}, Tel: {Telefono}");
        }
    }
}
