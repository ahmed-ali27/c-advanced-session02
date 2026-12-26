using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_
{
    public class FIndMax
    {

        public static T MaxInt<T>(T[] itemes) where T :IComparable<T>
        {
            if (itemes==null || itemes.Length==0)
              {
                throw new ArgumentException("Array cannot be empty"); 
              }
            T max = itemes[0];

            foreach (T item in itemes)
             {
                if (item.CompareTo(max)>0)
                {
                    max = item;
                                    
                }
                
             }
            return max;


        }


        
    }
}
