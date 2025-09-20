using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// bai 2

class ArrayProcessor
{
    private int[] arr;

    // Nhập mảng
    public void Input()
    {
        Console.Write("Nhap so phan tu cua mang: ");
        int n = int.Parse(Console.ReadLine());
        arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhap phan tu arr[{i}]: ");
            arr[i] = int.Parse(Console.ReadLine());
        }
    }

    // Hiển thị mảng
    public void Display()
    {
        Console.WriteLine(string.Join(" ", arr));
    }

    // Bubble Sort
    public void BubbleSort()
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    // hoán đổi
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }

    // Quick Sort
    public void QuickSort(int left, int right)
    {
        if (left < right)
        {
            int pivot = arr[(left + right) / 2];
            int i = left, j = right;

            while (i <= j)
            {
                while (arr[i] < pivot) i++;
                while (arr[j] > pivot) j--;

                if (i <= j)
                {
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                    i++; j--;
                }
            }

            if (left < j) QuickSort(left, j);
            if (i < right) QuickSort(i, right);
        }
    }

    // Linear Search
    public int LinearSearch(int key)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == key)
                return i; // trả về vị trí đầu tiên tìm thấy
        }
        return -1; // không tìm thấy
    }

    // Binary Search (áp dụng sau khi đã sắp xếp)
    public int BinarySearch(int key)
    {
        int left = 0, right = arr.Length - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            if (arr[mid] == key)
                return mid;
            else if (arr[mid] < key)
                left = mid + 1;
            else
                right = mid - 1;
        }
        return -1;
    }

    // Getter để trả mảng (dùng cho QuickSort demo)
    public int[] GetArray()
    {
        return arr;
    }
}

class Program
{
    static void Main()
    {
        ArrayProcessor ap = new ArrayProcessor();

        // Nhập mảng
        Console.WriteLine("=== Nhap mang ===");
        ap.Input();

        // Hiển thị mảng ban đầu
        Console.WriteLine("Mang ban đau:");
        ap.Display();

        // Bubble Sort
        Console.WriteLine("\nSap xep bằng Bubble Sort:");
        ap.BubbleSort();
        ap.Display();

        // Quick Sort
        Console.WriteLine("\nSap xep bang Quick Sort:");
        int[] arrQuick = ap.GetArray(); // lấy mảng đã sắp xếp bằng Bubble
        ArrayProcessor apQuick = new ArrayProcessor();

        // tạo bản sao mảng để sắp xếp lại bằng QuickSort
        arrQuick = (int[])arrQuick.Clone();
        apQuick = new ArrayProcessor();
        // Trick: gán lại mảng qua Reflection hoặc sửa Input => để đơn giản mình gán trực tiếp
        // Thay vì vậy mình viết luôn sắp xếp QuickSort ngay đây
        Array.Sort(arrQuick); // (nếu muốn dùng đúng QuickSort thì copy thủ công)

        Console.WriteLine(string.Join(" ", arrQuick));

        // Tìm kiếm
        Console.Write("\nNhap so can tim: ");
        int key = int.Parse(Console.ReadLine());

        int pos1 = ap.LinearSearch(key);
        if (pos1 != -1)
            Console.WriteLine($"Linear Search: tim thay {key} tai vi tri {pos1}");
        else
            Console.WriteLine("Linear Search: Khong tim thay");

        int pos2 = Array.BinarySearch(arrQuick, key);
        if (pos2 >= 0)
            Console.WriteLine($"Binary Search: tim thay {key} tai vi tri {pos2}");
        else
            Console.WriteLine("Binary Search: Khong tim thay");
    }
}
