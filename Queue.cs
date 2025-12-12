using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pathFinderAssesment
{
    internal class Queue<T>
    {
        private readonly LinkedList<T> _list = new LinkedList<T>();
        //add an item to the back
        public void Enqueue(T data)
        {
            _list.AddToBack(data);
        }

        public T Dequeue()
        {
            T item;
            _list.PopFront(out item);
            return item;
        }
        
        //check if the queue is empty 
        public bool IsEmpty()
        {
            return _list.IsEmpty();
        }

        //check if the item is already there
        public bool Contains(T data)
        {
            return _list.Contains(data);
        }
    }
}
