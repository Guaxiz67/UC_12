  using System;
 
class Program
{
    static void Main()
    {
        string nome;
        int anoNascimento, idade;
 
        Console.Write("Seu nome: ");
        nome = Console.ReadLine()!;
 
        Console.Write("Ano de nascimento: ");
        anoNascimento = int.Parse(Console.ReadLine()!);
 
        idade = 2026 - anoNascimento;
 
        Console.WriteLine($"Ola, {nome}! Voce faz {idade} anos em 2026.");
    }
}