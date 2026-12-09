using System.Numerics; //  biblioteca dos numeros
 
double a, b, c, delta;  //variaveis para coeficiente e delta
Complex raizDelta, x1, x2; // variavel para realDelta e raizes
 
Console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: "); //solicita os valores
a = double.Parse(Console.ReadLine()); //leitura do valor A
 
if (a == 0) //verifica se é igual a zero
{
    Console.WriteLine("Uma equacao quadratica " +
        "necessita que o valor de a " +
        "seja diferente de 0");
    return;
}
 
b = double.Parse(Console.ReadLine()); // leitura do valor B
c = double.Parse(Console.ReadLine()); // leitura do valor C
 
delta = (b * b) - 4 * a * c;
 
// Uma conta so, para qualquer delta
raizDelta = Complex.Sqrt(delta); //calcula a raiz do delta
x1 = (-b + raizDelta) / (2 * a); // calcula a primeira raiz
x2 = (-b - raizDelta) / (2 * a);//  calcula a segunda raiz
 
if (delta >= 0) // verifica se o delta é maior ou igual a zero 
{
    Console.WriteLine($"As raizes para {a}, {b} e {c} " + // imprime as raizes da equação
        $"sao {x1.Real} e {x2.Real}."); //imprime apenas a parte real das raizes
}
else
{
    Console.WriteLine("Voce tem duas raizes complexas"); //imprime que as raizes da raizes são complexas
 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:"); //mostra as raizes da equação
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");// mostra a raiz primeira  da equçao
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i"); //mostra a segunda raiz da equaçao 
}