using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pathFinderAssesment
{
    public class LinkedList<T>
    {
        private class Element<U>
        {
            public U Data { get; }
            public Element<U>? Next { get; set; }

            public Element(U data)
            {
                Data = data;
                Next = null;
            }
        }

        private Element<T>? _head;

        public LinkedList()
        {
            _head = null;
        }

        public bool IsEmpty()
        {
            return _head == null;
        }

        //adds a new item to the begining of the list 
        public void PushFront(T data)
        {
            Element<T> newElement = new Element<T>(data);
            newElement.Next = _head;
            _head = newElement;
        }

        //removes item from the beginign of the list 
        public void PopFront(out T itemRemoved)
        {
            itemRemoved = _head.Data;
            _head = _head.Next;
        }

        //adds a new item at the end of the list
        public void AddToBack(T itemToAdd)
        {
            Element<T> newElement = new Element<T>(itemToAdd);
            if(_head == null)
            {
                _head = newElement;
                return;
            }

            Element<T> walker = _head;
            while( walker.Next != null)
            {
                walker = walker.Next;
            }

            walker.Next = newElement;
        }

        //checks if an item already exists in the list
        public bool Contains(T data)
        {
            Element<T>? currentElement = _head;
            bool found = false;

            while( currentElement != null && !found)
            {
                if (EqualityComparer<T>.Default.Equals(currentElement.Data, data))
                {
                    found = true;
                }
                currentElement = currentElement.Next;
            }
            return found;
        }
    }
}
