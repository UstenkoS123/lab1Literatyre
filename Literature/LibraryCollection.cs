using System;
using System.Collections;
using System.Collections.Generic;

namespace Literature
{
    public class LibraryCollection<T> : ICollection<T>, IReadOnlyCollection<T>
        where T : class // ограничение обобщения, принимаем только классы, а не типы-значения
    {
        private List<T> items = new List<T>();

        public int Count
        {
            get
            {
                return items.Count;
            }
        }

        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        public void Add(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            items.Add(item);
        }

        public void Clear()
        {
            items.Clear();
        }

        public bool Contains(T item)
        {
            return items.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            items.CopyTo(array, arrayIndex);
        }

        public bool Remove(T item)
        {
            return items.Remove(item);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // Сортировка элементов с помощью Func
        public void Sort(Func<T, T, int> comparison)
        {
            items.Sort((first, second) => comparison(first, second));
        }

        // Выполнение действия для каждого элемента с помощью Action
        public void ForEach(Action<T> action)
        {
            items.ForEach(action);
        }

        // Сравнение двух элементов с помощью Func
        public bool Compare(T first, T second, Func<T, T, bool> condition)
        {
            return condition(first, second);
        }
    }
}