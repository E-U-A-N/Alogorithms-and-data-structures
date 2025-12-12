using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pathFinderAssesment
{
    internal class Stack<T>
    {
        private readonly LinkedList<T> _list = new LinkedList<T>();
        
        //adds a new item to the top of the stack
        public void Push(T data)
        {
            _list.PushFront(data);
        }

        public T Pop()
        {
            T item;
            _list.PopFront(out item);
            return item;
        }

        //checks if stack has no items
        public bool IsEmpty()
        {
                return _list.IsEmpty();
        }

        //checks if an item is already in the stack
        public bool Contains(T data)
        {
            return _list.Contains(data);
        }
    }
}
