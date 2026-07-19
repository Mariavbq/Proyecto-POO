using System;
using System.Collections.Generic;

public class Sistema
{
    private List<Estudiante> estudiantes = new List<Estudiante>();

    public void Agregar()
    {
        Console.Write("Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        estudiantes.Add(new Estudiante(id, nombre));

        Console.WriteLine("Estudiante agregado.");
    }

    public void Buscar()
    {
        Console.Write("Digite el Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        foreach (Estudiante e in estudiantes)
        {
            if (e.Id == id)
            {
                Console.WriteLine($"Id: {e.Id}");
                Console.WriteLine($"Nombre: {e.Nombre}");
                return;
            }
        }

        Console.WriteLine("Estudiante no encontrado.");
    }

    public void Modificar()
    {
        Console.Write("Digite el Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        foreach (Estudiante e in estudiantes)
        {
            if (e.Id == id)
            {
                Console.Write("Nuevo nombre: ");
                e.Nombre = Console.ReadLine();

                Console.WriteLine("Modificado correctamente.");
                return;
            }
        }

        Console.WriteLine("Estudiante no encontrado.");
    }

    public void Eliminar()
    {
        Console.Write("Digite el Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < estudiantes.Count; i++)
        {
            if (estudiantes[i].Id == id)
            {
                estudiantes.RemoveAt(i);
                Console.WriteLine("Estudiante eliminado.");
                return;
            }
        }

        Console.WriteLine("Estudiante no encontrado.");
    }

    public void Listar()
    {
        if (estudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes registrados.");
            return;
        }

        Console.WriteLine("\n===== LISTA DE ESTUDIANTES =====");

        foreach (Estudiante e in estudiantes)
        {
            Console.WriteLine($"Id: {e.Id} - Nombre: {e.Nombre}");
        }
    }
}