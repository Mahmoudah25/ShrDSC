using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace ShrDSC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Console.WriteLine(Sum(23.2,32));
            #endregion
            #region Q2
            //PrintToN(10);
            #endregion

            #region Q3
            //double a = 1.2;
            //double b = 3.2;
            //Swap(ref a, ref b);
            //Console.WriteLine(a);
            //Console.WriteLine(b);
            #endregion


            #region Q4
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 70 };
            //MaxMin(arr);
            #endregion

            #region Q5
            //Console.WriteLine(IsPrime(2));
            //Console.WriteLine(IsPrime(5));
            //Console.WriteLine(IsPrime(4));
            #endregion

            #region Q6
            //Factorial(5);
            //Factorial(6);
            //Factorial(7);
            #endregion

            #region Q7
            //Console.WriteLine(SumDigits(25));
            #endregion

            #region Q8
            //var w1 = Palindrome("12121");
            //Console.WriteLine(w1);
            //var w2 = Palindrome("123456");
            //Console.WriteLine(w2);
            #endregion

            #region Q9
            //AfterShifting(4);
            #endregion

            #region Q10

            #endregion
            #region Q11
            HarryBooter("1010");
            HarryBooter("1110101");
            #endregion
        }

        #region Q11
        public static void HarryBooter(string BinaryNum)
        {
            int decimals = 0;
            int power = 1;
            for (int i = BinaryNum.Length - 1; i >= 0 ; i--)
            {
                if (BinaryNum[i] == '1')
                    decimals += power;
                power *= 2;
            } 
                if (decimals % 2 == 0) Console.WriteLine("AvadaKedavra");
                
                else Console.WriteLine("ExpectoPatronum");  
        }

        #endregion
        #region Q10

        #endregion
        #region Q9
        public static void AfterShifting(int n)
        {
            Console.WriteLine("Enter Numbers");
            List<int> nums = Console.ReadLine().Split().Select(int.Parse).ToList();
            List<int> WithoutZeros = nums.Where(x => x != 0).ToList();
            int ZeroCount = nums.Count(x=>x ==0);
            for (int i = 0; i < ZeroCount; i++) 
            {
                WithoutZeros.Add(0);
            }
            foreach (int x in WithoutZeros) 
            {
                Console.Write(x);
            }
        }
        #endregion

        #region Q8
        public static string Palindrome(string word)
        { 
            var reversed =  new string (word.Reverse().ToArray());
            if (reversed == word)
                    return "Yes";
            return "No";
        }
        #endregion

        #region Q7
        public static int SumDigits(int num)
        {
            int dig = num % 10;
            num = num / 10;
            return dig + num;
        }
        #endregion 
        #region Q6
        public static void Factorial( int num)
        {
            int fact = 1;
            for (int i = num; i > 1; i--)
            {
                fact*=i;
            }
            Console.WriteLine(fact);
        }
        #endregion
        #region Q5
        public static bool IsPrime(int num)
        {
          if(num <= 1) return false;
            for (int i = 2; i * i <= num; i++) 
            {
                if (num % i == 0) return false;
            }
            return true;
        }
        #endregion

        #region Q4
        public static void MaxMin(int[] arr)
        {
            int min = arr[0];
            int max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if(arr[i] < min)
                    min = arr[i];
                if(arr[i] > max)
                    max = arr[i];
            }
            Console.WriteLine($"Min Is {min}");
            Console.WriteLine($"Max Is {max}");
        }
        #endregion

        #region Q3
        public static void Swap(ref double x, ref double y) 
        {
            double temp = x;
            x = y;
            y = temp;
        }
        #endregion

        #region Q2
        public static void PrintToN(int n) 
        {
            for (int i = 1; i <= n; i++) 
            {
                Console.WriteLine(i);
            }
        }
        #endregion

        #region Q1
        public static double Sum(double x , double y) 
        {
            return x + y; 
        }
        #endregion



    }
}
