using System;
using System.Text;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            MyTime t1 = new MyTime(9, 5, 7);
            MyTime t2 = new MyTime(23, 59, 59);
            MyTime t3 = new MyTime(0, 0, 0);
            Console.WriteLine("t1 = " + t1 + ", t2 = " + t2 + ", t3 = " + t3);
            Console.WriteLine("t1.Hour = " + t1.Hour + ", t1.Minute = " + t1.Minute + ", t1.Second = " + t1.Second);
            Console.WriteLine();

            Console.WriteLine("t1.TimeSinceMidnight() = " + t1.TimeSinceMidnight());
            Console.WriteLine("MyTime.TimeSinceMidnight(32707) = " + MyTime.TimeSinceMidnight(32707));
            Console.WriteLine("MyTime.TimeSinceMidnight(-1) = " + MyTime.TimeSinceMidnight(-1));
            Console.WriteLine("MyTime.TimeSinceMidnight(90000) = " + MyTime.TimeSinceMidnight(90000));
            Console.WriteLine();

            Console.WriteLine("t2.AddOneSecond() = " + t2.AddOneSecond());
            Console.WriteLine("t2.AddOneMinute() = " + t2.AddOneMinute());
            Console.WriteLine("t2.AddOneHour() = " + t2.AddOneHour());
            Console.WriteLine("t1.AddSeconds(3600) = " + t1.AddSeconds(3600));
            Console.WriteLine("t1.AddSeconds(-40000) = " + t1.AddSeconds(-40000));
            Console.WriteLine("t1.AddSeconds(200000) = " + t1.AddSeconds(200000));
            Console.WriteLine("t1.AddSeconds(int.MaxValue) = " + t1.AddSeconds(int.MaxValue));
            Console.WriteLine("t1 після всіх додавань не змінився: " + t1);
            Console.WriteLine();

            Console.WriteLine("t2.Difference(t1) = " + t2.Difference(t1));
            Console.WriteLine("t1.Difference(t2) = " + t1.Difference(t2));
            Console.WriteLine("t1.Difference(t1) = " + t1.Difference(t1));
            Console.WriteLine();

            MyTime[] moments =
            {
                new MyTime(7, 59, 59), new MyTime(8, 0, 0), new MyTime(9, 19, 59), new MyTime(9, 20, 0),
                new MyTime(9, 40, 0), new MyTime(11, 10, 0), new MyTime(12, 0, 0), new MyTime(12, 50, 0),
                new MyTime(13, 30, 0), new MyTime(14, 30, 0), new MyTime(15, 0, 0), new MyTime(16, 5, 0),
                new MyTime(17, 29, 59), new MyTime(17, 30, 0), new MyTime(22, 0, 0)
            };
            foreach (MyTime m in moments)
                Console.WriteLine(m + " — " + m.WhatLesson());
            Console.WriteLine();

            try
            {
                MyTime bad = new MyTime(25, 0, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("new MyTime(25, 0, 0): " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}
