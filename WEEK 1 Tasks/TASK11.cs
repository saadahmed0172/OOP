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
            string king;
            Console.Write("Enter Your weight : ");
            king = Console.ReadLine();
            float weight = float.Parse(king);
            Console.Write("Your weight is : ");
            Console.Write(weight);
            Console.ReadKey();
        }
    }
    }
