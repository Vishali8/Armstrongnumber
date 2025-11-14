using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Armstrongnumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number, temporarynumber = 0,digitcount=0;
            Console.WriteLine("Enter a number: ");
            number = Convert.ToInt32(Console.ReadLine());
            temporarynumber = number;
            int[] armstrong = new int[10];
                int i = 0;
            while (number > 0)
            {
                armstrong[i++] = number % 10;
                number /= 10;
                digitcount++;
            }
            double sum = 0;
            for (i = 0; i < digitcount; i++)
            {
                sum += Math.Pow(armstrong[i], digitcount);
            }
            if (sum == temporarynumber)
                Console.WriteLine("it is an armstrongnumber");
            else
                Console.WriteLine("it is not an armstrongnumber");
                Console.ReadKey();
        }
    }
}
