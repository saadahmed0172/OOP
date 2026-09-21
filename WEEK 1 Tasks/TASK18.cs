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
            Console.Write("Enter -1 : ");
            int num = int.Parse(Console.ReadLine());

            while(num != -1)
            {


                Console.WriteLine("Enter -1 : ");
                sum += num;
                Console.WriteLine(sum);
                num = int.Parse(Console.ReadLine());
            }
            Console.Write("You entered -1. ");

        }
    }
    }
