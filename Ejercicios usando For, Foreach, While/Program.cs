using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Ejercicios de estructuras repetitivas:\n");
            Console.WriteLine("1. Contador simple");
            Console.WriteLine("2. Suma de los primeros 100 naturales");
            Console.WriteLine("3. Tabla de multiplicar");
            Console.WriteLine("4. Números pares entre 1 y 50");
            Console.WriteLine("5. Promedio de notas");
            Console.WriteLine("6. Arreglo de 5 números (cargar y mostrar)");
            Console.WriteLine("7. Mayor y menor en un arreglo de 10 números");
            Console.WriteLine("8. Contador de positivos, negativos y ceros");
            Console.WriteLine("9. Búsqueda en un arreglo");
            Console.WriteLine("10. Frecuencia de valores en un arreglo");
            Console.WriteLine("0. Salir");
            Console.Write("Elige una opción: ");
            var opt = Console.ReadLine();
            if (!int.TryParse(opt, out int opcion)) continue;
            if (opcion == 0) break;

            Console.Clear();
            switch (opcion)
            {
                case 1: ContadorSimple(); break;
                case 2: SumaCien(); break;
                case 3: TablaMultiplicar(); break;
                case 4: NumerosPares(); break;
                case 5: PromedioNotas(); break;
                case 6: ArregloCinco(); break;
                case 7: MayorYMenor(); break;
                case 8: ContadorPosNegCeros(); break;
                case 9: BusquedaEnArreglo(); break;
                case 10: FrecuenciaValores(); break;
                default: Console.WriteLine("Opción no válida."); break;
            }

            Console.WriteLine("\nPresiona Enter para continuar...");
            Console.ReadLine();
        }
    }

    static void ContadorSimple()
    {
        Console.WriteLine("Contador del 1 al 10:");
        for (int i = 1; i <= 10; i++) Console.WriteLine(i);
    }

    static void SumaCien()
    {
        int i = 1; long suma = 0;
        while (i <= 100)
        {
            suma += i;
            i++;
        }
        Console.WriteLine($"La suma de los primeros 100 números naturales es: {suma}");
    }

    static void TablaMultiplicar()
    {
        Console.Write("Ingrese un número: ");
        if (!int.TryParse(Console.ReadLine(), out int n)) { Console.WriteLine("Entrada no válida."); return; }
        Console.WriteLine($"Tabla del {n}:");
        for (int i = 1; i <= 10; i++) Console.WriteLine($"{n} x {i} = {n * i}");
    }

    static void NumerosPares()
    {
        Console.WriteLine("Números pares entre 1 y 50:");
        for (int i = 2; i <= 50; i += 2) Console.WriteLine(i);
    }

    static void PromedioNotas()
    {
        Console.Write("¿Cuántas notas vas a ingresar? ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) { Console.WriteLine("Cantidad no válida."); return; }
        double suma = 0;
        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Nota {i}: ");
            if (!double.TryParse(Console.ReadLine(), out double nota)) { Console.WriteLine("Entrada no válida, se toma 0."); nota = 0; }
            suma += nota;
        }
        Console.WriteLine($"Promedio: {suma / n:F2}");
    }

    static void ArregloCinco()
    {
        int[] arr = new int[5];
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write($"Ingrese el elemento {i}: ");
            if (!int.TryParse(Console.ReadLine(), out arr[i])) arr[i] = 0;
        }
        Console.WriteLine("Contenido del arreglo:");
        foreach (var v in arr) Console.WriteLine(v);
    }

    static void MayorYMenor()
    {
        int[] arr = new int[10];
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Ingrese el número {i + 1}: ");
            if (!int.TryParse(Console.ReadLine(), out arr[i])) arr[i] = 0;
        }
        int mayor = arr[0], menor = arr[0];
        foreach (var v in arr)
        {
            if (v > mayor) mayor = v;
            if (v < menor) menor = v;
        }
        Console.WriteLine($"Mayor: {mayor}\nMenor: {menor}");
    }

    static void ContadorPosNegCeros()
    {
        Console.Write("¿Cuántos números ingresará? ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) { Console.WriteLine("Cantidad no válida."); return; }
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Número {i + 1}: ");
            if (!int.TryParse(Console.ReadLine(), out arr[i])) arr[i] = 0;
        }
        int pos = 0, neg = 0, ceros = 0;
        foreach (var v in arr)
        {
            if (v > 0) pos++;
            else if (v < 0) neg++;
            else ceros++;
        }
        Console.WriteLine($"Positivos: {pos}\nNegativos: {neg}\nCeros: {ceros}");
    }

    static void BusquedaEnArreglo()
    {
        Console.Write("¿Cuántos elementos tendrá el arreglo? ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) { Console.WriteLine("Cantidad no válida."); return; }
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Elemento {i}: ");
            if (!int.TryParse(Console.ReadLine(), out arr[i])) arr[i] = 0;
        }
        Console.Write("Valor a buscar: ");
        if (!int.TryParse(Console.ReadLine(), out int key)) { Console.WriteLine("Entrada no válida."); return; }
        bool encontrado = false;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == key)
            {
                Console.WriteLine($"Valor encontrado en la posición {i} (índice base 0)");
                encontrado = true;
                break;
            }
        }
        if (!encontrado) Console.WriteLine("Valor no encontrado en el arreglo.");
    }

    static void FrecuenciaValores()
    {
        Console.Write("¿Cuántos números ingresará? ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) { Console.WriteLine("Cantidad no válida."); return; }
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Número {i + 1}: ");
            if (!int.TryParse(Console.ReadLine(), out arr[i])) arr[i] = 0;
        }
        var freq = new Dictionary<int, int>();
        foreach (var v in arr)
        {
            if (freq.ContainsKey(v)) freq[v]++;
            else freq[v] = 1;
        }
        Console.WriteLine("Frecuencia de valores:");
        foreach (var kv in freq)
        {
            Console.WriteLine($"Valor {kv.Key} -> {kv.Value} veces");
        }
    }
}
