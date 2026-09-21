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
          
            Console.Write("Enter first value : ");
            int v1 = int.Parse(Console.ReadLine());
            Console.Write("Enter Second Value : ");
            int v2 = int.Parse(Console.ReadLine());

            int sum = v1 + v2;
            Console.Write("The sum of two Numbers is : ");
            Console.Write(sum);
        }
    }
    }
