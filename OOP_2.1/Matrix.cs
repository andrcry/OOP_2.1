using System;

namespace LabWork2
{
    /// <summary>
    /// Клас для роботи з двовимірним масивом (матрицею).
    /// Відповідає за облік постачання БПЛА бригадам ЗСУ по місяцях.
    /// </summary>
    public class Matrix
    {
        private int _rows;
        private int _cols;
        private int[,] _elements;

        /// <summary>Отримує кількість рядків (місяців).</summary>
        public int Rows => _rows;

        /// <summary>Отримує кількість стовпців (бригад).</summary>
        public int Cols => _cols;

        /// <summary>Отримує доступ до елементів матриці.</summary>
        public int[,] Elements => _elements;

        /// <summary>
        /// Генерує матрицю вказаного розміру, де кожен елемент - кількість БПЛА.
        /// </summary>
        /// <param name="rows">Кількість місяців (рядків).</param>
        /// <param name="cols">Кількість бригад (стовпців).</param>
        /// <param name="minRange">Мінімальна кількість БПЛА.</param>
        /// <param name="maxRange">Максимальна кількість БПЛА.</param>
        public void Generate(int rows, int cols, int minRange, int maxRange)
        {
            _rows = rows;
            _cols = cols;
            _elements = new int[_rows, _cols];
            Random rnd = new Random();

            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    _elements[i, j] = rnd.Next(minRange, maxRange + 1);
                }
            }
        }

        /// <summary>
        /// Аналізує матрицю постачання БПЛА та повертає статистику.
        /// </summary>
        /// <param name="targetBrigadeIndex">Індекс бригади для цільового пошуку кількості БПЛА.</param>
        /// <param name="totalDrones">Загальна кількість всіх БПЛА для всіх бригад.</param>
        /// <param name="maxBrigadeIndex">Індекс бригади, яка отримала найбільше БПЛА.</param>
        /// <param name="targetBrigadeDrones">Кількість БПЛА, отриманих вказаною бригадою.</param>
        public void GetStats(int targetBrigadeIndex, out int totalDrones, out int maxBrigadeIndex, out int targetBrigadeDrones)
        {
            totalDrones = 0;
            maxBrigadeIndex = 0;
            targetBrigadeDrones = 0;

            int maxDronesForOneBrigade = -1;
            int currentBrigadeSum;
            int drones;

            // Проходимо по стовпцях, оскільки стовпці представляють бригади
            for (int j = 0; j < _cols; j++)
            {
                // Обнуляємо суму для кожної нової бригади
                currentBrigadeSum = 0;

                // Сумуємо постачання за всі місяці (рядки) для поточної бригади
                for (int i = 0; i < _rows; i++)
                {
                    drones = _elements[i, j];

                    totalDrones += drones;
                    currentBrigadeSum += drones;
                }

                // Шукаємо лідера за кількістю отриманих дронів
                if (currentBrigadeSum > maxDronesForOneBrigade)
                {
                    maxDronesForOneBrigade = currentBrigadeSum;
                    maxBrigadeIndex = j;
                }

                // Зберігаємо статистику для бригади, яку запитав користувач
                if (j == targetBrigadeIndex)
                {
                    targetBrigadeDrones = currentBrigadeSum;
                }
            }
        }
    }
}