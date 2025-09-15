using System;

namespace BarberiaApp.Modelos
{
    // Clase abstracta: no se puede instanciar directamente
    public abstract class Persona
    {
        public int Id { get; set; } // Encapsulamiento con propiedades
        public string Nombre { get; set; }
        public string Telefono { get; set; }

        public Persona(int id, string nombre, string telefono)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
        }

        // Abstracción: método abstracto que se implementa en clases hijas
        public abstract void MostrarInfo();
    }
}
