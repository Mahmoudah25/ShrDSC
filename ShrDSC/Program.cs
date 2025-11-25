using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ShrDSC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Console.WriteLine("Enter Table Number");
            //int number = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= 12; i++) 
            //{
            //    Console.WriteLine($"{i} * {number} = {i * number}");
            //}
            #endregion

            #region Q2
            //Console.WriteLine("Enter number You Want Sum To it");
            //int number = int.Parse(Console.ReadLine());
            //int sum = 0;
            //for (int i = 0; i <= number; i++) 
            //{
            //    sum += i;
            //}
            //Console.WriteLine($" Summation is {sum}");
            #endregion

            #region Q3
            //Console.WriteLine(" Enter N Numbers");
            //int N = int.Parse(Console.ReadLine());
            //int[] numbers = new int[N]; 
            //int even = 0;
            //int odd = 0;
            //for (int i = 0; i < N; i++) 
            //{
            //    Console.WriteLine($" Enter Number {i + 1} You want to Find Even Or Odd ");
            //    numbers[i] = int.Parse(Console.ReadLine());
            //    if( numbers[i] %2 == 0  ) even++;
            //    else odd++;
            //}
            //Console.WriteLine($" Number Of Even Number is {even}");
            //Console.WriteLine($" Number Of Odd Number is {odd }");
            #endregion

            #region Q4
            //int[] numbers = new int[10];
            //int sum = 0;
            //for (int i = 0; i < numbers.Length; i++) 
            //{
            //    Console.WriteLine($" Enter Number {i + 1}");
            //    numbers[i] = int.Parse( Console.ReadLine());
            //    if (numbers[i] < 0)
            //    {
            //        Console.WriteLine("Negative numbers are skipped.");
            //        continue;
            //    }

            //    if(numbers[i] == 999)
            //    {
            //        Console.WriteLine("Stop signal received.");
            //        break;
            //    }
            //    sum += numbers[i];
            //}
            //Console.WriteLine($"Sum of valid numbers: {sum}");
            #endregion

            #region Bouns
            Console.WriteLine(" Enter Size of Array");
            int size = int.Parse(Console.ReadLine());
            int[] nums = new int[size];
            Console.WriteLine(" Enter Traget");
            int target = int.Parse(Console.ReadLine());
            for (int i = 0; i < nums.Length; i++) 
            {
                Console.WriteLine($" Enter Number {i + 1}");
                nums[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < nums.Length -1; i++) 
            {
                if (nums[i] + nums[i + 1] == target)
                {
                    Console.WriteLine($"{i} {i + 1}");
                }
            }
            #endregion
        }
    }
}
