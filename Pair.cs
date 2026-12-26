using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_
{
    // تبع السؤال 3
    public class Pair<TKey, TValue>
    {
        public TKey IntEmployee { get; set; }// ==> TKey= (int)
        public TValue NameEmployee { get; set; } // ==> TValue (String)
    }
}
