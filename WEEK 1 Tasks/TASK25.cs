using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml;

namespace LAB1
{
    internal class Program
    {
        
      
        static void Main()
        {
            Console.Write("Enter the value of b : ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Enter the value of a : ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Value of c : ");
            int c = int.Parse(Console.ReadLine());

            int y = -b + (b * b - 4 * a * c);
            int z = -b - (b * b - 4 * a * c) ;

            int x = (y + z) / 2 * a;

            Console.Write("The Result is : " + x) ;


        }
    }
    }
