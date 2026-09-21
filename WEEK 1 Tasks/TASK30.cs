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
            int[] num = new int[3];
            int temp = 0;
            for (int i = 0; i < 3; i++)
            {
                Console.Write("Enter n : ");
                num[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < 3; i++)
            {
                if (num[i] > temp)
                {
                    temp = num[i];
                }

                Console.Write("The greater number is : " + temp);
            }
        }
    }
    }
