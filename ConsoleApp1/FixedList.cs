using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class FixedList<T>
    {
        public int Capacity { get; set; }

        public List<T> MyFixedList { get; set; }

        public FixedList(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException();

            Capacity = capacity;

            MyFixedList = new List<T>(capacity);
        }

        public void Add(T item)
        {
            if (MyFixedList.Count >= Capacity)
                throw new InvalidOperationException("Cannot add more values to this list");
            MyFixedList.Add(item);
        }

        public T Get(int index)
        {
            if ((index < 0) || (index >= MyFixedList.Count))
                throw new ArgumentOutOfRangeException();

            return MyFixedList[index];
        }
    }
}
