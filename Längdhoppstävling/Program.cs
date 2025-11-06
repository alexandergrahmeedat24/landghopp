using System;
namespace Uppgift22
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur långt hoppade Elin?");
            int elin = int.Parse(Console.ReadLine());

            Console.WriteLine("Hur långt hoppade Alma?");
            int alma = int.Parse(Console.ReadLine());

            int skillnad = elin - alma;
            Console.WriteLine("Elin hoppade " + skillnad + " Meter längre än Alma.");
        }
    }
}