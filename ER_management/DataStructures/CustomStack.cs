using System;
using System.Collections.Generic;

namespace ER_management
{
    public class CustomStack<T>
    {
        private readonly List<T> items = new List<T>();

        public int Count => items.Count;
        public bool IsEmpty => items.Count == 0;

        public void Push(T item)
        {
            items.Add(item);
        }

        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("الـ Stack فارغ.");

            int lastIndex = items.Count - 1;
            T value = items[lastIndex];
            items.RemoveAt(lastIndex);
            return value;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("الـ Stack فارغ.");

            return items[items.Count - 1];
        }

        public void Clear()
        {
            items.Clear();
        }
    }
}