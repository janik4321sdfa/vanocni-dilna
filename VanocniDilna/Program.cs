namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        
        List<string> Darky = new List<string>();
        string UserInput;
        do
        {
            Console.WriteLine("Ježíšek nadělí : ");
            UserInput = Console.ReadLine();
            Darky.Add(UserInput);
        } while (UserInput != "");

        for (int i = 0; i < Darky.Count; i++)
        {
            Console.WriteLine(Darky[i]);
        }
    }
}