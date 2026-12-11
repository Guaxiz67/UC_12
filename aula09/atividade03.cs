using System;
 
class Program
{
    static void Main()
    {
        double fahrenheit, celsius, kelvin;
 
        Console.Write("Temperatura em Fahrenheit: ");
        fahrenheit = double.Parse(Console.ReadLine()!);
 
        celsius = (fahrenheit - 32) * 5.0 / 9.0;
        kelvin = celsius + 273.15;
 
        Console.WriteLine($"{fahrenheit} F = {celsius:0.##} C");
        Console.WriteLine($"{fahrenheit} F = {kelvin:0.##} K");
    }
}