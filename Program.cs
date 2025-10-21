
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

internal class Program
{
      //1.
      private static void Main(string[] args)
      {

          int dong4 = 2, cot4 = 2, dong5 = 2, cot5 = 2;

          Array ar4 = Array.CreateInstance(typeof(int), dong4, cot4);
          Array ar5 = Array.CreateInstance(typeof(int), dong5, cot5);

          FillMatrix(ar4);
          FillMatrix(ar5);

          Console.OutputEncoding = System.Text.Encoding.UTF8;
          Console.WriteLine("Ma trận ar4:");
          PrintMatrix(ar4);
          Console.WriteLine("\nMa trận ar5:");
          PrintMatrix(ar5);

          Stopwatch sw = Stopwatch.StartNew();
          Array result = MultiplyMatrix(ar4, ar5);
          sw.Stop();
          Console.WriteLine($"\nThời gian nhân ma trận: {sw.ElapsedMilliseconds} ms");

          Console.WriteLine("\nMa trận kết quả:");
          PrintMatrix(result);

          sw.Restart();
          Array upper = ToUpperTriangle(result);
          sw.Stop();

          Console.WriteLine($"\nThời gian chuyển thành tam giác trên: {sw.ElapsedMilliseconds} ms");
          Console.WriteLine("\nMa trận tam giác trên:");
          PrintMatrix(upper);
      }

      static void FillMatrix(Array ar)
      {
          Random rnd = new Random();
          for (int i = ar.GetLowerBound(0); i <= ar.GetUpperBound(0); i++)
              for (int j = ar.GetLowerBound(1); j <= ar.GetUpperBound(1); j++)
                  ar.SetValue(rnd.Next(1, 10), i, j);
      }

      static Array MultiplyMatrix(Array ar4, Array ar5)
      {
          int dong4 = ar4.GetLength(0);
          int cot4 = ar4.GetLength(1);
          int dong5 = ar5.GetLength(0);
          int cot5 = ar5.GetLength(1);

          if (cot4 != dong5)
              throw new Exception("Số cột ma trận ar4 phải bằng số dòng ma trận ar5");

          Array result = Array.CreateInstance(typeof(int), dong4, cot5);

          for (int i = 0; i < dong4; i++)
              for (int j = 0; j < cot5; j++)
              {
                  int sum = 0;
                  for (int k = 0; k < cot4; k++)
                      sum += (int)ar4.GetValue(i, k) * (int)ar5.GetValue(k, j);
                  result.SetValue(sum, i, j);
              }

          return result;
      }

      static void PrintMatrix(Array ar)
      {
          for (int i = ar.GetLowerBound(0); i <= ar.GetUpperBound(0); i++)
          {
              for (int j = ar.GetLowerBound(1); j <= ar.GetUpperBound(1); j++)
                  Console.Write($"{ar.GetValue(i, j),4}");
              Console.WriteLine();
          }
      }

      static Array ToUpperTriangle(Array ar)
      {
          int n = Math.Min(ar.GetLength(0), ar.GetLength(1));
          Array result = Array.CreateInstance(typeof(int), n, n);

          for (int i = 0; i < n; i++)
              for (int j = 0; j < n; j++)
              {
                  if (i <= j)
                      result.SetValue(ar.GetValue(i, j), i, j);
                  else
                      result.SetValue(0, i, j);
              }
          return result;
      }



  //2.

  public static void Run()
      {
          const int N = 100000;
          Random rnd = new Random();
          int[] arr = new int[N];
          for (int i = 0; i < N; i++)
              arr[i] = rnd.Next(1, 1000000);

          int[] arrCopy = (int[])arr.Clone();
          List<int> list = new List<int>(arr);
          ArrayList arrayList = new ArrayList(arr);

          Stopwatch sw = new Stopwatch();

          sw.Start();
          Array.Sort(arrCopy);
          sw.Stop();
          Console.WriteLine($"Array.Sort: {sw.ElapsedMilliseconds} ms");

          sw.Restart();
          list.Sort();
          sw.Stop();
          Console.WriteLine($"List.Sort: {sw.ElapsedMilliseconds} ms");

          sw.Restart();
          arrayList.Sort();
          sw.Stop();
          Console.WriteLine($"ArrayList.Sort: {sw.ElapsedMilliseconds} ms");
      }
  }
  

    //3.
    class MyArrayList
    {
        private object[] data;
        private int count;

        public MyArrayList(int capacity = 4)
        {
            data = new object[capacity];
            count = 0;
        }

        public int Count => count;

        public void Add(object value)
        {
            if (count == data.Length)
                Resize();
            data[count++] = value;
        }

        public object this[int index]
        {
            get => data[index];
            set => data[index] = value;
        }

        public bool Contains(object value)
        {
            for (int i = 0; i < count; i++)
                if (data[i].Equals(value))
                    return true;
            return false;
        }

        public void Sort()
        {
            Array.Sort(data, 0, count);
        }

        private void Resize()
        {
            Array newData = Array.CreateInstance(typeof(object), data.Length * 2);
            Array.Copy(data, newData, count);
            data = (object[])newData;
        }

        public void Print()
        {
            for (int i = 0; i < count; i++)
                Console.Write($"{data[i]} ");
            Console.WriteLine();
        }
    }

    class TestMyArrayList
    {
        public static void Run()
        {
            MyArrayList list = new MyArrayList();
            list.Add(5);
            list.Add(2);
            list.Add(9);
            list.Add(1);
            Console.Write("Trước khi sắp xếp: ");
            list.Print();

            list.Sort();
            Console.Write("Sau khi sắp xếp: ");
            list.Print();

            Console.WriteLine("Contains(9): " + list.Contains(9));
        }
    }







