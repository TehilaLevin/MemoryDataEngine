using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace MemoryDataEngine.Models
{  
    public enum DataType
        {
            String,
            Int,
            Bool
        }
    public class Column
    {
        public string Name { get; set; }
        public DataType Type { get; set; }

        public Column(string name, DataType type)
        {
            this.Name = name;
            this.Type = type;
        }
    }
}

