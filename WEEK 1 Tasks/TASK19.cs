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
            Console.Write("Enter 1st Number : ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter 2nd Number : ");
            int num2 = int.Parse(Console.ReadLine());


            Console.Write("Enter 3rd Number : ");
            int num3 = int.Parse(Console.ReadLine());

            if (num1 > num2 && num1 > num3)
            {
                Console.Write("Number 1 is Greater. ");
            }
            else if (num2 > num3 && num2 > num1)
            {
                Console.Write("Number 2 is Greater. ");
            }
            else
            {
                Console.Write("Number 3 is Greater. ");
            }

        }
    }
    }
