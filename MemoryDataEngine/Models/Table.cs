using System;
using System.Collections.Generic;
using System.Text;

namespace MemoryDataEngine.Models
{
    public class Table
    {
        public string Name { get; set; }
        public Schema Schema { get; set; }
        public List<Row> Rows { get; set; } = new List<Row>(); 

        public Table(string name, Schema schema)
        {
            this.Name = name;
            this.Schema = schema;
        }

        // prototype
        public Table deepCopy()
        {
            Table clone = (Table)this.MemberwiseClone();

            clone.Schema = new Schema
            {
                Columns = new List<Column>(this.Schema.Columns)
            };

            clone.Rows = new List<Row>();

            foreach (var row in this.Rows)
            {
                Row newRow = new Row();
                newRow.Values = new Dictionary<string, object>(row.Values);
                clone.Rows.Add(newRow);
            }

            return clone;
        }

    }
}
