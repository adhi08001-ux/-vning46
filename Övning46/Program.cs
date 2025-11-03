using System;

namespace övning45
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Skriv in ett heltal: ");
            string a = Console.ReadLine();

            string b = ""; 

            for (int i = 0; i < a.Length; i++)
            {
                string c = a[i].ToString();
                int d = int.Parse(c);

                d++;

                if (d == 10) 
                {
                    d = 0; 
                }

                b += d.ToString();
            }

            Console.WriteLine($"Det nya talet är: {b}");
        }
    }
}

