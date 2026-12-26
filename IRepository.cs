using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_
{
    //تبع السؤال السادس 
    public interface IRepository<T>
    {
         void Add(T item);
         T Get(int id);

         void Remove(int id);

    }
}
