using System;
using System.Collections.Generic;
using System.Diagnostics;

public partial class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Performance Comparison: MyDynamicArray vs. List<T>---");

        //Test Adding Elements
        TestAddPerformance(10000);
        TestAddPerformance(100000);
        TestAddPerformance(1000000);

        Console.WriteLine("\n--- Test Access Performance ---");
        // Populate lists for access test
        List<int> listForAccess = new List<int>();
        MyDynamicArray<int> myArrayForAccess = new MyDynamicArray<int>();
        for (int i = 0; i < 1000000; i++)
        {
            listForAccess.Add(i);
            myArrayForAccess.Add(i);
        }
        TestAccessPerformance(listForAccess, myArrayForAccess, 100000); // Added accessCount
    }

    public static void TestAddPerformance(int count)
    {
        Stopwatch stopwatch = new Stopwatch();

        // Test List<T>
        List<int> list = new List<int>();
        stopwatch.Start();
        for (int i = 0; i < count; i++)
        {
            list.Add(i);
        }
        stopwatch.Stop();
        Console.WriteLine($"List<T> Add {count} elements: {stopwatch.ElapsedMilliseconds} ms");

        // Test MyDynamicArray
        MyDynamicArray<int> myArray = new MyDynamicArray<int>();
        stopwatch.Restart();
        for (int i = 0; i < count; i++)
        {
            myArray.Add(i);
        }
        stopwatch.Stop();
        Console.WriteLine($"MyDynamicArray Add {count} elements: {stopwatch.ElapsedMilliseconds} ms");
    }

    public static void TestAccessPerformance(List<int> list, MyDynamicArray<int> myArray, int accessCount)
    {
        Random rand = new Random();

        // Test List<T> Access
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < accessCount; i++)
        {
            int index = rand.Next(0, list.Count);
            int value = list[index];
        }
        stopwatch.Stop();
        Console.WriteLine($"List<T> Access {accessCount} random elements: {stopwatch.ElapsedMilliseconds} ms");

        // Test MyDynamicArray Access
        stopwatch.Restart();
        for (int i = 0; i < accessCount; i++)
        {
            int index = rand.Next(0, myArray.Count);
            int value = myArray[index]; // Corrected access
        }
        stopwatch.Stop();
        Console.WriteLine($"MyDynamicArray Access {accessCount} random elements: {stopwatch.ElapsedMilliseconds} ms");
    }

    // Improved MyDynamicArray <T> implementation
    public class MyDynamicArray<T>
    {
        private T[] _array;
        private int _count;
        private const int InitialCapacity = 4;

        public MyDynamicArray()
        {
            _array = new T[InitialCapacity];
            _count = 0;
        }

        public int Count => _count;
        public int Capacity => _array.Length;
        public void Add(T item)
        {
            if (_count == _array.Length)
            {
                Resize();
            }
            _array[_count++] = item;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Index out of bounds");
                }
                return _array[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Index out of bounds");
                }
                _array[index] = value;
            }
        }


        private void Resize()
        {
            int newCapacity = _array.Length * 2;
            T[] newArray = new T[newCapacity];
            Array.Copy(_array, newArray, _count);
            _array = newArray;
        }
    }
}