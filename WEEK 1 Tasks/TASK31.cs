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
            int[] number = new int [5];


            for (int i = 0; i < 3; i++) {
                Console.Write("Enter n : ");
                number[i] = int.Parse( Console.ReadLine() );
            }

            int temp = -1;
            for ( int i = 0; i < 5; i ++)
            {
                if( number[i] > temp)
                {
                    temp = number[i];

                }

            }
            Console.Write("Greater number is : " + temp);
            Console.Write(temp);
        }
    }
    }
