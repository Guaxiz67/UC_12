{int quantidade;
double nota, soma = 0, media;
 
Console.Write("Quantas notas? ");
quantidade = int.Parse(Console.ReadLine());
 
for (int i = 1; i <= quantidade; i++)
{
    Console.Write("Nota " + i + ": ");
    nota = double.Parse(Console.ReadLine());
 
    soma = soma + nota;
}
 
media = soma / quantidade;
 
if (media >= 7)
{
    Console.WriteLine($"Média {media:F0} - Aprovado");
}
else
{
    Console.WriteLine($"Média {media:F0} - Reprovado");
}}