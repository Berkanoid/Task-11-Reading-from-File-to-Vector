using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ZAD_11
{
    internal class Program
    {
        static void Main()
        {
            if (!File.Exists("input.txt"))
            {
                using (StreamWriter writer = new StreamWriter("input.txt"))
                {
                    writer.WriteLine("IP1: 192.168.0.1 IP2: 256.256.1.1 IP3: 10.0.0.5");
                    writer.WriteLine("Тест: 127.0.0.1 some 1.2.3.4.5 bad 8.8.8.8");
                }
                Console.WriteLine("Создан файл input.txt с примерными данными.\n");
            }
            string[] lines = File.ReadAllLines("input.txt");
            MyVector<string> allLines = new MyVector<string>(lines);
            MyVector<string> validIPs = new MyVector<string>();
            for (int i = 0; i < allLines.Size(); i++)
            {
                string[] words = allLines.Get(i).Split(' ', ',', ';', ':');

                for (int j = 0; j < words.Length; j++)
                {
                    string part = words[j];
                    if (IsValidIP(part))
                        validIPs.Add(part);
                }
            }
            Console.WriteLine("Корректные IP-адреса:\n");
            for (int i = 0; i < validIPs.Size(); i++)
                Console.WriteLine(validIPs.Get(i));
            using (StreamWriter writer = new StreamWriter("output.txt"))
            {
                for (int i = 0; i < validIPs.Size(); i++)
                    writer.WriteLine(validIPs.Get(i));
            }
            Console.WriteLine("\nРезультат записан в output.txt");
        }
        static bool IsValidIP(string s)
        {
            string[] parts = s.Split('.');
            if (parts.Length != 4) return false;
            for (int i = 0; i < 4; i++)
            {
                if (parts[i].Length == 0 || parts[i].Length > 3) return false;
                int num = 0;
                for (int j = 0; j < parts[i].Length; j++)
                {
                    char c = parts[i][j];
                    if (c < '0' || c > '9') return false;
                    num = num * 10 + (c - '0');
                }
                if (num < 0 || num > 255) return false;
            }
            return true;
        }
    }
    class MyVector<T>
    {
        private T[] data;
        private int count;
        private int grow;
        public MyVector(int capacity, int inc)
        {
            data = new T[capacity];
            grow = inc;
            count = 0;
        }
        public MyVector(int capacity)
        {
            data = new T[capacity];
            grow = 0;
            count = 0;
        }
        public MyVector()
            {
            data = new T[10];
            grow = 0;
            count = 0;
        }
        public MyVector(T[] a)
        {
            data = new T[a.Length];
            for (int i = 0; i < a.Length; i++) data[i] = a[i];
            count = a.Length;
            grow = 0;
        }
        public void Add(T e)
        {

            if (count == data.Length)
            {
                int newCap;
                if (grow > 0)
                    newCap = data.Length + grow;
                else
                    newCap = data.Length * 2;
                T[] tmp = new T[newCap];
                for (int i = 0; i < data.Length; i++)
                    tmp[i] = data[i];

                data = tmp;
            }
            data[count] = e;
            count++;
        }
        public int Size() => count;
        public T Get(int index)
        {
            if (index >= 0 && index < count)
                return data[index];
            return default(T);
        }
    }
}
