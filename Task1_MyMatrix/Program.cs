using System;
using System.Text;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            MyMatrix a = new MyMatrix(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
            Console.WriteLine("A (з двовимірного масиву):");
            Console.WriteLine(a);
            Console.WriteLine();

            MyMatrix b = new MyMatrix(new double[][] { new double[] { 1, 0, 2 }, new double[] { -1, 3, 1 } });
            Console.WriteLine("B (із зубчастого масиву):");
            Console.WriteLine(b);
            Console.WriteLine();

            MyMatrix c = new MyMatrix(new string[] { "1 2", "3   4", "5\t6" });
            Console.WriteLine("C (з масиву рядків):");
            Console.WriteLine(c);
            Console.WriteLine();

            MyMatrix d = new MyMatrix("2 0 1\n1 3 2\n1 1 4");
            Console.WriteLine("D (з одного рядка):");
            Console.WriteLine(d);
            Console.WriteLine();

            MyMatrix e = new MyMatrix(d.ToString());
            Console.WriteLine("E (з рядка, який повернув D.ToString()):");
            Console.WriteLine(e);
            Console.WriteLine();

            MyMatrix f = new MyMatrix(a);
            f[0, 0] = 100;
            Console.WriteLine("F (копія A, потім F[0, 0] = 100):");
            Console.WriteLine(f);
            Console.WriteLine("A після цього не змінилася:");
            Console.WriteLine(a);
            Console.WriteLine();

            Console.WriteLine("A.Height = " + a.Height + ", A.Width = " + a.Width);
            Console.WriteLine("A.getHeight() = " + a.getHeight() + ", A.getWidth() = " + a.getWidth());
            Console.WriteLine("A[1, 2] = " + a[1, 2]);
            a.setElement(1, 2, 7);
            Console.WriteLine("Після A.setElement(1, 2, 7): A.getElement(1, 2) = " + a.getElement(1, 2));
            Console.WriteLine();

            Console.WriteLine("A + B:");
            Console.WriteLine(a + b);
            Console.WriteLine();

            Console.WriteLine("A * C:");
            Console.WriteLine(a * c);
            Console.WriteLine();

            Console.WriteLine("A.GetTransponedCopy():");
            Console.WriteLine(a.GetTransponedCopy());
            Console.WriteLine("A після GetTransponedCopy() не змінилася:");
            Console.WriteLine(a);
            Console.WriteLine();

            a.TransponeMe();
            Console.WriteLine("A після A.TransponeMe():");
            Console.WriteLine(a);
            Console.WriteLine("A.Height = " + a.Height + ", A.Width = " + a.Width);
            Console.WriteLine();

            Console.WriteLine("det(D) = " + d.CalcDeterminant());
            Console.WriteLine("det(D) ще раз (з кешу) = " + d.CalcDeterminant());
            d[0, 0] = 5;
            Console.WriteLine("Після D[0, 0] = 5: det(D) = " + d.CalcDeterminant());
            d.TransponeMe();
            Console.WriteLine("Після D.TransponeMe(): det(D) = " + d.CalcDeterminant());
            MyMatrix g = new MyMatrix("1 2\n2 4");
            Console.WriteLine("det виродженої матриці [[1, 2], [2, 4]] = " + g.CalcDeterminant());
            Console.WriteLine();

            Console.WriteLine("Некоректні дані:");
            try
            {
                MyMatrix bad = new MyMatrix(new double[][] { new double[] { 1, 2 }, new double[] { 3 } });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не прямокутний зубчастий масив: " + ex.Message);
            }
            try
            {
                MyMatrix bad = new MyMatrix(new string[] { "1 2", "abc 4" });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не числа в рядках: " + ex.Message);
            }
            try
            {
                Console.WriteLine(b[5, 5]);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Неіснуючий елемент: " + ex.Message);
            }
            try
            {
                Console.WriteLine(b + c);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Додавання матриць різного розміру: " + ex.Message);
            }
            try
            {
                Console.WriteLine(b * b);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Множення несумісних матриць: " + ex.Message);
            }
            try
            {
                Console.WriteLine(b.CalcDeterminant());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Визначник неквадратної матриці: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}
