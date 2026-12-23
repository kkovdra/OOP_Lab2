using System;

namespace Lab2
{
    public partial class MyMatrix
    {
        private double determinant;
        private bool determinantIsCalculated;

        partial void OnDataChanged()
        {
            determinantIsCalculated = false;
        }

        public static MyMatrix operator +(MyMatrix a, MyMatrix b)
        {
            if (a.Height != b.Height || a.Width != b.Width)
                throw new ArgumentException("Додавати можна лише матриці однакового розміру");
            double[,] result = new double[a.Height, a.Width];
            for (int i = 0; i < a.Height; i++)
                for (int j = 0; j < a.Width; j++)
                    result[i, j] = a.data[i, j] + b.data[i, j];
            return new MyMatrix(result);
        }

        public static MyMatrix operator *(MyMatrix a, MyMatrix b)
        {
            if (a.Width != b.Height)
                throw new ArgumentException("Кількість стовпчиків першої матриці не дорівнює кількості рядків другої");
            double[,] result = new double[a.Height, b.Width];
            for (int i = 0; i < a.Height; i++)
                for (int j = 0; j < b.Width; j++)
                    for (int k = 0; k < a.Width; k++)
                        result[i, j] += a.data[i, k] * b.data[k, j];
            return new MyMatrix(result);
        }

        private double[,] GetTransponedArray()
        {
            double[,] result = new double[Width, Height];
            for (int i = 0; i < Height; i++)
                for (int j = 0; j < Width; j++)
                    result[j, i] = data[i, j];
            return result;
        }

        public MyMatrix GetTransponedCopy()
        {
            return new MyMatrix(GetTransponedArray());
        }

        public void TransponeMe()
        {
            data = GetTransponedArray();
        }

        public double CalcDeterminant()
        {
            if (Height != Width)
                throw new InvalidOperationException("Визначник існує лише для квадратної матриці");
            if (determinantIsCalculated)
                return determinant;

            int n = Height;
            double[,] a = (double[,])data.Clone();
            double det = 1;
            for (int col = 0; col < n; col++)
            {
                int maxRow = col;
                for (int i = col + 1; i < n; i++)
                    if (Math.Abs(a[i, col]) > Math.Abs(a[maxRow, col]))
                        maxRow = i;

                if (a[maxRow, col] == 0)
                {
                    det = 0;
                    break;
                }

                if (maxRow != col)
                {
                    for (int j = 0; j < n; j++)
                    {
                        double temp = a[col, j];
                        a[col, j] = a[maxRow, j];
                        a[maxRow, j] = temp;
                    }
                    det = -det;
                }

                det *= a[col, col];
                for (int i = col + 1; i < n; i++)
                {
                    double factor = a[i, col] / a[col, col];
                    for (int j = col; j < n; j++)
                        a[i, j] -= factor * a[col, j];
                }
            }

            determinant = det;
            determinantIsCalculated = true;
            return determinant;
        }
    }
}
