using System;
using System.Collections.Generic;

namespace ER_management
{
    public class QueueNode<T>

    {
        public T Data { get; set; }
        public QueueNode<T> Next { get; set; }

        public QueueNode(T data)
        {
            Data = data;
            Next = null;
        }
    }

    public class LinkedQueue<T>
    {
        private QueueNode<T> front;
        private QueueNode<T> rear;
        public int Count { get; private set; }

        public LinkedQueue()
        {
            front = null;
            rear = null;
            Count = 0;
        }

        public bool IsEmpty() => Count == 0;

        public void Enqueue(T item)
        {
            QueueNode<T> newNode = new QueueNode<T>(item);
            if (IsEmpty())
                front = rear = newNode;
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
            Count++;
        }

        public T Dequeue()
        {
            if (IsEmpty())
                throw new InvalidOperationException("الطابور فارغ.");

            T data = front.Data;
            front = front.Next;
            if (front == null)
                rear = null;

            Count--;
            return data;
        }

        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("الطابور فارغ.");
            return front.Data;
        }

        public void Clear()
        {
            front = rear = null;
            Count = 0;
        }

        public List<T> ToList()
        {
            List<T> list = new List<T>();
            QueueNode<T> current = front;
            while (current != null)
            {
                list.Add(current.Data);
                current = current.Next;
            }
            return list;
        }
    }
}