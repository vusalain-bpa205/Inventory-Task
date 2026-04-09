using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    using System.Collections.Generic;
    internal class Inventory<T>
    {
    
        private List<T> items;

        public Inventory()
        {
            items = new List<T>();
        }

        public void AddItem(T item)
        {
            items.Add(item);
        }

        public void RemoveItem(T item)
        {
            if (items.Contains(item))
            {
                items.Remove(item);
            }
            else
            {
                Console.WriteLine("Item tapılmadı");
            }
        }

        public void GetAllItems()
        {
            foreach (T i in items)
            {
                Console.WriteLine(i);
            }
        }

        public T FindByIndex(int index)
        {
            if (index >= 0 && index < items.Count)
            {
                return items[index];
            }
            Console.WriteLine("Index out of range");
            return default(T);
        }
    }
}
}
