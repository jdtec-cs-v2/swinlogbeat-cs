using System;
using System.Collections.Generic;
using System.Threading;

namespace swinlogbeat_cs.Output
{
    public class DataChannel<T>
    {

        private Queue<T> queue = new Queue<T>();
        private readonly object lockObject = new object();

        public void Add(T item)
        {
            lock (lockObject)
            {
                queue.Enqueue(item);
                // Notify any waiting threads
                Monitor.Pulse(lockObject); 
            }
        }

        public T Remove()
        {
            lock (lockObject)
            {
                while (queue.Count == 0)
                {
                    // Wait for an item to be added
                    Monitor.Wait(lockObject,30000); 
                }
                return queue.Dequeue();
            }
        }

    }
}
