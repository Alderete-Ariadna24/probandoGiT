using System;
using System.Collections.Generic;

class Libro
{
    // Atributos
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int AnioPublicacion { get; set; }
    public bool Disponible { get; set; }

    // Constructor
    public Libro(string titulo, string autor, int anio)
    {
        Titulo = titulo;
        Autor = autor;
        AnioPublicacion = anio;
        Disponible = true; // por defecto, disponible
    }

    // Método Prestar
    public void Prestar()
    {
        if (Disponible)
            Disponible = false;
        else
            Console.WriteLine("⚠️ El libro no está disponible.");
    }

    // Método Devolver
    public void Devolver()
    {
        Disponible = true;
    }

    // Método ToString
    public override string ToString()
    {
        return $"{Titulo} - {Autor} ({AnioPublicacion}) | " +
               (Disponible ? "Disponible ✅" : "No disponible ❌");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // 1. Array de libros iniciales
        Libro[] biblioteca = new Libro[]
        {
    new Libro("Harry Potter y la piedra filosofal", "J. K. Rowling", 1997),
    new Libro("Los juegos del hambre", "Suzanne Collins", 2008),
    new Libro("El código Da Vinci", "Dan Brown", 2003),
    new Libro("El alquimista", "Paulo Coelho", 1988),
    new Libro("Orgullo y prejuicio", "Jane Austen", 1813)
        };

        // 2. Lista de préstamos
        List<Libro> prestamos = new List<Libro>();

        int opcion;
        do
        {
            Console.WriteLine("\n📚 MENÚ PRINCIPAL");
            Console.WriteLine("1. Mostrar todos los libros disponibles");
            Console.WriteLine("2. Prestar un libro");
            Console.WriteLine("3. Devolver un libro");
            Console.WriteLine("4. Buscar un libro (título o autor)");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("❌ Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    MostrarDisponibles(biblioteca);
                    break;
                case 2:
                    PrestarLibro(biblioteca, prestamos);
                    break;
                case 3:
                    DevolverLibro(biblioteca, prestamos);
                    break;
                case 4:
                    BuscarLibro(biblioteca);
                    break;
                case 5:
                    Console.WriteLine("👋 Saliendo del sistema...");
                    break;
                default:
                    Console.WriteLine("❌ Opción no válida.");
                    break;
            }

        } while (opcion != 5);
    }

    // Método para mostrar disponibles
    static void MostrarDisponibles(Libro[] biblioteca)
    {
        Console.WriteLine("\n📖 Libros disponibles:");
        foreach (var libro in biblioteca)
        {
            if (libro.Disponible)
                Console.WriteLine(libro);
        }
    }

    // Método para prestar libro
    static void PrestarLibro(Libro[] biblioteca, List<Libro> prestamos)
    {
        Console.Write("\nIngrese el título del libro a prestar: ");
        string titulo = Console.ReadLine();

        foreach (var libro in biblioteca)
        {
            if (libro.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
            {
                if (libro.Disponible)
                {
                    libro.Prestar();
                    prestamos.Add(libro);
                    Console.WriteLine("✅ Libro prestado con éxito.");
                }
                else
                {
                    Console.WriteLine("❌ El libro ya está prestado.");
                }
                return;
            }
        }
        Console.WriteLine("❌ No se encontró el libro.");
    }

    // Método para devolver libro
    static void DevolverLibro(Libro[] biblioteca, List<Libro> prestamos)
    {
        Console.Write("\nIngrese el título del libro a devolver: ");
        string titulo = Console.ReadLine();

        foreach (var libro in prestamos)
        {
            if (libro.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
            {
                libro.Devolver();
                prestamos.Remove(libro);
                Console.WriteLine("✅ Libro devuelto con éxito.");
                return;
            }
        }
        Console.WriteLine("❌ El libro no estaba en préstamos.");
    }

    // Método para buscar libro
    static void BuscarLibro(Libro[] biblioteca)
    {
        Console.Write("\nIngrese título o autor a buscar: ");
        string busqueda = Console.ReadLine();

        bool encontrado = false;
        foreach (var libro in biblioteca)
        {
            if (libro.Titulo.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                libro.Autor.Contains(busqueda, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(libro);
                encontrado = true;
            }
        }
        if (!encontrado)
            Console.WriteLine("❌ No se encontraron coincidencias.");
    }
}
