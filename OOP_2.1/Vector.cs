using System;

namespace LabWork2
{
    /// <summary>
    /// Структура для збереження значення елемента та кількості його входжень.
    /// Використовується замість заборонених колекцій (наприклад, Dictionary).
    /// </summary>
    public struct ElementFrequency
    {
        /// <summary>Значення елемента масиву.</summary>
        public int Value;
        /// <summary>Кількість разів, які елемент зустрічається у масиві.</summary>
        public int Count;
    }

    /// <summary>
    /// Клас для роботи з одновимірним масивом (вектором).
    /// Відповідає за генерацію, сортування, перестановку та аналіз елементів.
    /// </summary>
    public class Vector
    {
        private int _size;
        private int[] _elements;

        /// <summary>Отримує кількість елементів у векторі.</summary>
        public int Size => _size;

        /// <summary>Отримує доступ до елементів вектора.</summary>
        public int[] Elements => _elements;

        /// <summary>
        /// Генерує масив заданого розміру випадковими числами у вказаному діапазоні.
        /// </summary>
        /// <param name="size">Кількість елементів.</param>
        /// <param name="minRange">Мінімальне значення генерації.</param>
        /// <param name="maxRange">Максимальне значення генерації.</param>
        public void Generate(int size, int minRange, int maxRange)
        {
            _size = size;
            _elements = new int[_size];
            Random rnd = new Random();

            for (int i = 0; i < _size; i++)
            {
                _elements[i] = rnd.Next(minRange, maxRange + 1);
            }
        }

        /// <summary>
        /// Сортує масив за зростанням, використовуючи алгоритм сортування вставкою (Insertion Sort).
        /// </summary>
        public void SortInsertion()
        {
            int key;
            int j;

            for (int i = 1; i < _size; i++)
            {
                key = _elements[i];
                j = i - 1;

                // Зсуваємо елементи, які більші за поточний, вправо
                while (j >= 0 && _elements[j] > key)
                {
                    _elements[j + 1] = _elements[j];
                    j = j - 1;
                }
                _elements[j + 1] = key;
            }
        }

        /// <summary>
        /// Переставляє елементи масиву в порядку: парні (крім нулів), непарні, нульові.
        /// </summary>
        public void RearrangeEvensOddsZeros()
        {
            int[] tempArr = new int[_size];
            int currentIndex = 0;

            // Відбираємо парні числа, ігноруючи нулі
            for (int i = 0; i < _size; i++)
            {
                if (_elements[i] != 0 && _elements[i] % 2 == 0)
                {
                    tempArr[currentIndex] = _elements[i];
                    currentIndex++;
                }
            }

            // Відбираємо непарні числа
            for (int i = 0; i < _size; i++)
            {
                if (_elements[i] % 2 != 0)
                {
                    tempArr[currentIndex] = _elements[i];
                    currentIndex++;
                }
            }

            // В кінці додаємо нулі
            for (int i = 0; i < _size; i++)
            {
                if (_elements[i] == 0)
                {
                    tempArr[currentIndex] = _elements[i];
                    currentIndex++;
                }
            }

            // Переписуємо значення в оригінальний масив
            for (int i = 0; i < _size; i++)
            {
                _elements[i] = tempArr[i];
            }
        }

        /// <summary>
        /// Визначає кількість входжень кожного унікального елемента в масиві.
        /// </summary>
        /// <returns>Масив структур ElementFrequency з результатами підрахунку.</returns>
        public ElementFrequency[] GetFrequencies()
        {
            ElementFrequency[] tempFreqs = new ElementFrequency[_size];
            int uniqueCount = 0;

            for (int i = 0; i < _size; i++)
            {
                bool found = false;
                int currentVal = _elements[i];

                // Перевіряємо, чи ми вже врахували цей елемент
                for (int j = 0; j < uniqueCount; j++)
                {
                    if (tempFreqs[j].Value == currentVal)
                    {
                        tempFreqs[j].Count++;
                        found = true;
                        break;
                    }
                }

                // Якщо елемент новий, додаємо його до списку унікальних
                if (!found)
                {
                    tempFreqs[uniqueCount].Value = currentVal;
                    tempFreqs[uniqueCount].Count = 1;
                    uniqueCount++;
                }
            }

            // Створюємо фінальний масив без зайвих порожніх комірок
            ElementFrequency[] result = new ElementFrequency[uniqueCount];
            for (int i = 0; i < uniqueCount; i++)
            {
                result[i] = tempFreqs[i];
            }

            return result;
        }
    }
}