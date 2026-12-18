using System.Xml;

namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        
        List<string> Darky = new List<string>();
        string UserInput = "";
        do
        {
            Console.WriteLine("Ježíšek nadělí : ");
            UserInput = Console.ReadLine();
            if (UserInput != "")
            {
                Darky.Add(UserInput); 
            }
        } while (UserInput != "");

        int pocetdarku;
        for (int i = 0; i < Darky.Count; i++)
        {
            Console.WriteLine($"[{i+1}] {Darky[i]}");
            pocetdarku = i;
            if (Darky.Count == i)
            {
                Console.WriteLine($"Je tam {i} dárků");
            }
        }

        while (UserInput != "")
        {
            UserInput = Console.ReadLine();
        }
    }
}