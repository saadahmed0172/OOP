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

            Console.Write("Enter the Number : ");

            int num = int.Parse(Console.ReadLine());

            if(num == -1)
            {
                Console.Write("You Entered -1.");
            }else
            {
                Console.WriteLine("Enter -1 ");

                int sum = int.Parse(Console.ReadLine());
                sum += num;

                Console.Write(sum);
            }

        }
    }
    }
