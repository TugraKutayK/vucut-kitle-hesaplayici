using System;

class Program
{
    static void Main()
    {
        Console.Write("Boy (cm): ");
        double cm = Convert.ToDouble(Console.ReadLine());
        
        Console.Write("Kilo (kg): ");
        double w = Convert.ToDouble(Console.ReadLine());

        double h = cm / 100;
        double r = w / (h * h);
        
        Console.WriteLine("\nEndeks: " + r.ToString("F2"));

        if (r < 18.5) Console.WriteLine("Zayif");
        else if (r < 25) Console.WriteLine("Normal");
        else if (r < 30) Console.WriteLine("Fazla Kilolu");
        else Console.WriteLine("Obez");
    }
}