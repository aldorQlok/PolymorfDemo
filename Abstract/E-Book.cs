using PolyMorfDemo.VirtualOverride;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolyMorfDemo.Abstract
{
    internal class E_Book : Book
    {
        public E_Book(string title) : base(title)
        {

        }

        public override void Open()
        {
            Console.WriteLine("Detta är en E-book!");
        }
    }
}
