/* ejercicio 1)
using System;

class Program {
    static void Main() {
        int opcion = 0;
        do {
            Console.WriteLine("\n--- VERIFICAR VOTO ---");
            Console.WriteLine("1. Ingresar edad");
            Console.WriteLine("2. Salir");
            Console.Write("Seleccione una opción: ");

            if (int.TryParse(Console.ReadLine(), out opcion)) {
                switch (opcion) {
                    case 1:
                        Console.Write("Ingrese su edad: ");
                        if (int.TryParse(Console.ReadLine(), out int edad)) {
                            if (edad >= 18)
                                Console.WriteLine("✅ Ya puede votar.");
                            else
                                Console.WriteLine("❌ Aún no puede votar.");
                        } else {
                            Console.WriteLine("⚠ Entrada inválida, debe ser un número.");
                        }
                        break;

                    case 2:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("⚠ Opción inválida.");
                        break;
                }
            } else {
                Console.WriteLine("⚠ Entrada inválida.");
            }

        } while (opcion != 2);
    }
}

*/
/*
using System;

class Program {
    static void Main() {
        int opcion = 0;
        do {
            Console.WriteLine("\n--- VERIFICAR DÍA DE LA SEMANA ---");
            Console.WriteLine("1. Ingresar día (1 = Lunes, 7 = Domingo)");
            Console.WriteLine("2. Salir");
            Console.Write("Seleccione una opción: ");

            if (int.TryParse(Console.ReadLine(), out opcion)) {
                switch (opcion) {
                    case 1:
                        Console.Write("Ingrese un día de la semana: ");
                        if (int.TryParse(Console.ReadLine(), out int dia)) {
                            if (dia == 1 || dia == 2)
                                Console.WriteLine("📅 Inicio de Semana");
                            else if (dia >= 3 && dia <= 5)
                                Console.WriteLine("📅 Mediados de Semana");
                            else if (dia == 6 || dia == 7)
                                Console.WriteLine("📅 Fin de Semana");
                            else
                                Console.WriteLine("⚠ Número de día inválido.");
                        } else {
                            Console.WriteLine("⚠ Entrada inválida.");
                        }
                        break;

                    case 2:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("⚠ Opción inválida.");
                        break;
                }
            } else {
                Console.WriteLine("⚠ Entrada inválida.");
            }

        } while (opcion != 2);
    }
}
*/
using System;

class Program {
    static void Main() {
        int opcion = 0;
        do {
            Console.WriteLine("\n--- TABLA DEL 7 ---");
            Console.WriteLine("1. Mostrar tabla del 7");
            Console.WriteLine("2. Salir");
            Console.Write("Seleccione una opción: ");

            if (int.TryParse(Console.ReadLine(), out opcion)) {
                switch (opcion) {
                    case 1:
                        Console.WriteLine("📌 Tabla del 7:");
                        for (int i = 1; i <= 10; i++) {
                            Console.WriteLine($"7 x {i} = {7 * i}");
                        }
                        break;

                    case 2:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("⚠ Opción inválida.");
                        break;
                }
            } else {
                Console.WriteLine("⚠ Entrada inválida.");
            }

        } while (opcion != 2);
    }
}

