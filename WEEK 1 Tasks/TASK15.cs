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

            Console.Write("Enter your marks : ");

            int marks = int.Parse(Console.ReadLine());

            if(marks > 50)
            {
                Console.WriteLine("You are Pass. ");
                Console.Write("Congratulations ! ");
            }else
            {
                Console.WriteLine("YOU ARE FAILED!");
            }
        }
    }
    }
