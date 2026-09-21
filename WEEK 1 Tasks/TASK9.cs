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
            string line;
            Console.Write("Please Enter your name : ");
            line = Console.ReadLine();
            Console.Write("Welcome: ");
            Console.Write(line);
            Console.Write("!");
            Console.ReadKey();
        }
    }
    }
