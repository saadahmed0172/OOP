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
            Console.Write("Enter what do you want to show : ");
            string name = Console.ReadLine();

            for ( int i = 0; i < 5; i ++)
            {
                Console.WriteLine(name);
            }

        }
    }
    }
