using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShrDSC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            //const double Pay = 3.141592653;
            //Console.WriteLine(" Enter Radus");
            //double R = double.Parse(Console.ReadLine());
            //double Area = Pay * R * R;
            //Console.WriteLine(Area);
            //Area1(4);

            //2
            //Console.WriteLine("Enter Numer1");
            //double n1=double.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Numer1");
            //double n2 = double.Parse(Console.ReadLine());
            //Console.WriteLine("{0} + {1} = {2}",n1,n2,n1+n2);
            //Console.WriteLine("{0} + {1} = {2}", n1, n2, n1 * n2);
            //Console.WriteLine("{0} + {1} = {2}", n1, n2, n1 - n2);

            //3
            //Console.WriteLine("Enter Numer1");
            //double n1 = double.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Numer1");
            //double n2 = double.Parse(Console.ReadLine());
            //if (n1 % n2 == 0) 
            //{
            //    Console.WriteLine("Multiples");
            //}
            //else
            //{
            //    Console.WriteLine("Not Multiple");
            //}

            //4
            //double[] nums= new double[3];
            //double MinmumNumber = nums[0];
            //double MaxmumNumber = nums[0];
            //for (int i = 0; i < nums.Length; i++) 
            //{
            //    Console.WriteLine($" Enter Number {i + 1}");
            //    nums[i] = double.Parse(Console.ReadLine());
            //    if(nums[i] < MinmumNumber )
            //        MinmumNumber = nums[i];
            //    if (nums[i] > MaxmumNumber)
            //        MaxmumNumber = nums[i];

            //}
            //Console.WriteLine($"Min Number is {MinmumNumber}");
            //Console.WriteLine($"Max Number is {MaxmumNumber}");

            //5
            //Console.WriteLine(" Enter Letter ");
            //string x = Console.ReadLine();
            //char ch = x[0];
            //int ASCII = (int)ch;
            //if( ASCII >= 48 && ASCII <= 57)
            //    Console.WriteLine("Digits");
            //if (ASCII >= 65 && ASCII <= 96)
            //    Console.WriteLine("Capital Letter");
            //if (ASCII >= 97 && ASCII <= 122)
            //    Console.WriteLine("Small Letter");

            //6
            //string input = Console.ReadLine();
            //string[] parts = input.Split(' ');
            //int A = int.Parse(parts[0]);
            //int B = int.Parse(parts[2]);
            //char S = char.Parse(parts[1]);
            //int C = int.Parse(parts[4]);
            //int res = 0;
            // if(S == '+')
            //    res = A + B;
            // else if( S == '-')
            //    res = A - B;
            //else if (S == '*')
            //    res = A * B;

            //if (res == C)
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");

            //7
            //int[] nums = new int[4];
            //int mul = 1;
            //for (int i = 0; i < nums.Length; i++) 
            //{
            //    Console.WriteLine($" Enter Number{i+1}");
            //    nums[i] = int.Parse(Console.ReadLine());
            //    mul *= nums[i];
            //}
            //Console.WriteLine(mul%100);

            //8
            //Console.WriteLine(" Enter Number");
            //int x = int.Parse(Console.ReadLine());
            //int D = x % 10;
            //x = x / 10;
            //int C = x % 10;
            //x = x / 10;
            //int B = x % 10;
            //x = x / 10;
            //int A = x % 10;
            //if((A^B) > (C^D))
            //{
            //    Console.WriteLine("Yes");
            //}
            //else
            //{
            //    Console.WriteLine("No");
            //}

            //9
            //int x = int.Parse(Console.ReadLine());
            //Console.WriteLine(x);

            //10

            //11
            //Console.WriteLine("Enter a string");
            //string input = Console.ReadLine();
            //Console.WriteLine("Enter the starting index");
            //int startIndex = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter the length of substring");
            //int length = int.Parse(Console.ReadLine());
            //if (startIndex >= 0 && startIndex + length <= input.Length)
            //{
            //    string substring = input.Substring(startIndex, length);
            //    Console.WriteLine("The extracted substring is " + substring);
            //}

            //12
            //string s1 = "Mahmoud";
            //string s2 = "Ahmed";
            //Console.WriteLine( s1 +' '+ s2);

            //13
            //Console.WriteLine("Enter Prinicail");
            //int Prinicail=int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter rate");
            //int rate = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Time");
            //int Time = int.Parse(Console.ReadLine());
            //int Interest = (Prinicail * rate * Time) / 100;
            //Console.WriteLine($"The formula for simple interest is {Interest}");

            //14
            //Console.WriteLine("Enter Degree");
            //double  Degree = double.Parse(Console.ReadLine());
            //if (Degree <= 10)
            //    Console.WriteLine("cold");
            //else if (Degree > 10 && Degree <= 30)
            //    Console.WriteLine("Just Good");
            //else Console.WriteLine("Just Hot");

            //15
            //Console.WriteLine("Enter Numbers");
            //int nums= int.Parse(Console.ReadLine());
            //if (nums % 3 == 0 && nums % 4 == 0) Console.WriteLine("Yes");
            //else Console.WriteLine("No");

            //16
            //Console.WriteLine("Enter Numbers");
            //int nums = int.Parse(Console.ReadLine());
            //if (nums % 2 == 0 && nums !=0) Console.WriteLine("Even");
            //else if (nums % 2 != 0) Console.WriteLine("Odd");
            //else Console.WriteLine("Zerooo");

            //17
            Console.WriteLine("Enter Character");
            char ch = char.Parse(Console.ReadLine());
            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
                Console.WriteLine("Vowel");
            else Console.WriteLine("Consonant");

        }
        //1
        //public static void Area1(double R)
        //{
        //    const double Pay = 3.141592653;
        //    double Area = Pay * R * R;
        //    Console.WriteLine(Area);
        //}

    }
}
