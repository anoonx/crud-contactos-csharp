using System;
using System.Collections.Generic;

class Contacto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
}

class Program
{
    static List<Contacto> contactos = new List<Contacto>();
    static int contador = 1;

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CRUD CONTACTOS ===");
            Console.WriteLine("1. Agregar contacto");
            Console.WriteLine("2. Ver contactos");
            Console.WriteLine("4. Editar contacto");
            Console.WriteLine("5. Eliminar contacto");
            Console.WriteLine("3. Salir");
            Console.Write("Opcion: ");
            string opcion = Console.ReadLine();

            if (opcion == "1") Agregar();
            else if (opcion == "2") Listar();
            else if (opcion == "4") Editar();
            else if (opcion == "5") Eliminar();
            else if (opcion == "3") break;
        }
    }

    static void Agregar()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Telefono: ");
        string tel = Console.ReadLine();

        contactos.Add(new Contacto
        {
            Id = contador++,
            Nombre = nombre,
            Telefono = tel
        });
        Console.WriteLine("Guardado. Presiona Enter...");
        Console.ReadLine();
    }

    static void Listar()
    {
        if (contactos.Count == 0)
        {
            Console.WriteLine("No hay contactos.");
        }
        else
        {
            foreach (var c in contactos)
                Console.WriteLine($"[{c.Id}] {c.Nombre} - {c.Telefono}");
        }
        Console.WriteLine("Presiona Enter...");
        Console.ReadLine();
    }
    static void Eliminar()
    {
        Listar();
        Console.Write("Id a eliminar: ");
        int id = int.Parse(Console.ReadLine());
        contactos.RemoveAll(c => c.Id == id);
        Console.WriteLine("Eliminado. Presiona Enter...");
        Console.ReadLine();
    }

    static void Editar()
    {
        Listar();
        Console.Write("Id a editar: ");
        int id = int.Parse(Console.ReadLine());
        var contacto = contactos.Find(c => c.Id == id);
        if (contacto != null)
        {
            Console.Write("Nuevo nombre: ");
            contacto.Nombre = Console.ReadLine();
            Console.Write("Nuevo telefono: ");
            contacto.Telefono = Console.ReadLine();
            Console.WriteLine("Actualizado. Presiona Enter...");
        }
        else
        {
            Console.WriteLine("No encontrado. Presiona Enter...");
        }
        Console.ReadLine();
    }

}
