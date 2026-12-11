{int opcao;
double celsius, fahrenheit;
int numero, n1, n2;
 
do
{
Console.WriteLine("\n1 - Converter Celsius para Fahrenheit");
Console.WriteLine("2 - Tabuada");
Console.WriteLine("3 - Maior de dois números");
Console.WriteLine("0 - Sair");
 Console.Write("Opção: ");
    opcao = int.Parse(Console.ReadLine());
 
  switch (opcao)
{
case 1:
 Console.Write("Temperatura em Celsius: ");
celsius = double.Parse(Console.ReadLine());
 
fahrenheit = celsius * 1.8 + 32;
Console.WriteLine($"{celsius} C = {fahrenheit} F");
break;
 
case 2:
Console.Write("Digite um número: ");
numero = int.Parse(Console.ReadLine());
 for (int i = 1; i <= 10; i++)
{
  Console.WriteLine($"{numero} x {i} = {numero * i}");
}
 break;
case 3:
Console.Write("Primeiro número: ");
   n1 = int.Parse(Console.ReadLine());
  Console.Write("Segundo número: ");
 if (n1 > n2)
{
Console.WriteLine($"O maior é {n1}");
 }
 else if (n2 > n1)
{
Console.WriteLine($"O maior é {n2}");}else
{
 Console.WriteLine("Os dois são iguais");
} break;
 
case 0:
Console.WriteLine("Até logo!");
break;
 
default:
Console.WriteLine("Opção inválida"); break;
}
} while (opcao != 0); 
  }