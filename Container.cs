using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_
{
    public class Container<T>
    {
        //تبع السؤال 2
        public T Value { get; set; }

        public void Add(T value)
        {
            Console.WriteLine(value);
        }
    }
}
