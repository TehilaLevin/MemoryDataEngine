using System;
using System.Collections.Generic;
using System.Text;

namespace MemoryDataEngine.Models
{
    public class Database
    {
        public string? Name { get; set; }
        private Dictionary<string, Table> tables = new Dictionary<string, Table>();

        public void AddTable(Table table) => tables[table.Name] = table;
        public void RemoveTable(string tableName) => tables.Remove(tableName);
        public Table? GetTable(string tableName) => tables.TryGetValue(tableName, out Table? value) ? value : null;
    }
}
