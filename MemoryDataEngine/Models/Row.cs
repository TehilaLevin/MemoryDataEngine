using System;
using System.Collections.Generic;
using System.Text;

namespace MemoryDataEngine.Models
{
    public class Row
    {
        public Dictionary<string, object> Values { get; set; } = new Dictionary<string, object>();

        // בנאי ריק
        public Row() { }

        // בנאי העתקה
        public Row(Row other)
        {
            values = new Dictionary<string, object>(other.Values);
        }
    }
}
 