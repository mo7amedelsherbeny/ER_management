using System;
using System.Collections.Generic;

namespace ER_management
{
    public class StablePriorityQueue
    {
        // فهرس 4 خاص بدرجة 5 (الأعلى خطورة) - يدخل الأول دايماً
        private readonly LinkedQueue<Patient> priority5Queue;

        // باقي الحالات (درجات 1 إلى 4) تمشي بأسبقية الوصول (FIFO)
        private readonly LinkedQueue<Patient> fifoQueue;

        public StablePriorityQueue()
        {
            priority5Queue = new LinkedQueue<Patient>();
            fifoQueue = new LinkedQueue<Patient>();
        }

        public int TotalCount => priority5Queue.Count + fifoQueue.Count;

        public bool IsEmpty() => TotalCount == 0;

        public void Enqueue(Patient p)
        {
            if (p == null) return;

            if (p.Seriousness >= 5)
                priority5Queue.Enqueue(p);
            else
                fifoQueue.Enqueue(p);
        }

        // يخرج درجة 5 أولاً (وبترتيب دخولهم بينهم)، ولو مفيش يخرج الباقي بأسبقية الوصول
        public Patient Dequeue()
        {
            if (!priority5Queue.IsEmpty())
                return priority5Queue.Dequeue();

            if (!fifoQueue.IsEmpty())
                return fifoQueue.Dequeue();

            return null;
        }

        public Patient Peek()
        {
            if (!priority5Queue.IsEmpty())
                return priority5Queue.Peek();

            if (!fifoQueue.IsEmpty())
                return fifoQueue.Peek();

            return null;
        }

        public void Clear()
        {
            priority5Queue.Clear();
            fifoQueue.Clear();
        }

        // يرجّع القائمة: حالات درجة 5 أولاً ثم الباقي حسب أسبقية الوصول
        public List<Patient> GetAllSorted()
        {
            List<Patient> all = new List<Patient>(TotalCount);
            all.AddRange(priority5Queue.ToList());
            all.AddRange(fifoQueue.ToList());
            return all;
        }
    }
}