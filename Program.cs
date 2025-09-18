using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    internal class Program
    {
        static void Main()
        {
            string str = @"Jaya\krishna";
            string path = @"\\Jai\Krishna\Jk";
            string email = @"jbasani1986@gmail.com";
            
            Console.WriteLine(str);
            Console.WriteLine(path);
            Console.WriteLine(email);

            string str1 = "Jaya \n" +
            "Krishna \n" +
            "Basani";

            Console.WriteLine(str1);

            string str2 = @"Jaya 
					krishna 
					Basani";

            Console.WriteLine(str2);

            StringBuilder sb = new StringBuilder("Jayakrishna Basani");

            for (int i = 0; i < sb.Length; i++)
                Console.Write(sb[i]);

            StringBuilder sb1 = new StringBuilder("Jaya ", 50);

            sb1.Append("Krishna");
            sb1.AppendLine("Abhay Krishna");
            Console.WriteLine(sb1);

            StringBuilder sb2 = new StringBuilder("\nJaya ", 50);

            sb2.Append("Krishna");
            sb2.AppendLine("Abhay Krishna");
            Console.WriteLine(sb2);

            StringBuilder sb3 = new StringBuilder("Jaya Krishna");
            sb3.Replace("Krishna", "Radhika");

            Console.WriteLine(sb3);

            StringBuilder sb4 = new StringBuilder("Jaya krishna", 50);
            sb4.Remove(5, 7);

            Console.WriteLine(sb4);

        }
    }
}
