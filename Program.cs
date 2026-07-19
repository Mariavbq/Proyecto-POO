using System;

Sistema sistema = new Sistema();

int opcion = 0;

while (opcion != 6)
{
    Console.WriteLine("\n===== SISTEMA DE ESTUDIANTES =====");
    Console.WriteLine("1. Agregar");
    Console.WriteLine("2. Buscar");
    Console.WriteLine("3. Modificar");
    Console.WriteLine("4. Eliminar");
    Console.WriteLine("5. Listar");
    Console.WriteLine("6. Salir");
    Console.Write("Opción: ");

    try
    {
        opcion = Convert.ToInt32(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                sistema.Agregar();
                break;

            case 2:
                sistema.Buscar();
                break;

            case 3:
                sistema.Modificar();
                break;

            case 4:
                sistema.Eliminar();
                break;

            case 5:
                sistema.Listar();
                break;

            case 6:
                Console.WriteLine("Programa finalizado.");
                break;

            default:
                Console.WriteLine("Opción inválida.");
                break;
        }
    }
    catch
    {
        Console.WriteLine("Error. Intente nuevamente.");
    }
}