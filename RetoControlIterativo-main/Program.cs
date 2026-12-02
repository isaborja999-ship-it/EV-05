using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        int[] calificaciones = { 72, 85, 91, 60, 43, 78, 95, 55, 88, 67 };
        Console.WriteLine("=== REGISTRO DE CALIFICACIONES ===");
        for (int i = 0; i < calificaciones.Length; i++)
        {
            Console.WriteLine($"Estudiante {i + 1}: {calificaciones[i]}");
        }

        Console.WriteLine("\n=== ORDEN DESCENDENTE ===");
        for (int i = calificaciones.Length - 1; i >= 0; i--)
        {
            Console.WriteLine($"Estudiante {i + 1}: {calificaciones[i]}");
        }

        Console.WriteLine("\n=== PROMEDIO DEL GRUPO ===");
        int suma = 0;
        foreach (int nota in calificaciones)
        {
            suma += nota;
        }
        double promedio = (double)suma / calificaciones.Length;
        Console.WriteLine($"Suma total: {suma}");
        Console.WriteLine($"Promedio: {promedio:0.0}");

        Console.WriteLine("\n=== POSICIONES PARES ===");
        for (int i = 0; i < calificaciones.Length; i += 2)
        {
            Console.WriteLine($"Posición par: {calificaciones[i]}");
        }
        Console.WriteLine("\n=== CONTROL DE ACCESO ===");
        int intentos = 0;
        string clave = "sena2025";
        string claveIngresada = "";

        while (claveIngresada != clave && intentos < 3)
        {
            Console.Write("Ingresa la clave: ");
            claveIngresada = Console.ReadLine() ?? "";

            if (claveIngresada != clave)
            {
                intentos++;
                Console.WriteLine($"Clave incorrecta. Intentos restantes: {3 - intentos}");
            }
        }

        if (claveIngresada == clave)
        {
            Console.WriteLine("Acceso concedido.");
        }
        else
        {
            Console.WriteLine("Acceso bloqueado.");
        }

        Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
        int opcion;
        do
        {
            Console.WriteLine("1. Ver promedio del grupo");
            Console.WriteLine("2. Ver calificación más alta");
            Console.WriteLine("3. Salir");
            Console.Write("Elige una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = 0; 
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Promedio del grupo: {promedio:0.0}");
                    break;
                case 2:
                    int mayor = calificaciones[0];
                    foreach (int nota in calificaciones)
                    {
                        if (nota > mayor) mayor = nota;
                    }
                    Console.WriteLine($"Calificación más alta: {mayor}");
                    break;
                case 3:
                    Console.WriteLine("Hasta luego.");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.");
                    break;
            }
            Console.WriteLine();
        } while (opcion != 3);
        Console.WriteLine("=== PRIMERA CALIFICACIÓN REPROBATORIA ===");
        for (int i = 0; i < calificaciones.Length; i++)
        {
            if (calificaciones[i] < 60)
            {
                Console.WriteLine($"Encontrada en posición {i + 1}: {calificaciones[i]}");
                break;
            }
        }

        Console.WriteLine("\n=== ESTUDIANTES APROBADOS ===");
        int aprobados = 0;
        foreach (int nota in calificaciones)
        {
            if (nota < 60)
            {
                continue;
            }
            Console.WriteLine($"Aprobado: {nota}");
            aprobados++;
        }
        Console.WriteLine($"Total aprobados: {aprobados}");

        Console.WriteLine("\n=== FILTRO COMBINADO ===");
        for (int i = 0; i < calificaciones.Length; i++)
        {
            if (calificaciones[i] < 70)
            {
                continue;
            }
            if (calificaciones[i] >= 95)
            {
                Console.WriteLine($"Búsqueda detenida al encontrar: {calificaciones[i]}");
                break;
            }
            Console.WriteLine($"Calificación procesada: {calificaciones[i]}");
        }
    }
}
