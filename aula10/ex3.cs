{ 
    double meta, deposito, saldo = 0;
int mes = 0;
 
Console.Write("Meta: ");
meta = double.Parse(Console.ReadLine());
 
Console.Write("Depósito mensal: ");
deposito = double.Parse(Console.ReadLine());
 
while (saldo < meta)
{
    mes++;
    saldo = saldo + deposito;
 
    Console.WriteLine($"Mês {mes}: {saldo}");
}
 
Console.WriteLine($"Meta em {mes} meses, com {saldo}");
}