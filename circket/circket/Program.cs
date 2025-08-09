using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circket
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter the score for each ball");
            int[] nums = new int[6];
            int total = 0;
            for (int i = 0; i < 6; i++)
            {
                nums[i] = Convert.ToInt32(Console.ReadLine());
                total = total + nums[i];
            }
            Console.WriteLine("Your over is " + total);
            Console.ReadLine();
        }
    }
}
