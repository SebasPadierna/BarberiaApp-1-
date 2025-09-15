using System;
using System.Collections.Generic;
using BarberiaApp.Modelos;

class Program
{
    // Listas globales para almacenar registros
    static List<Cliente> clientes = new List<Cliente>();
    static List<Barbero> barberos = new List<Barbero>();
    static List<Servicio> servicios = new List<Servicio>();
    static List<Cita> citas = new List<Cita>();

    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("\n=== BARBERÍA APP ===");
            Console.WriteLine("1. Registrar Cliente");
            Console.WriteLine("2. Registrar Barbero");
            Console.WriteLine("3. Registrar Servicio");
            Console.WriteLine("4. Agendar Cita");
            Console.WriteLine("5. Ver Clientes");
            Console.WriteLine("6. Ver Barberos");
            Console.WriteLine("7. Ver Servicios");
            Console.WriteLine("8. Ver Citas");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: RegistrarCliente(); break;
                case 2: RegistrarBarbero(); break;
                case 3: RegistrarServicio(); break;
                case 4: AgendarCita(); break;
                case 5: MostrarClientes(); break;
                case 6: MostrarBarberos(); break;
                case 7: MostrarServicios(); break;
                case 8: MostrarCitas(); break;
            }

        } while (opcion != 0);
    }

    // =================== MÉTODOS ====================

    static void RegistrarCliente()
    {
        Console.Write("Ingrese ID del cliente: ");
        int id = int.Parse(Console.ReadLine());

        if (clientes.Exists(c => c.Id == id))
        {
            Console.WriteLine("❌ Error: El ID ya existe, intente con otro.");
            return;
        }

        Console.Write("Ingrese nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese teléfono: ");
        string telefono = Console.ReadLine();

        clientes.Add(new Cliente(id, nombre, telefono));
        Console.WriteLine("✅ Cliente registrado con éxito.");
    }

    static void RegistrarBarbero()
    {
        Console.Write("Ingrese ID del barbero: ");
        int id = int.Parse(Console.ReadLine());

        if (barberos.Exists(b => b.Id == id))
        {
            Console.WriteLine("❌ Error: El ID ya existe, intente con otro.");
            return;
        }

        Console.Write("Ingrese nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese teléfono: ");
        string telefono = Console.ReadLine();
        Console.Write("Ingrese especialidad: ");
        string especialidad = Console.ReadLine();

        barberos.Add(new Barbero(id, nombre, telefono, especialidad));
        Console.WriteLine("✅ Barbero registrado con éxito.");
    }

    static void RegistrarServicio()
    {
        Console.Write("Ingrese ID del servicio: ");
        int id = int.Parse(Console.ReadLine());

        if (servicios.Exists(s => s.Id == id))
        {
            Console.WriteLine("❌ Error: El ID ya existe, intente con otro.");
            return;
        }

        Console.Write("Ingrese nombre del servicio: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese precio: ");
        double precio = double.Parse(Console.ReadLine());

        servicios.Add(new Servicio(id, nombre, precio));
        Console.WriteLine("✅ Servicio registrado con éxito.");
    }

    static void AgendarCita()
    {
        if (clientes.Count == 0 || barberos.Count == 0 || servicios.Count == 0)
        {
            Console.WriteLine("❌ Debe registrar al menos un cliente, barbero y servicio antes de agendar una cita.");
            return;
        }

        Console.WriteLine("Seleccione Cliente (ID): ");
        foreach (var c in clientes) c.MostrarInfo();
        int idCliente = int.Parse(Console.ReadLine());
        Cliente cliente = clientes.Find(c => c.Id == idCliente);

        Console.WriteLine("Seleccione Barbero (ID): ");
        foreach (var b in barberos) b.MostrarInfo();
        int idBarbero = int.Parse(Console.ReadLine());
        Barbero barbero = barberos.Find(b => b.Id == idBarbero);

        Console.WriteLine("Seleccione Servicio (ID): ");
        foreach (var s in servicios) s.MostrarInfo();
        int idServicio = int.Parse(Console.ReadLine());
        Servicio servicio = servicios.Find(s => s.Id == idServicio);

        DateTime fecha = DateTime.Now;

        Cita cita = new Cita(cliente, barbero, servicio, fecha);
        citas.Add(cita);

        cita.MostrarCita();
    }

    static void MostrarClientes()
    {
        Console.WriteLine("\n--- Lista de Clientes ---");
        foreach (var c in clientes) c.MostrarInfo();
    }

    static void MostrarBarberos()
    {
        Console.WriteLine("\n--- Lista de Barberos ---");
        foreach (var b in barberos) b.MostrarInfo();
    }

    static void MostrarServicios()
    {
        Console.WriteLine("\n--- Lista de Servicios ---");
        foreach (var s in servicios) s.MostrarInfo();
    }

    static void MostrarCitas()
    {
        Console.WriteLine("\n--- Lista de Citas ---");
        foreach (var c in citas) c.MostrarCita();
    }
}
