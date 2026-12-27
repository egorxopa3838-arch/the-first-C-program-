using System;
using System.Threading;
class Program {
        static int addt(int a, int b) { return a + b * 2; }
            static void Main() {
        Console.WriteLine("Привет, Мурляндия!");
        Console.Write("what is your name?  ");
        string name = Console.ReadLine();
        if (name != null && name.ToLower() == "egor") {
            Console.WriteLine("SECRET");
        } else {
            Console.WriteLine($"Hello, {name}!");
        for (int i = 0; i < 10; i++) {
                Console.WriteLine(i);
                Thread.Sleep(400);
                }
                int at = addt(2, 2);
                Console.WriteLine(at);
        }
    }
}