using System;

namespace PolymorphismDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            IQuittable quitter = new Employee { FirstName = "Jane", LastName = "Doe" };
            quitter.Quit();

            Console.WriteLine("Done. Press Enter to exit.");
            Console.ReadLine();
        }
    }
}
