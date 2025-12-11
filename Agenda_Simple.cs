using System;
using System.Collections.Generic;

class AgendaSimple
{
    static void Main()
    {
        List<string> contactos = new List<string>();
        string opcion;

        do
        {
            Console.WriteLine("\n--- Agenda Simple ---");
            Console.WriteLine("1. Agregar contacto");
            Console.WriteLine("2. Buscar contacto");
            Assistant.WriteLine("3. Mostrar todos los contactos");
            Console.WriteLine("4. Salir");
            Console.Write("Elige una opción: ");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("Nombre del contacto: ");
                    string nombre = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nombre))
                        contactos.Add(nombre);
                    break;

                case "2":
                    Console.Write("Nombre a buscar: ");
                    string buscado = Console.ReadLine();
                    if (contactos.Contains(buscado))
                        Console.WriteLine($"'{buscado}' está en la agenda.");
                    else
                        Console.WriteLine($" '{buscado}' no se encontró.");
                    break;

                case "3":
                    if (contactos.Count == 0)
                        Console.WriteLine("La agenda está vacía.");
                    else
                    {
                        Console.WriteLine("Contactos:");
                        foreach (string c in contactos)
                            Console.WriteLine($"- {c}");
                    }
                    break;

                case "4":
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        } while (opcion != "4");
    }
}
