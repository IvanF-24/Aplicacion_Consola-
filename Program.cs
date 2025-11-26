using System;

class Program
{
    static void Main(string[] args)
    {
        MenuPrincipal();
    }

    static void MenuPrincipal()
    {
        int opcion = 0;

        do
        {
            Console.WriteLine("====== MENU PRINCIPAL ======");
            Console.WriteLine("1. Enteros");
            Console.WriteLine("2. Strings");
            Console.WriteLine("3. Arreglos");
            Console.WriteLine("4. Me voy");
            Console.Write("Elige una opción: ");

            opcion = LeerEntero();

            Console.Clear();

            switch (opcion)
            {
                case 1: MenuEnteros(); break;
                case 2: MenuStrings(); break;
                case 3: MenuArreglos(); break;
                case 4: Console.WriteLine("Saliendo del programa..."); break;
                default: Console.WriteLine("Opción no válida"); break;
            }

        } while (opcion != 4);
    }

    // ======================================================
    //         FUNCIÓN SEGURA PARA LEER ENTEROS
    // ======================================================
    static int LeerEntero()
    {
        int numero;
        string input;

        while (true)
        {
            input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out numero))
            {
                return numero;
            }
            else
            {
                Console.Write("❌ Entrada inválida, escribe un número: ");
            }
        }
    }

    static int LeerEntero(string mensaje)
    {
        Console.Write(mensaje);
        return LeerEntero();
    }

    // ===============================
    //       MENU ENTEROS
    // ===============================
    static void MenuEnteros()
    {
        int opcion;

        do
        {
            Console.WriteLine("---- MENU ENTEROS ----");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("3. Multiplicar");
            Console.WriteLine("4. Dividir");
            Console.WriteLine("5. Otra");
            Console.WriteLine("6. Volver");
            Console.Write("Elige una opción: ");

            opcion = LeerEntero();
            Console.Clear();

            switch (opcion)
            {
                case 1: OperacionEnteros("sumar"); break;
                case 2: OperacionEnteros("restar"); break;
                case 3: OperacionEnteros("multiplicar"); break;
                case 4: OperacionEnteros("dividir"); break;
                case 5: Console.WriteLine("Opción 'Otra' aún no implementada."); break;
                case 6: break;
                default: Console.WriteLine("Opción no válida"); break;
            }

        } while (opcion != 6);
    }

    static void OperacionEnteros(string tipo)
    {
        int a = LeerEntero("Ingresa el primer número: ");
        int b = LeerEntero("Ingresa el segundo número: ");
        int resultado = 0;

        switch (tipo)
        {
            case "sumar": resultado = a + b; break;
            case "restar": resultado = a - b; break;
            case "multiplicar": resultado = a * b; break;
            case "dividir":
                if (b == 0)
                {
                    Console.WriteLine("No se puede dividir entre cero.");
                    return;
                }
                resultado = a / b;
                break;
        }

        Console.WriteLine($"Resultado: {resultado}\n");
    }

    // ===============================
    //       MENU STRINGS
    // ===============================
    static void MenuStrings()
    {
        int opcion;

        do
        {
            Console.WriteLine("---- MENU STRINGS ----");
            Console.WriteLine("1. Concatenar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Formato");
            Console.WriteLine("4. Volver");
            Console.Write("Elige una opción: ");

            opcion = LeerEntero();
            Console.Clear();

            switch (opcion)
            {
                case 1: Concatenar(); break;
                case 2: BuscarString(); break;
                case 3: FormatoString(); break;
                case 4: break;
                default: Console.WriteLine("Opción no válida"); break;
            }

        } while (opcion != 4);
    }

    static void Concatenar()
    {
        Console.Write("Ingresa la primera palabra: ");
        string a = Console.ReadLine() ?? "";
        Console.Write("Ingresa la segunda palabra: ");
        string b = Console.ReadLine() ?? "";

        Console.WriteLine($"Resultado: {a + b}\n");
    }

    static void BuscarString()
    {
        Console.Write("Texto donde buscar: ");
        string texto = Console.ReadLine() ?? "";
        Console.Write("Palabra a buscar: ");
        string palabra = Console.ReadLine() ?? "";

        if (texto.Contains(palabra))
            Console.WriteLine("✅ La palabra SÍ está presente.\n");
        else
            Console.WriteLine("❌ La palabra NO se encuentra.\n");
    }

    static void FormatoString()
    {
        Console.Write("Ingresa tu nombre: ");
        string nombre = Console.ReadLine() ?? "";

        int edad = LeerEntero("Ingresa tu edad: ");

        Console.WriteLine($"Hola {nombre}, tienes {edad} años.\n");
    }

    // ===============================
    //       MENU ARREGLOS
    // ===============================
    static void MenuArreglos()
    {
        int opcion;
        int[] arreglo = new int[0];

        do
        {
            Console.WriteLine("---- MENU ARREGLOS ----");
            Console.WriteLine("1. Crear arreglo");
            Console.WriteLine("2. Ordenar arreglo");
            Console.WriteLine("3. Buscar en arreglo");
            Console.WriteLine("4. Unir arreglos");
            Console.WriteLine("5. Volver");
            Console.Write("Elige una opción: ");

            opcion = LeerEntero();
            Console.Clear();

            switch (opcion)
            {
                case 1: arreglo = CrearArreglo(); break;
                case 2: Ordenar(arreglo); break;
                case 3: BuscarEnArreglo(arreglo); break;
                case 4: UnirArreglos(); break;
                case 5: break;
                default: Console.WriteLine("Opción no válida"); break;
            }

        } while (opcion != 5);
    }

    static int[] CrearArreglo()
    {
        int n = LeerEntero("¿Cuántos elementos tendrá el arreglo? ");

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            arr[i] = LeerEntero($"Elemento {i + 1}: ");
        }

        Console.WriteLine("Arreglo creado correctamente.\n");
        return arr;
    }

    static void Ordenar(int[] arr)
    {
        if (arr.Length == 0)
        {
            Console.WriteLine("Primero debes crear un arreglo.\n");
            return;
        }

        Array.Sort(arr);
        Console.WriteLine("Arreglo ordenado: " + string.Join(", ", arr) + "\n");
    }

    static void BuscarEnArreglo(int[] arr)
    {
        if (arr.Length == 0)
        {
            Console.WriteLine("Primero crea un arreglo.\n");
            return;
        }

        int x = LeerEntero("Número a buscar: ");

        if (Array.Exists(arr, num => num == x))
            Console.WriteLine("✅ El número SÍ está en el arreglo.\n");
        else
            Console.WriteLine("❌ El número NO se encuentra.\n");
    }

    static void UnirArreglos()
    {
        Console.WriteLine("Tamaño del arreglo 1:");
        int[] a = CrearArreglo();

        Console.WriteLine("Tamaño del arreglo 2:");
        int[] b = CrearArreglo();

        int[] unido = new int[a.Length + b.Length];
        a.CopyTo(unido, 0);
        b.CopyTo(unido, a.Length);

        Console.WriteLine("Arreglos unidos: " + string.Join(", ", unido) + "\n");
    }
}
