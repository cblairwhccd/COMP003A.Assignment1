namespace COMP003A.Assignment1;

class Program
{
    static string[] facts =
    {
        "test", /* temporary */
    };
    static void Main()
    {
        Console.WriteLine($"{facts.Length} Things About Me");
        for (int i = 0; i < facts.Length; i++)
        {
            Console.WriteLine($"{1+i}. {facts[i]}");
        }
    }
}