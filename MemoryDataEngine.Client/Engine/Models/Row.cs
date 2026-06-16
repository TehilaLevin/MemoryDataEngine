using System;
using System.Collections.Generic;

namespace MemoryDataEngine.Models
{
    public class Row
    {
        public Dictionary<string, object> Values { get; set; } = new Dictionary<string, object>();

        public Row() { }

        public Row(Row other)
        {
            Values = new Dictionary<string, object>(other.Values);
        }
    }
}
