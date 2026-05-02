

namespace Linq.exercicios;

public class Exercicios
{
    public void executar()
    {
        try
        {

            Console.WriteLine("DIVISOR DE NUMEROS");
            Console.WriteLine("Insira o primeiro numero");
            double a = Double.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Insira o segundo numero");
            double b = Double.Parse(Console.ReadLine() ?? "0");

            double divisao = a / b;

            Console.WriteLine($" valor da divisao é {divisao}");

        }
        catch (System.Exception ex)
        {

            Console.WriteLine($"erro ao dividir erro - {ex}");
        }
    }

}
