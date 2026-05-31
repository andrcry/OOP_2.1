using System;

namespace LabWork2
{
    /// <summary>
    /// Головний клас програми. Відповідає за точку входу, введення даних 
    /// та координацію роботи об'єктів (ненаправлена асоціація).
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=========================================================================");
            Console.WriteLine("Лабораторна робота №2. Робота з масивами та SOLID.");
            Console.WriteLine();
            Console.WriteLine("УМОВА ЗАДАЧІ:");
            Console.WriteLine("Завдання 1 (Вектор):");
            Console.WriteLine("  1. Згенерувати одновимірний масив та відсортувати його вставкою.");
            Console.WriteLine("  2. Переставити: спочатку парні (крім нулів), потім непарні, потім нулі.");
            Console.WriteLine("  3. Визначити кількість входжень кожного унікального елемента.");
            Console.WriteLine();
            Console.WriteLine("Завдання 2 (Матриця - Постачання БПЛА):");
            Console.WriteLine("  1. Згенерувати матрицю (рядки - місяці, стовпці - бригади ЗСУ).");
            Console.WriteLine("  2. Підрахувати загальну кількість БПЛА для всіх бригад.");
            Console.WriteLine("  3. Визначити номер бригади, яка отримала найбільшу кількість БПЛА.");
            Console.WriteLine("  4. За запитом користувача вивести кількість БПЛА для конкретної бригади.");
            Console.WriteLine("=========================================================================");
           

            // Створення об'єктів класів
            Vector vector = new Vector();
            Matrix matrix = new Matrix();
            Service service = new Service();

            // Введення даних для вектора
            Console.WriteLine("\nІніціалізація Вектора:");
            Console.Write("Введіть розмір вектора: ");
            int vecSize = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Мінімальне значення: ");
            int vecMin = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Максимальне значення: ");
            int vecMax = int.Parse(Console.ReadLine() ?? "0");

            // Опрацювання вектора
            vector.Generate(vecSize, vecMin, vecMax);

            // Створюємо ручні копії масиву, оскільки використання класу Array заборонено
            int[] originalVector = CopyArray(vector.Elements);

            vector.SortInsertion();
            int[] sortedVector = CopyArray(vector.Elements);

            vector.RearrangeEvensOddsZeros();
            int[] rearrangedVector = CopyArray(vector.Elements);

            ElementFrequency[] freqs = vector.GetFrequencies();

            // Виведення даних вектора через сервіс
            service.PrintVectorInfo(originalVector, sortedVector, rearrangedVector, freqs);

            // Введення даних для матриці
            Console.WriteLine("\nІніціалізація Матриці:");
            Console.Write("Введіть кількість місяців (рядків): ");
            int rows = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Введіть кількість бригад (стовпців): ");
            int cols = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Мінімальна кількість БПЛА в місяць: ");
            int matMin = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Максимальна кількість БПЛА в місяць: ");
            int matMax = int.Parse(Console.ReadLine() ?? "0");

            Console.Write($"Оберіть номер бригади (від 0 до {cols - 1}) для аналітики: ");
            int targetBrigade = int.Parse(Console.ReadLine() ?? "0");

            // Опрацювання матриці
            matrix.Generate(rows, cols, matMin, matMax);
            matrix.GetStats(targetBrigade, out int totalDrones, out int maxBrigade, out int targetBrigadeTotal);

            // Виведення даних матриці через сервіс
            service.PrintMatrixInfo(matrix.Elements, matrix.Rows, matrix.Cols, totalDrones, maxBrigade, targetBrigade, targetBrigadeTotal);

            Console.WriteLine("\nРоботу завершено. Натисніть Enter...");
            Console.ReadLine();
        }

        /// <summary>
        /// Допоміжний метод для копіювання масиву без використання класу System.Array.
        /// </summary>
        /// <param name="source">Масив-джерело.</param>
        /// <returns>Новий масив з ідентичними елементами.</returns>
        static int[] CopyArray(int[] source)
        {
            int[] dest = new int[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                dest[i] = source[i];
            }
            return dest;
        }
    }
}


// Програма написана з допомогою Claude