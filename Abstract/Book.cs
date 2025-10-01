using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolyMorfDemo.Abstract
{
    internal abstract class Book
    {
        public string Title { get; set; }

        public Book(string title)
        {
            Title = title;
        }

        public void PrintInfo()
        {
            Console.Write("Helo!");
        }

        public abstract void Open();
    }
}
