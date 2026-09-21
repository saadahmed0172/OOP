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
            string jee;
            Console.Write("Enter Your Lucky Number : ");
            jee = Console.ReadLine();
            int number = int.Parse(jee);
            Console.Write("Your Lucky Name is : ");
            Console.Write(number);
            Console.ReadKey();
        }
    }
    }
