using System.Data.SqlTypes;

namespace PraticandoConceitos;

public class Exercicios
{
    public void Ex1()
    {
        Console.WriteLine("Digite seu nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine($"Olá, {nome}! Seja muito bem-vindo!");
    }

    public void Ex2()
    {
        Console.WriteLine("Informe seu nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Informe seu sobrenome: ");
        string sobrenome = Console.ReadLine();

        Console.WriteLine($"{nome} {sobrenome}");
    }

    public void Ex3()
    {
        Console.WriteLine("Digite um número: ");
        double n1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite outro número: ");
        double n2 = double.Parse(Console.ReadLine());

        double soma = n1 + n2;
        double subtracao = n1 - n2;
        double multiplicacao = n1 * n2;
        double divisao = n1 / n2;
        double media = (soma) / 2;

        Console.WriteLine($"A soma desses números é: {soma}");
        Console.WriteLine($"A subtração desses números é: {subtracao}");
        Console.WriteLine($"A multiplicação desses números é: {multiplicacao}");
        Console.WriteLine($"A divisao desses números é: {divisao}");
        Console.WriteLine($"A media desses números é: {media}");
    }

    public void Ex4()
    {
        Console.WriteLine("Digite algo: ");
        string texto = Console.ReadLine();

        int quantidadeCarateres = texto.Replace(" ", "").Length;

        Console.WriteLine($"Esse texto tem {quantidadeCarateres} caracteres !");
    }

    public void Ex5()
    {
        Console.WriteLine("Digite a placa de um veículo: ");
        string placa = Console.ReadLine();

        bool valida = true;


        if (placa.Length != 7)
        {
            valida = false;
        } else
        {
            for (int i = 0; i < 3; i++)
            {
                if (!char.IsLetter(placa[i]))
                {
                    valida = false;
                    break;
                }
            }

            for (int i = 3; i < 7; i++)
            {
                if (!char.IsDigit(placa[i]))
                {
                    valida = false;
                    break;
                }
            }
        }

        if (valida)
        {
            Console.WriteLine("Placa válida! ");
        }
        else
        {
            Console.WriteLine("Placa inválida! ");
        }
    }

    public void Ex6()
    {
        DateTime agora = DateTime.Now;

        
        Console.WriteLine("Formato completo: " + agora.ToString("dddd, dd 'de' MMMM 'de' yyyy HH:mm:ss"));
        
        Console.WriteLine("Apenas a data: " + agora.ToString("dd/MM/yyyy"));

        Console.WriteLine("Apenas a hora: " + agora.ToString("HH:mm:ss"));

        Console.WriteLine("Data com mês por extenso: " + agora.ToString("dd 'de' MMMM 'de' yyyy"));
    }

}
