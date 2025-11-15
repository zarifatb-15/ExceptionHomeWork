namespace Exceptions.Tasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            double result = Exchange(Currency.USD, -99);
            Console.WriteLine($"Result: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    public static double Exchange(Currency currency, double azn)
    {
        if (azn <= 0)
            throw new Exception("AZN deyeri sifir ve ya menfi ola bilmez!");

        double result = 0;
        if (currency == Currency.USD)
            result = azn * 0.59;
        else if (currency == Currency.EUR)
            result = azn * 0.55;
        else if (currency == Currency.TRY)
            result = azn * 1.85; 
        else
            throw new Exception("Valyuta duzgun deyil!");
        return result;
    }
}

enum Currency
{
    USD,
    EUR,
    TRY,
}