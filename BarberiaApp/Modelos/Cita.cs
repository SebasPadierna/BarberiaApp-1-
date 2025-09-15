using System;

namespace BarberiaApp.Modelos
{
    public class Cita
    {
        public Cliente Cliente { get; set; }
        public Barbero Barbero { get; set; }
        public Servicio Servicio { get; set; }
        public DateTime Fecha { get; set; }

        public Cita(Cliente cliente, Barbero barbero, Servicio servicio, DateTime fecha)
        {
            Cliente = cliente;
            Barbero = barbero;
            Servicio = servicio;
            Fecha = fecha;
        }

        public void MostrarCita()
        {
            Console.WriteLine($"\n✅ Cita agendada con éxito:");
            Console.WriteLine($"Cliente: {Cliente.Nombre}");
            Console.WriteLine($"Barbero: {Barbero.Nombre} ({Barbero.Especialidad})");
            Console.WriteLine($"Servicio: {Servicio.NombreServicio} - {Servicio.Precio:C}");
            Console.WriteLine($"Fecha: {Fecha}\n");
        }
    }
}

