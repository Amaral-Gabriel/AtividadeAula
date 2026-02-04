using System;
public class MainClass
    {
    public static decimal divida = 5000;
    public static void Main() {
        
        Console.Write("Qual seu nome?");
        string nome = Console.ReadLine();

        Console.Write($"Olá {nome}, sua dívida é de R${divida}. ");
        Console.Write("Qual valor deseja pagar? ");
        decimal valor;
        while (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
        {
            Console.WriteLine("Valor inválido. Digite um número válido.");
            Console.Write("Qual valor deseja pagar? ");
        }

        divida -= valor;

        if ( divida <= 0)
        {
            Console.WriteLine("Dívida paga com sucesso!");
        }
        else
        {
            Console.WriteLine($"Valor da dívida atualizado: R${divida}");
            Console.WriteLine("Dívida paga com sucesso!");
        }
    }
}

