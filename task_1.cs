using System;

namespace MatrixTask
{
    // Базовий клас - тривимірна матриця
    class Matrix3D
    {
        protected int[,,] A = new int[3, 3, 3];

        // Введення елементів з клавіатури
        public virtual void InputMatrix()
        {
            Console.WriteLine("Введіть елементи тривимірної матриці 3x3x3:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        Console.Write($"A[{i},{j},{k}] = ");
                        A[i, j, k] = int.Parse(Console.ReadLine());
                    }
                }
            }
        }

        // Заповнення випадковими числами
        public virtual void RandomMatrix()
        {
            Random rnd = new Random();

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        A[i, j, k] = rnd.Next(1, 100);
                    }
                }
            }
        }

        // Пошук мінімального елемента
        public virtual int FindMin()
        {
            int min = A[0, 0, 0];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (A[i, j, k] < min)
                            min = A[i, j, k];
                    }
                }
            }

            return min;
        }

        // Виведення матриці
        public virtual void PrintMatrix()
        {
            Console.WriteLine("Тривимірна матриця:");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nШар {i + 1}:");

                for (int j = 0; j < 3; j++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        Console.Write(A[i, j, k] + "\t");
                    }
                    Console.WriteLine();
                }
            }
        }
    }

    // Похідний клас - двовимірна матриця
    class Matrix2D : Matrix3D
    {
        private int[,] B = new int[3, 3];

        // Перевантаження введення
        public override void InputMatrix()
        {
            Console.WriteLine("Введіть елементи двовимірної матриці 3x3:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"B[{i},{j}] = ");
                    B[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        // Перевантаження генерації випадкових чисел
        public override void RandomMatrix()
        {
            Random rnd = new Random();

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    B[i, j] = rnd.Next(1, 100);
                }
            }
        }

        // Перевантаження пошуку мінімуму
        public override int FindMin()
        {
            int min = B[0, 0];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (B[i, j] < min)
                        min = B[i, j];
                }
            }

            return min;
        }

        // Виведення матриці
        public override void PrintMatrix()
        {
            Console.WriteLine("Двовимірна матриця:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(B[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Об'єкт тривимірної матриці
            Matrix3D matrix3D = new Matrix3D();
            matrix3D.RandomMatrix();
            matrix3D.PrintMatrix();

            Console.WriteLine($"\nМінімальний елемент 3D матриці: {matrix3D.FindMin()}");

            Console.WriteLine("\n----------------------------------\n");

            // Об'єкт двовимірної матриці
            Matrix2D matrix2D = new Matrix2D();
            matrix2D.RandomMatrix();
            matrix2D.PrintMatrix();

            Console.WriteLine($"\nМінімальний елемент 2D матриці: {matrix2D.FindMin()}");

            Console.ReadKey();
        }
    }
}