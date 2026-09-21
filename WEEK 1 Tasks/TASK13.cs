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

            Console.Write("Enter your Height : ");
            int h = int.Parse(Console.ReadLine());
            Console.Write("Enter your age : ");
            int age = int.Parse(Console.ReadLine());

            int weight = age + h;
            Console.WriteLine(weight);
        }
    }
    }
