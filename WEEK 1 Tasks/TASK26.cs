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
            Console.Write("your urdu marks: ");
            int urdu = int.Parse(Console.ReadLine());
            Console.Write("your eng marks : ");
            int eng = int.Parse(Console.ReadLine());
            if (eng >= 50 && urdu >= 50) {
                Console.WriteLine("YOU PASSES!");
                    }else if ( eng >= 60 && urdu <=20)
            {
                Console.Write("WORK HARD ON URDU");
            }else if ( eng <= 20 && urdu >= 60)
            {
                Console.Write("WORK HARD ON ENGLISH");

            }else
            {
                Console.WriteLine("YOU TOPPED IN CLASS!");
            }
        }
    }
    }
