using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

class Program
{
    static string conexion = "server=localhost;user=root;password=x3dZwl5x!#A;database=crud_contactos;";

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CRUD CONTACTOS MySQL ===");
            Console.WriteLine("1. Agregar contacto");
            Console.WriteLine("2. Ver contactos");
            Console.WriteLine("3. Eliminar contacto");
            Console.WriteLine("4. Salir");
            Console.Write("Opcion: ");
            string opcion = Console.ReadLine();

            if (opcion == "1") Agregar();
            else if (opcion == "2") Listar();
            else if (opcion == "3") Eliminar();
            else if (opcion == "4") break;
        }
    }

    static void Agregar()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Telefono: ");
        string tel = Console.ReadLine();

        using (var con = new MySqlConnection(conexion))
        {
            con.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO contactos (nombre, telefono) VALUES (@n, @t)", con);
            cmd.Parameters.AddWithValue("@n", nombre);
            cmd.Parameters.AddWithValue("@t", tel);
            cmd.ExecuteNonQuery();
        }
        Console.WriteLine("Guardado. Presiona Enter...");
        Console.ReadLine();
    }

    static void Listar()
    {
        using (var con = new MySqlConnection(conexion))
        {
            con.Open();
            var cmd = new MySqlCommand("SELECT * FROM contactos", con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
                Console.WriteLine($"[{reader["id"]}] {reader["nombre"]} - {reader["telefono"]}");
        }
        Console.WriteLine("Presiona Enter...");
        Console.ReadLine();
    }

    static void Eliminar()
    {
        Listar();
        Console.Write("Id a eliminar: ");
        int id = int.Parse(Console.ReadLine());

        using (var con = new MySqlConnection(conexion))
        {
            con.Open();
            var cmd = new MySqlCommand(
                "DELETE FROM contactos WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        Console.WriteLine("Eliminado. Presiona Enter...");
        Console.ReadLine();
    }
}