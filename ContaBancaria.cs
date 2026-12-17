
public class ContaBancaria
{

    public int Numero { get; set; }
    public string Titular { get; set; }
    public decimal Saldo { get; private set; }

    public ContaBancaria(int numero, string titular)
    {

        Numero = numero;
        Titular = titular;
        Saldo = 0;

    }
    public void Depositar(decimal valor)
    {
        if (valor > 0)
        {
            Saldo = Saldo + valor;
        }
        else
        {
            Console.WriteLine("Valor inválido");
        }
    }

    public void Sacar(decimal valor)
    {
        if (valor > 0 && valor <= Saldo)
        { 
            Saldo = Saldo - valor;
        }
        else
        {
            Console.WriteLine("Saldo Insuficiente");
        }
    }  
    public void ExibirSaldo()
    {
        Console.WriteLine($"titular {Titular}");
        Console.WriteLine($"Numero {Numero}");
        Console.WriteLine($"Saldo: {Saldo}");

    }
}