using System;

namespace LabWork2
{
    /// <summary>
    /// Сервісний клас, який відповідає виключно за виведення даних на консоль.
    /// Реалізує принцип єдиної відповідальності (SRP).
    /// </summary>
    public class Service
    {
        /// <summary>
        /// Виводить на екран усі результати обробки одновимірного масиву (вектора).
        /// </summary>
        /// <param name="original">Початковий згенерований масив.</param>
        /// <param name="sorted">Масив після сортування вставкою.</param>
        /// <param name="rearranged">Масив після перестановки елементів.</param>
        /// <param name="frequencies">Масив структур із частотою входжень чисел.</param>
        public void PrintVectorInfo(int[] original, int[] sorted, int[] rearranged, ElementFrequency[] frequencies)
        {
            Console.WriteLine("\nРезультати опрацювання вектора:");

            Console.Write("Згенерований масив: ");
            Print1DArray(original);

            Console.Write("Після сортування вставкою: ");
            Print1DArray(sorted);

            Console.Write("Після перестановки (Парні, Непарні, Нулі): ");
            Print1DArray(rearranged);

            Console.WriteLine("Кількість входжень кожного елемента:");
            for (int i = 0; i < frequencies.Length; i++)
            {
                Console.WriteLine($"Елемент {frequencies[i].Value} зустрічається {frequencies[i].Count} раз(ів)");
            }
        }

        /// <summary>
        /// Допоміжний метод для друку одновимірного масиву в один рядок.
        /// </summary>
        /// <param name="arr">Масив для виведення.</param>
        private void Print1DArray(int[] arr)
        {
            Console.Write("[ ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine("]");
        }

        /// <summary>
        /// Виводить на екран матрицю постачання БПЛА та аналітичну статистику.
        /// </summary>
        /// <param name="matrix">Двовимірний масив кількості БПЛА.</param>
        /// <param name="rows">Кількість місяців.</param>
        /// <param name="cols">Кількість бригад.</param>
        /// <param name="totalDrones">Загальна кількість всіх дронів.</param>
        /// <param name="maxBrigadeIndex">Індекс бригади-рекордсмена.</param>
        /// <param name="targetBrigadeIndex">Індекс бригади, що шукалася.</param>
        /// <param name="targetBrigadeTotal">Кількість дронів для шуканої бригади.</param>
        public void PrintMatrixInfo(int[,] matrix, int rows, int cols, int totalDrones, int maxBrigadeIndex, int targetBrigadeIndex, int targetBrigadeTotal)
        {
            Console.WriteLine("\nРезультати опрацювання матриці (Постачання БПЛА):");
            Console.WriteLine("(Рядки - місяці, Стовпці - бригади)");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{matrix[i, j],5} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nАналітика по матриці:");
            Console.WriteLine($"Загальна кількість БПЛА всім бригадам: {totalDrones}");
            Console.WriteLine($"Бригада з макс. кількістю БПЛА: Бригада № {maxBrigadeIndex}");

            if (targetBrigadeIndex >= 0 && targetBrigadeIndex < cols)
            {
                Console.WriteLine($"Кількість БПЛА для бригади № {targetBrigadeIndex}: {targetBrigadeTotal}");
            }
            else
            {
                Console.WriteLine($"Інформація про бригаду № {targetBrigadeIndex} відсутня (вихід за межі матриці).");
            }
        }
    }
}