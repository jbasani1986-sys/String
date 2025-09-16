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
            string str = @"xyzdef\rabc";
            string path = @"\\mypc\shared\project";
            string email = @"test@test.com";

            Console.WriteLine(str);
            Console.WriteLine(path);
            Console.WriteLine(email);
        }
    }
}
