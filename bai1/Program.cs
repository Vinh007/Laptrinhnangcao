using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai1
{
    internal class Program
    {
        public static int[,] NhapMaTran()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhap so dong: ");
            int dong = int.Parse(Console.ReadLine());
            Console.Write("Nhap so cot: ");
            int cot = int.Parse(Console.ReadLine());

            int[,] mt = new int[dong, cot];

            for (int i = 0; i < dong; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    Console.Write($"Nhap phan tu [{i},{j}]: ");
                    mt[i, j] = int.Parse(Console.ReadLine());
                }
            }
            return mt;
        }

        // Hàm hiển thị ma trận
        public static void HienThiMaTran(int[,] mt)
        {
            int dong = mt.GetLength(0);
            int cot = mt.GetLength(1);

            for (int i = 0; i < dong; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    Console.Write(mt[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        // Cộng hai ma trận
        public static int[,] CongMaTran(int[,] A, int[,] B)
        {
            int dong = A.GetLength(0);
            int cot = A.GetLength(1);

            int[,] C = new int[dong, cot];
            for (int i = 0; i < dong; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    C[i, j] = A[i, j] + B[i, j];
                }
            }
            return C;
        }

        // Nhân hai ma trận
        public static int[,] NhanMaTran(int[,] A, int[,] B)
        {
            int dongA = A.GetLength(0);
            int cotA = A.GetLength(1);
            int dongB = B.GetLength(0);
            int cotB = B.GetLength(1);

            if (cotA != dongB)
            {
                Console.WriteLine("Khong the nhan ma tran: so cot A ≠ so dong B.");
                return null;
            }

            int[,] C = new int[dongA, cotB];

            for (int i = 0; i < dongA; i++)
            {
                for (int j = 0; j < cotB; j++)
                {
                    C[i, j] = 0;
                    for (int k = 0; k < cotA; k++)
                    {
                        C[i, j] += A[i, k] * B[k, j];
                    }
                }
            }
            return C;
        }

        // Chuyển vị ma trận
        public static int[,] ChuyenVi(int[,] A)
        {
            int dong = A.GetLength(0);
            int cot = A.GetLength(1);
            int[,] B = new int[cot, dong];

            for (int i = 0; i < dong; i++)
                for (int j = 0; j < cot; j++)
                    B[j, i] = A[i, j];

            return B;
        }

        // Tìm max và min
        public static void TimMaxMin(int[,] A)
        {
            int dong = A.GetLength(0);
            int cot = A.GetLength(1);

            int max = A[0, 0];
            int min = A[0, 0];

            for (int i = 0; i < dong; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    if (A[i, j] > max) max = A[i, j];
                    if (A[i, j] < min) min = A[i, j];
                }
            }

            Console.WriteLine("Gia tri lon nhat: " + max);
            Console.WriteLine("Gia tri nho nhat: " + min);
        }

        // Hàm main demo
        static void Main(string[] args)
        {
            Console.WriteLine("=== Nhap ma tran A ===");
            int[,] A = NhapMaTran();
            Console.WriteLine("Ma tran A:");
            HienThiMaTran(A);

            Console.WriteLine("\n=== Nhap ma tran B ===");
            int[,] B = NhapMaTran();
            Console.WriteLine("Ma tran B:");
            HienThiMaTran(B);

            // Cộng ma trận
            if (A.GetLength(0) == B.GetLength(0) && A.GetLength(1) == B.GetLength(1))
            {
                Console.WriteLine("\nA + B =");
                int[,] C = CongMaTran(A, B);
                HienThiMaTran(C);
            }
            else
            {
                Console.WriteLine("\nKhong the cong: kich thuocc A và B khac nhau.");
            }

            // Nhân ma trận
            Console.WriteLine("\nA × B =");
            int[,] D = NhanMaTran(A, B);
            if (D != null) HienThiMaTran(D);

            // Chuyển vị
            Console.WriteLine("\nChuyen vi cua A:");
            int[,] At = ChuyenVi(A);
            HienThiMaTran(At);

            // Tìm min và max
            Console.WriteLine("\nTim max va min cua A:");
            TimMaxMin(A);
        }
    }
}
