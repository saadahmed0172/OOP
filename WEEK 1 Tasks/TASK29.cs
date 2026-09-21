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
            int sum = 0;
            int num;

            do
            {
                Console.Write("Enter Some Number: ");
                num = int.Parse(Console.ReadLine());
                sum = sum + num;
                Console.WriteLine("The sum of yet inputed numbers is : " + sum);
            }
            while (num != -1);
                Console.WriteLine("You Entered -1");
            Console.WriteLine("The sum of yet inputed numbers is : " + sum);
            Console.ReadKey();
        }
    }
    }
