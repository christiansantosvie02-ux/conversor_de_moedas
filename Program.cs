
int cod;
double conversor;
double valor;

Console.WriteLine("Sistema de Conversão");
Console.Write("digita o valores o R$: ");
valor = double.Parse(Console.ReadLine());



Console.Write("1 - Dólar(USD)");
Console.Write("2 - Euro(EUR)");
Console.Write("3 - Peso argentino (ARS)");
Console.Write("4 - Libra estelina(GPB)");
Console.WriteLine("Digite o código: ");
cod = int.Parse(Console.ReadLine());


switch (cod)
{
    case 1:
    conversor = valor /  5.00;
    Console.WriteLine($"resultado: {conversor}");
    break;

    case 2:
    conversor = valor /  5.50;
    Console.WriteLine($"resultado: {conversor}");
    break;
  
    case 3:
    conversor = valor *  160.00;
    Console.WriteLine($"resultado: {conversor}");
    break;


    case 4:
    conversor = valor /  6.50;
    Console.WriteLine($"resultado: {conversor}");
    break;

default:
Console.WriteLine("INVALIDO");
break;
}