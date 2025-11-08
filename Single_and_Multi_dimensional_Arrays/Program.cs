using System;

namespace ArraysAndMatrices
{
    class ArraysMatrices
    {
        public static void Main(string[] args)
        {
            int[] arr = { 5, 1, 4, 2, 8, 0, -3 };
            Console.WriteLine("Original: " + string.Join(", ", arr));
            BubbleSort(arr);
            Console.WriteLine("Bubble-sorted: " + string.Join(", ", arr));
            Console.WriteLine();

            int[,] mat2d = {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            int[] rowMajor = ToRowMajor(mat2d);
            int[] colMajor = ToColMajor(mat2d);
            Console.WriteLine("Row-major 1D: " + string.Join(", ", rowMajor));
            Console.WriteLine("Col-major 1D: " + string.Join(", ", colMajor));
            Console.WriteLine();

            int[,] A = {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };
            int[,] B = {
                { 7, 8 },
                { 9, 10 },
                { 11, 12 }
            };
            int[,] C = Multiply(A, B);
            Console.WriteLine("Matrix C = A x B:");
            PrintMatrix(C);
        }

        public static void BubbleSort(int[] a)
        {
            int n = a.Length;
            bool swapped;
            do
            {
                swapped = false;
                for (int i = 1; i < n; i++)
                {
                    if (a[i - 1] > a[i])
                    {
                        int tmp = a[i - 1];
                        a[i - 1] = a[i];
                        a[i] = tmp;
                        swapped = true;
                    }
                }
                n--;
            } while (swapped);
        }

        public static int[] ToRowMajor(int[,] m)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1);
            int[] res = new int[rows * cols];
            int k = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    res[k++] = m[i, j];
            return res;
        }

        public static int[] ToColMajor(int[,] m)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1);
            int[] res = new int[rows * cols];
            int k = 0;
            for (int j = 0; j < cols; j++)
                for (int i = 0; i < rows; i++)
                    res[k++] = m[i, j];
            return res;
        }

        public static int[,] Multiply(int[,] A, int[,] B)
        {
            int rA = A.GetLength(0), cA = A.GetLength(1);
            int rB = B.GetLength(0), cB = B.GetLength(1);
            if (cA != rB) throw new ArgumentException("Invalid dimensions for multiplication");

            int[,] C = new int[rA, cB];
            for (int i = 0; i < rA; i++)
                for (int j = 0; j < cB; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < cA; k++)
                        sum += A[i, k] * B[k, j];
                    C[i, j] = sum;
                }
            return C;
        }

        public static void PrintMatrix(int[,] M)
        {
            int r = M.GetLength(0), c = M.GetLength(1);
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                    Console.Write(M[i, j] + (j + 1 < c ? " " : ""));
                Console.WriteLine();
            }
        }
    }
}
