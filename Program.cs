using System.ComponentModel;
using System.Diagnostics;
namespace Lab_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool cycle = true;
            while (cycle)
            {
                Console.WriteLine("\nМеню: ");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход\n");
                Console.Write("Выберите цифру: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlayGame();
                        break;
                    case "2":
                        Author();
                        break;
                    case "3":
                        Sort();
                        break;
                    case "4":
                        if (Exit()) 
                            cycle = false;
                        break;
                    default:
                        Console.WriteLine("Нет такого пункта меню.");
                        break;
                }


             static void PlayGame()
                {
                    double a = ReadA();
                    double b = ReadB();
                    double result = Calculate(a, b);

                    GuessAnswer(result);
                }

             static double ReadA()
                {
                    Console.Write("Введите a:");
                    //отд
                    double a;
                    while (!double.TryParse(Console.ReadLine(), out a))
                    {
                        Console.WriteLine("Введите число!!!");
                    }
                    return a;
                }

             static double ReadB()
                {
                    //отд + косинус
                    double b = 0;
                    bool B_value = false;
                    //Добавить трайпарс и проверку косинуса

                    while (!B_value)
                    {
                        Console.Write("Введите b: ");

                        if (double.TryParse(Console.ReadLine(), out b))
                        {
                            double cosin = Math.Cos(b * Math.PI / 180);

                            if (cosin < 0)
                            {
                                Console.WriteLine("Значение косинуса под корнем не может быть отрицательным.");
                            }
                            else
                            {
                                B_value = true;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Введите число!!!");
                        }
                    }

                    return b;
                }


             static double Calculate(double a, double b)
                {
                    double firstPart = Math.Sin((3 * Math.PI / 4) + (a / 3));
                    double coss = Math.Sqrt(Math.Cos(b * Math.PI / 180));

                    double result = Math.Pow(firstPart, 2) + coss;
                    return Math.Round(result, 2);
                }

             static void GuessAnswer(double result)
                {
                    int attempts = 3;
                    bool guessed = false;

                    while (attempts > 0 && !guessed)
                    {
                        Console.Write($"Введите ответ (осталось {attempts} попыток): ");

                        if (double.TryParse(Console.ReadLine(), out double answer))
                        {
                            if (Math.Round(answer, 2) == result)
                            {
                                Console.WriteLine("Вы угадали!");
                                guessed = true;
                            }
                            else
                            {
                                attempts--;
                                Console.WriteLine("Вы не угадали.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Вы ввели не число.");
                            attempts--;
                        }
                    }

                    Console.WriteLine($"Правильный ответ: {result}");
                }


             static void Author()
                {
                    Console.WriteLine("Осипова Вера Игоревна, группа 6106, подгруппа 2\n");
                }

                static void GnomeSort(int[] array)
                {
                    int i = 0;

                    while (i < array.Length)
                    {
                        if (i == 0 || array[i] >= array[i - 1])
                        {
                            i++;
                        }
                        else
                        {
                            int temp = array[i];
                            array[i] = array[i - 1];
                            array[i - 1] = temp;

                            i--;
                        }
                    }
                }

                static void ShakerSort(int[] array)
                {
                    int start = 0;
                    int end = array.Length - 1;
                    bool swapped = true;

                    while (swapped && start < end)
                    {
                        swapped = false;

                        for (int i = start; i < end; i++)
                        {
                            if (array[i] > array[i + 1])
                            {
                                int temp = array[i];
                                array[i] = array[i + 1];
                                array[i + 1] = temp;

                                swapped = true;
                            }
                        }

                        end--;
                        swapped = false;

                        for (int i = end; i > start; i--)
                        {
                            if (array[i - 1] > array[i])
                            {
                                int temp = array[i - 1];
                                array[i - 1] = array[i];
                                array[i] = temp;

                                swapped = true;
                            }
                        }

                        start++;
                    }
                }


                static void Sort()
                {
                    int n;
                    bool sorted = false;

                    while (!sorted)
                    {
                        Console.Write("\nВведите размер массива n: ");

                        if (!int.TryParse(Console.ReadLine(), out n))
                        {
                            Console.WriteLine("Длина массива должна быть ЧИСЛОМ");
                        }
                        else if (n > 10)
                        {
                            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                        }
                        else if (n <= 0)
                        {
                            Console.WriteLine("Длина массива должна быть > 0");
                        }
                        else
                        {
                            int[] original = new int[n];

                            Random rand = new Random();
                            for (int k = 0; k < n; k++)
                            {
                                original[k] = rand.Next(-10, 11);
                            }

                            Console.WriteLine($"Исходный массив: {string.Join(", ", original)}");

                            int[] gnome = (int[])original.Clone();
                            int[] shaker = (int[])original.Clone();

                            Stopwatch gnomeTimer = Stopwatch.StartNew();
                            GnomeSort(gnome);
                            gnomeTimer.Stop();

                            Stopwatch shakerTimer = Stopwatch.StartNew();
                            ShakerSort(shaker);
                            shakerTimer.Stop();

                            Console.WriteLine($"Гномья сортировка: {string.Join(", ", gnome)}");
                            Console.WriteLine($"Время гномьей сортировки: {gnomeTimer.Elapsed.TotalSeconds:F6} сек");

                            Console.WriteLine($"Шейкерная сортировка: {string.Join(", ", shaker)}");
                            Console.WriteLine($"Время шейкерной сортировки: {shakerTimer.Elapsed.TotalSeconds:F6} сек");

                            if (gnomeTimer.Elapsed < shakerTimer.Elapsed)
                            {
                                Console.WriteLine("Гномья сортировка выполнилась быстрее.");
                            }
                            else if (gnomeTimer.Elapsed > shakerTimer.Elapsed)
                            {
                                Console.WriteLine("Шейкерная сортировка выполнилась быстрее.");
                            }
                            else 
                            {
                                Console.WriteLine("Обе сортировки выполнились за одинаковое время.");
                            }
                            sorted = true;
                        }
                    }

                        
                    }
                

             static bool Exit()
                    {
                    bool shouldExit = false;
                    bool answerReceived = false;

                    while (!answerReceived)
                    {
                        Console.Write("Вы уверены, что хотите выйти? (д/н): ");
                        string answer = Console.ReadLine();

                        if (answer == "д")
                        {
                            shouldExit = true;
                            answerReceived = true;
                        }
                        else if (answer == "н")
                        {
                            answerReceived = true;
                        }
                        else
                        {
                            Console.WriteLine("Ответ может быть только (д/н)");
                        }
                    }

                    return shouldExit;
                }
                }
            }
        }
    }

        
    

