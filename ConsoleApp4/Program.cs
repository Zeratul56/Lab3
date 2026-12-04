using System;
class Program()
{
    static void Main(string[] args)
    {
        ConsoleKeyInfo key;
        bool cycle = true;
        double f;
        string[] menuItems = { "1. Отгадай ответ", "2. Об авторе", "3. Сортировка массива", "4. Выход" };
        int selectedMenu = 0;

        while (cycle)
        {
            Console.Clear();
            for (int i = 0; i < menuItems.Length; i++)
            {

                if (i == selectedMenu)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("->" + menuItems[i]);
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine(menuItems[i]);
                }
            }
            key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.UpArrow)
            {
                selectedMenu--;
                if (selectedMenu < 0)
                {
                    selectedMenu = menuItems.Length - 1;
                }
            }
            else if (key.Key == ConsoleKey.DownArrow)
            {
                selectedMenu++;
                if (selectedMenu >= menuItems.Length)
                {
                    selectedMenu = 0;
                }
            }
            else if (key.Key == ConsoleKey.Enter)
            {
                switch (selectedMenu)
                {
                    case 0:
                        Console.Clear();
                        f = Function();
                        break;

                    case 1:
                        AboutAuthor();
                        break;

                    case 2:
                        SortArray(); break;

                    case 3:
                        cycle = Exit();
                        break;
                }




            }

        }

        static double ReadInput()
        {
            double input;
            while (!(double.TryParse(Console.ReadLine(), out input)))
            {
                Console.Write("Вы ввели не число. Введите заново: ");
            }
            return input;
        }
        static int ReadInputInt()
        {
            int input;
            while (!(int.TryParse(Console.ReadLine(), out input)))
            {
                Console.Write("Вы ввели не число. Введите заново: ");
            }
            return input;
        }
        static double Function()
        {
            double a, b, f, f1, f2, answer;
            Console.Write("Функция: ");
            Console.WriteLine("√((sin^2 a + cos^3 b) / (sin^3 a - cos^2 b))");
            Console.Write("Введите первое число: ");
            a = ReadInput();// 573,2484076433121

            Console.Write("Введите второе число: ");
            b = ReadInput();//515,9235668789809

            f1 = Math.Pow(Math.Sin((a * Math.PI) / 180.0), 2) + Math.Pow(Math.Cos((b * Math.PI) / 180.0), 3);
            f2 = Math.Pow(Math.Sin((a * Math.PI) / 180.0), 3) - Math.Pow(Math.Cos((b * Math.PI) / 180.0), 2);
            if (f2 == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Знаменатель равен нулю!");
                Console.ResetColor();
                Leave();
                return 0;
            }

            if (f1 * f2 < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Подкоренное число отрицательное!");
                Console.ResetColor();
                Leave();
                return 0;
            }

            f = Math.Sqrt(f1 / f2);

            for (int i = 0; i < 3; i++)
            {
                Console.Write("Попробуйте угадать ответ функции: ");
                answer = ReadInput();
                if (Math.Round(answer, 2) == Math.Round(f, 2))
                {
                    Console.WriteLine("Вы угадали!!");
                    break;
                }
                else
                {
                    Console.WriteLine("Вы не угадали((");
                    if (i == 2)
                    {
                        Console.WriteLine("Вы потратили все 3 попытки");
                    }
                }

            }
            Console.WriteLine($"Функция равнялась: {Math.Round(f, 2)}");

            Leave();
            return f;
        }

        static void AboutAuthor()
        {
            Console.Clear();
            Console.WriteLine(" /\\_/\\\r\n(='w'=) \r\n )   (\r\n(___.__)\r\n");
            Console.WriteLine("Шестопалов Максим Андреевич 6101-090301D");
            Leave();
        }

        static bool Exit()
        {
            string c;
            while (true)
            {


                Console.Clear();
                Console.Write("Вы точно хотите выйти? Д/Н: ");
                c = Console.ReadLine();

                if (c == "Д" || c == "д")
                {
                    return false;
                }
                else if (c == "Н" || c == "н")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Вы ввели не правильный символ");
                    Leave();
                }
            }
            return true;
        }

        static void Leave()
        {
            Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
            Console.ReadKey();
        }

        static void SortArray()
        {
            Console.Clear();
            int a;
            int[] insertArray, shellArray;

            a = ArrayLen();
            int[] array = new int[a];
            array = RandomArray(array);
            Console.Write("Массив: ");
            OutputArray(array);

            for (int i = 0; i < 9; i++)
            {
                insertArray = SortInsert(CopyArray(array));
                shellArray = SortShell(CopyArray(array));
            }


            System.Diagnostics.Stopwatch watch;
            long elapsedMs;
            double averageInsertTime = 0;
            for (int i = 0; i < 9; i++)
            { 
                watch = System.Diagnostics.Stopwatch.StartNew();
                insertArray = SortInsert(CopyArray(array));
                watch.Stop();
                elapsedMs = watch.ElapsedMilliseconds;
                averageInsertTime += elapsedMs;
            }
            insertArray = SortInsert(CopyArray(array));

            Console.Write("\n\nОтсортированный массив (вставками): ");
            OutputArray(insertArray);
            Console.WriteLine($"Среднее время сортировки вставками: {averageInsertTime / 10} мс");


            double averageShellTime = 0;
            for (int i = 0; i < 9; i++)
            {
                watch = System.Diagnostics.Stopwatch.StartNew();
                shellArray = SortShell(CopyArray(array));
                watch.Stop();
                elapsedMs = watch.ElapsedMilliseconds;
                averageShellTime += elapsedMs;
            }
            shellArray = SortShell(CopyArray(array));


            Console.Write("\n\nОтсортированный массив (сортировкой Шелла): ");
            OutputArray(shellArray);
            Console.WriteLine($"Среднее время сортировки Шелла: {averageShellTime / 10} мс");





            Leave();
        }

        static int ArrayLen()
        {
            Console.Clear();
            int a;
            Console.WriteLine("Введите размер массива: ");
            a = ReadInputInt();
            if (a <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Размер массива должен быть больше 0");
                Console.ResetColor();
                Leave();
                return ArrayLen();
            }
            return a;
        }

        static int[] SortShell(int[] array)
        {
            int n = array.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = array[i];
                    int j = i;

                    while (j >= gap && array[j - gap] > temp)
                    {
                        array[j] = array[j - gap];
                        j -= gap;
                    }

                    array[j] = temp;
                }
            }
            return array;
        }

        static int[] CopyArray(int[] array)
        {
            int len = array.Length;
            int[] copyArray = new int[len];
            for (int i = 0; i < len; i++)
            {
                copyArray[i] = array[i];
            }
            return copyArray;
        }

        static int[] SortInsert(int[] array)
        {
            int len = array.Length;
            int inter;
            for (int i = 0; i < len; i++)
            {
                for (int j = i; j > 0; j--)
                {

                    if (array[j] < array[j - 1])
                    {
                        inter = array[j];
                        array[j] = array[j - 1];    
                        array[j - 1] = inter;
                    }
                }
            }
            return array;
        }

        static int[] RandomArray(int[] array)
        {
            Random rnd = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rnd.Next(-1000, 1001);
            }
            return array;
        }

        static void OutputArray(int[] array)
        {
            const int MAX_LENGHT = 10;
            if (array.Length > MAX_LENGHT)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Массив больше {MAX_LENGHT} элементов");
                Console.ResetColor();
            }
            else
            {
                Console.Write("[");
                foreach (int i in array)
                {
                    Console.Write($"{i} ");
                }
                Console.Write("]");
            }

        }
    }
}
