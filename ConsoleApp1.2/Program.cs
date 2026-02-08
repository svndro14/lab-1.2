using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab_Functions_Procedures_Variant3
{
    class Program
    {
        static string logFile = "variant3_log.txt";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            ShowWelcomeMessage();
            LogToFile("Программа запущена (вариант 3)");

            bool running = true;
            while (running)
            {
                ShowMenu();
                string command = Console.ReadLine()?.Trim() ?? "";

                try
                {
                    switch (command)
                    {
                        case "1":
                            CheckPrimeNumber();
                            break;

                        case "2":
                            CalculateGCDOfTwo();
                            break;

                        case "3":
                            CountVowelsInString();
                            break;

                        case "4":
                            PrintMultiplesInRange();
                            break;

                        case "5":
                            DrawTextFrame();
                            break;

                        case "6":
                            ShowHistory();
                            break;

                        case "7":
                            ClearHistory();
                            break;

                        case "8":
                            ShowHelp();
                            break;

                        case "9":
                            Console.WriteLine("\nСпасибо за использование программы! До свидания!");
                            LogToFile("Программа завершена");
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Неизвестная команда. Введите '8' для справки.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Console.ResetColor();
                    LogToFile($"ОШИБКА: {ex.Message}");
                }

                if (running)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey(true);
                }
            }
        }

        // ────────────────────────────────────────────────
        // Приветствие и меню
        // ────────────────────────────────────────────────

        static void ShowWelcomeMessage()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("   ЛАБОРАТОРНАЯ РАБОТА: ФУНКЦИИ И ПРОЦЕДУРЫ   ");
            Console.WriteLine("               ВАРИАНТ 3                     ");
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("Добро пожаловать!");
            Console.WriteLine("Программа демонстрирует работу функций и процедур.");
            Console.WriteLine("Введите '8' для просмотра всех возможностей.");
            Console.WriteLine("═══════════════════════════════════════════════════\n");
            Console.WriteLine("Нажмите любую клавишу для начала...");
            Console.ReadKey(true);
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("                   ГЛАВНОЕ МЕНЮ                   ");
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine(" ФУНКЦИИ (возвращают значение):");
            Console.WriteLine(" 1  →  Проверить, является ли число простым");
            Console.WriteLine(" 2  →  Найти НОД двух чисел");
            Console.WriteLine(" 3  →  Подсчитать количество гласных в строке");
            Console.WriteLine();
            Console.WriteLine(" ПРОЦЕДУРЫ (выполняют действия):");
            Console.WriteLine(" 4  →  Вывести числа от A до B, кратные C");
            Console.WriteLine(" 5  →  Нарисовать рамку вокруг текста");
            Console.WriteLine();
            Console.WriteLine(" ДОПОЛНИТЕЛЬНО:");
            Console.WriteLine(" 6  →  Показать историю операций");
            Console.WriteLine(" 7  →  Очистить историю");
            Console.WriteLine(" 8  →  Справка (HELP)");
            Console.WriteLine(" 9  →  Выход");
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.Write("Введите номер команды → ");
        }

        static void ShowHelp()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("                     СПРАВКА                       ");
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("1. Проверка простого числа");
            Console.WriteLine("   Простое — делится только на 1 и на себя");
            Console.WriteLine();
            Console.WriteLine("2. НОД двух чисел (алгоритм Евклида)");
            Console.WriteLine();
            Console.WriteLine("3. Количество гласных букв (русские + английские)");
            Console.WriteLine("   а, е, ё, и, о, у, ы, э, ю, я + a,e,i,o,u,y");
            Console.WriteLine();
            Console.WriteLine("4. Вывод чисел в диапазоне, делящихся на заданное");
            Console.WriteLine();
            Console.WriteLine("5. Рамка вокруг текста заданной ширины и высоты");
            Console.WriteLine();
            Console.WriteLine("Логи сохраняются в файл: " + logFile);
            Console.WriteLine("═══════════════════════════════════════════════════");
        }

        // ────────────────────────────────────────────────
        // ФУНКЦИИ (возвращают значение)
        // ────────────────────────────────────────────────

        static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
                if (n % i == 0) return false;

            return true;
        }

        static int FindGCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        static int CountVowels(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;

            string vowels = "аеёиоуыэюяaeiouyAEIOUYАЕЁИОУЫЭЮЯ";
            int count = 0;

            foreach (char c in text)
                if (vowels.Contains(c)) count++;

            return count;
        }

        // ────────────────────────────────────────────────
        // ПРОЦЕДУРЫ (void)
        // ────────────────────────────────────────────────

        static void PrintMultiplesInRange()
        {
            Console.Clear();
            Console.WriteLine("Вывод чисел от A до B, кратных C");
            Console.WriteLine("═══════════════════════════════════");

            Console.Write("A (начало)   → ");
            if (!int.TryParse(Console.ReadLine(), out int a)) { Console.WriteLine("Некорректное число"); return; }

            Console.Write("B (конец)    → ");
            if (!int.TryParse(Console.ReadLine(), out int b)) { Console.WriteLine("Некорректное число"); return; }

            Console.Write("C (делитель) → ");
            if (!int.TryParse(Console.ReadLine(), out int c) || c == 0) { Console.WriteLine("Некорректный делитель"); return; }

            int start = Math.Min(a, b);
            int end = Math.Max(a, b);

            Console.WriteLine($"\nЧисла от {start} до {end}, кратные {c}:");
            bool found = false;

            for (int i = start; i <= end; i++)
            {
                if (i % c == 0)
                {
                    Console.Write(i + " ");
                    found = true;
                }
            }

            if (!found) Console.WriteLine("(таких чисел нет)");
            else Console.WriteLine();

            LogToFile($"Вывод кратных: {start}..{end} шаг {c}");
        }

        static void DrawTextFrame()
        {
            Console.Clear();
            Console.WriteLine("Рисование рамки вокруг текста");
            Console.WriteLine("══════════════════════════════");

            Console.Write("Текст для рамки → ");
            string text = Console.ReadLine() ?? "Без текста";

            Console.Write("Ширина рамки (мин. " + (text.Length + 4) + ") → ");
            if (!int.TryParse(Console.ReadLine(), out int width) || width < text.Length + 4)
                width = text.Length + 6;

            Console.Write("Высота рамки (мин. 3) → ");
            if (!int.TryParse(Console.ReadLine(), out int height) || height < 3)
                height = 3;

            // Рисуем рамку
            Console.Write("╔");
            for (int i = 0; i < width - 2; i++) Console.Write("═");
            Console.WriteLine("╗");

            int contentHeight = height - 2;
            int textRow = contentHeight / 2;

            for (int row = 0; row < contentHeight; row++)
            {
                Console.Write("║");

                if (row == textRow)
                {
                    int leftPad = (width - 2 - text.Length) / 2;
                    for (int p = 0; p < leftPad; p++) Console.Write(" ");
                    Console.Write(text);
                    for (int p = 0; p < width - 2 - text.Length - leftPad; p++) Console.Write(" ");
                }
                else
                {
                    for (int i = 0; i < width - 2; i++) Console.Write(" ");
                }

                Console.WriteLine("║");
            }

            Console.Write("╚");
            for (int i = 0; i < width - 2; i++) Console.Write("═");
            Console.WriteLine("╝");

            LogToFile($"Нарисована рамка: текст='{text}', размер {width}x{height}");
        }

        // ────────────────────────────────────────────────
        // Интерактивные пункты меню (функции + процедуры)
        // ────────────────────────────────────────────────

        static void CheckPrimeNumber()
        {
            Console.Clear();
            Console.WriteLine("Проверка простого числа");
            Console.WriteLine("═══════════════════════");

            Console.Write("Введите число → ");
            if (int.TryParse(Console.ReadLine(), out int n))
            {
                bool prime = IsPrime(n);
                Console.WriteLine($"\nЧисло {n} → {(prime ? "простое" : "не простое")}");
                LogToFile($"Проверка простоты: {n} → {(prime ? "простое" : "составное")}");
            }
            else
            {
                Console.WriteLine("Некорректное число");
            }
        }

        static void CalculateGCDOfTwo()
        {
            Console.Clear();
            Console.WriteLine("Поиск НОД двух чисел");
            Console.WriteLine("════════════════════");

            Console.Write("Первое число → ");
            if (!int.TryParse(Console.ReadLine(), out int a)) { Console.WriteLine("Ошибка ввода"); return; }

            Console.Write("Второе число → ");
            if (!int.TryParse(Console.ReadLine(), out int b)) { Console.WriteLine("Ошибка ввода"); return; }

            int gcd = FindGCD(a, b);
            Console.WriteLine($"\nНОД({a}, {b}) = {gcd}");
            LogToFile($"НОД({a}, {b}) = {gcd}");
        }

        static void CountVowelsInString()
        {
            Console.Clear();
            Console.WriteLine("Подсчёт гласных букв в строке");
            Console.WriteLine("═════════════════════════════");

            Console.Write("Введите строку → ");
            string text = Console.ReadLine() ?? "";

            int count = CountVowels(text);
            Console.WriteLine($"\nВ строке «{text}» найдено гласных: {count}");
            LogToFile($"Гласные в строке «{text}»: {count}");
        }

        // ────────────────────────────────────────────────
        // Логирование
        // ────────────────────────────────────────────────

        static void LogToFile(string message)
        {
            try
            {
                string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string entry = $"[{time}] {message}";
                File.AppendAllText(logFile, entry + Environment.NewLine);
            }
            catch { /* тихо игнорируем ошибку записи */ }
        }

        static void ShowHistory()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("               ИСТОРИЯ ОПЕРАЦИЙ                  ");
            Console.WriteLine("═══════════════════════════════════════════════════");

            if (!File.Exists(logFile))
            {
                Console.WriteLine("История пуста.");
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(logFile);
                if (lines.Length == 0)
                {
                    Console.WriteLine("История пуста.");
                }
                else
                {
                    foreach (string line in lines)
                        Console.WriteLine(line);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения лога: {ex.Message}");
            }
        }

        static void ClearHistory()
        {
            Console.Clear();
            Console.WriteLine("Очистка истории операций");
            Console.WriteLine("════════════════════════");

            if (File.Exists(logFile))
            {
                try
                {
                    File.Delete(logFile);
                    Console.WriteLine("История успешно очищена.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Файл истории не найден.");
            }
        }
    }
}