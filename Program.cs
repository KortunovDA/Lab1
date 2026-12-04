using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace Lab1
{
    internal class Program
    {
        static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "input.txt");

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Алгоритмы и структуры данных. Задание 1, вариант 17");
            Console.WriteLine("Выполнил: Кортунов Д.А., группа ИСз-256у");
            Console.WriteLine("Файл: " + FilePath);
            while (true)
            {
                Console.WriteLine("\n1 — обработать файл; 2 — ввести числа; 3 — заполнить случайно; 0 — выход");
                Console.Write("Выбор: ");
                string? choice = Console.ReadLine();
                if (choice == null || choice == "0") return;
                try
                {
                    switch (choice)
                    {
                        case "1": ProcessFile(); break;
                        case "2":
                            Console.WriteLine("Введите целые числа через пробел (пустая строка допустима):");
                            string? line = Console.ReadLine();
                            if (line == null) return;
                            int[] manual = ParseNumbers(line);
                            File.WriteAllText(FilePath, string.Join(" ", manual));
                            ProcessFile();
                            break;
                        case "3":
                            Console.Write("Количество чисел (0–1000): ");
                            if (!int.TryParse(Console.ReadLine(), out int count) || count < 0 || count > 1000)
                            {
                                Console.WriteLine("Недопустимое количество."); break;
                            }
                            int[] random = new int[count];
                            for (int i = 0; i < count; i++) random[i] = Random.Shared.Next(-2000, 2001);
                            File.WriteAllText(FilePath, string.Join(" ", random));
                            ProcessFile();
                            break;
                        default: Console.WriteLine("Неизвестный пункт меню."); break;
                    }
                }
                catch (IOException ex) { Console.WriteLine("Ошибка файла: " + ex.Message); }
                catch (UnauthorizedAccessException ex) { Console.WriteLine("Ошибка доступа: " + ex.Message); }
                catch (FormatException ex) { Console.WriteLine(ex.Message); }
            }
        }

        static int[] ParseNumbers(string text)
        {
            string[] parts = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            int[] numbers = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out numbers[i]) || numbers[i] < -2000 || numbers[i] > 2000)
                    throw new FormatException($"Недопустимое значение №{i + 1}: {parts[i]}. Требуется целое число от -2000 до 2000.");
            }
            return numbers;
        }

        static void ProcessFile()
        {
            int[] source = ParseNumbers(File.ReadAllText(FilePath));
            Console.WriteLine("Исходная последовательность: " + Show(source));
            if (source.Length == 0) { Console.WriteLine("Исходная последовательность пуста."); return; }
            List<int> negative = new List<int>();
            foreach (int value in source) if (value < 0) negative.Add(value);
            int[] ascending = negative.ToArray();
            int[] descending = (int[])ascending.Clone();
            int n = ascending.Length;
            Console.WriteLine("Отрицательные элементы: " + Show(ascending));
            if (n == 0) { Console.WriteLine("Нет элементов для сортировки; C/N и M/N не определены."); return; }
            long binaryComparisons = BinaryInsertionSort(ascending);
            InsertionSort(descending, out long c, out long m);
            Console.WriteLine("Бинарная сортировка (возрастание): " + Show(ascending));
            Console.WriteLine("Сортировка вставками (убывание): " + Show(descending));
            Console.WriteLine($"N = {n}; C = {c}; M = {m}");
            Console.WriteLine($"C/N = {(double)c / n:F3}; M/N = {(double)m / n:F3}");
            Console.WriteLine($"Сравнений бинарной сортировки: {binaryComparisons}");
            // Убывающий массив — пример худшего случая для поиска верхней границы.
            int[] worst = new int[n];
            for (int i = 0; i < n; i++) worst[i] = n - i;
            long worstActual = BinaryInsertionSort(worst);
            Console.WriteLine($"Худший случай: {WorstComparisons(n)} сравнений (расчёт), {worstActual} (опыт).");
        }

        static string Show(int[] a) => a.Length == 0 ? "(пусто)" : string.Join(" ", a);

        // Простая сортировка вставками посредством обменов соседних элементов.
        static void InsertionSort(int[] a, out long c, out long m)
        {
            c = 0; m = 0;
            for (int i = 1; i < a.Length; i++)
            {
                int j = i;
                while (j > 0)
                {
                    c++;
                    if (a[j - 1] >= a[j]) break;
                    int temp = a[j - 1];
                    a[j - 1] = a[j];
                    a[j] = temp;
                    m++;
                    j--;
                }
            }
        }

        // Бинарный поиск позиции вставки (после равных элементов), затем сдвиг.
        static long BinaryInsertionSort(int[] a)
        {
            long c = 0;
            for (int i = 1; i < a.Length; i++)
            {
                int key = a[i];
                int left = 0, right = i;
                while (left < right)
                {
                    int mid = left + (right - left) / 2;
                    c++;
                    if (key < a[mid]) right = mid;
                    else left = mid + 1;
                }
                for (int j = i; j > left; j--) a[j] = a[j - 1];
                a[left] = key;
            }
            return c;
        }

        // Для префикса длины i максимум равен floor(log2(i)) + 1.
        static long WorstComparisons(int n)
        {
            long total = 0;
            for (int i = 1; i < n; i++)
                for (int k = i; k > 0; k /= 2) total++;
            return total;
        }
    }
}
