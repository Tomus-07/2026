using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Fibonacci(7): " + Fibonacci(7));
        Console.WriteLine("Silnia(5): " + Silnia(5));

        Console.WriteLine("\nPermutacje [1,2,3]:");
        Permutacje(new List<int> { 1, 2, 3 }, 0);

        Console.WriteLine("\nPodzbiory [1,2,3]:");
        Podzbiory(new List<int> { 1, 2, 3 });

        Console.WriteLine("\nWieze Hanoi dla 3 krazkow:");
        Hanoi(3, 'A', 'C', 'B');
    }
    static int Fibonacci(int n)
    {
        if (n <= 1) return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }
    static int Silnia(int n)
    {
        if (n <= 1) return 1;
        return n * Silnia(n - 1);
    }
    static void Permutacje(List<int> lista, int start)
    {
        if (start >= lista.Count)
        {
            Console.WriteLine(string.Join(",", lista));
            return;
        }

        for (int i = start; i < lista.Count; i++)
        {
            Swap(lista, start, i);
            Permutacje(lista, start + 1);
            Swap(lista, start, i);
        }
    }
    static void Swap(List<int> lista, int i, int j)
    {
        int tmp = lista[i];
        lista[i] = lista[j];
        lista[j] = tmp;
    }
    static void Podzbiory(List<int> lista)
    {
        int n = lista.Count;
        int total = 1 << n;

        for (int mask = 0; mask < total; mask++)
        {
            List<int> podzbior = new List<int>();
            for (int i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                    podzbior.Add(lista[i]);
            }
            Console.WriteLine("{" + string.Join(",", podzbior) + "}");
        }
    }
    static void Hanoi(int n, char from, char to, char aux)
    {
        if (n == 0) return;
        Hanoi(n - 1, from, aux, to);
        Console.WriteLine($"Przenies {n} z {from} do {to}");
        Hanoi(n - 1, aux, to, from);
    }
}