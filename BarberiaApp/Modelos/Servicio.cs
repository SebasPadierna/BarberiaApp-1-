using System;

namespace BarberiaApp.Modelos
{
    public class Servicio
    {
        public int Id { get; set; }
        public string NombreServicio { get; set; }
        public double Precio { get; set; }

        public Servicio(int id, string nombreServicio, double precio)
        {
            Id = id;
            NombreServicio = nombreServicio;
            Precio = precio;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"Servicio -> ID: {Id}, Nombre: {NombreServicio}, Precio: {Precio:C}");
        }
    }
}
