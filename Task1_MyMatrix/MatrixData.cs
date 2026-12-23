using System;
using System.Globalization;

namespace Lab2
{
    public partial class MyMatrix
    {
        protected double[,] data;

        public MyMatrix(MyMatrix other)
        {
            data = (double[,])other.data.Clone();
        }

        public MyMatrix(double[,] arr)
        {
            data = (double[,])arr.Clone();
        }

        public MyMatrix(double[][] arr)
        {
            if (arr.Length == 0 || arr[0].Length == 0)
                throw new ArgumentException("Матриця не може бути порожньою");
            int height = arr.Length;
            int width = arr[0].Length;
            for (int i = 1; i < height; i++)
            {
                if (arr[i].Length != width)
                    throw new ArgumentException("Зубчастий масив не є прямокутним: рядок " + i + " має іншу довжину");
            }
            data = new double[height, width];
            for (int i = 0; i < height; i++)
                for (int j = 0; j < width; j++)
                    data[i, j] = arr[i][j];
        }

        public MyMatrix(string[] lines) : this(ParseLines(lines))
        {
        }

        public MyMatrix(string text) : this(SplitText(text))
        {
        }

        private static double[][] ParseLines(string[] lines)
        {
            double[][] result = new double[lines.Length][];
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                result[i] = new double[parts.Length];
                for (int j = 0; j < parts.Length; j++)
                    result[i][j] = double.Parse(parts[j].Replace(',', '.'), CultureInfo.InvariantCulture);
            }
            return result;
        }

        private static string[] SplitText(string text)
        {
            string[] lines = text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            int count = 0;
            for (int i = 0; i < lines.Length; i++)
                if (lines[i].Trim().Length > 0)
                    count++;
            string[] result = new string[count];
            int k = 0;
            for (int i = 0; i < lines.Length; i++)
                if (lines[i].Trim().Length > 0)
                    result[k++] = lines[i];
            return result;
        }

        public int Height
        {
            get { return data.GetLength(0); }
        }

        public int Width
        {
            get { return data.GetLength(1); }
        }

        public int getHeight()
        {
            return Height;
        }

        public int getWidth()
        {
            return Width;
        }

        public double this[int i, int j]
        {
            get { return data[i, j]; }
            set
            {
                data[i, j] = value;
                OnDataChanged();
            }
        }

        public double getElement(int i, int j)
        {
            return this[i, j];
        }

        public void setElement(int i, int j, double value)
        {
            this[i, j] = value;
        }

        partial void OnDataChanged();

        override public String ToString()
        {
            string result = "";
            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    result += data[i, j].ToString(CultureInfo.InvariantCulture);
                    if (j < Width - 1)
                        result += "\t";
                }
                if (i < Height - 1)
                    result += "\n";
            }
            return result;
        }
    }
}
