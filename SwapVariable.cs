using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_
{
    //تبع السؤال 4
    public class SwapVariable
    {

        public void Swap<T>(ref T first ,ref T second) { 
        T swap = first;
            first = second;
            second = swap; 
        
        }


    }

   
}
