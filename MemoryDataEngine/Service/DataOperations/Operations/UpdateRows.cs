using MemoryDataEngine.Models;
using MemoryDataEngine.Service;
using MemoryDataEngine.Service.DataOperations;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.Linq;
using MemoryDataEngine.Service.QuerySystem;

namespace MemoryDataEngine.Service.DataOperations.Operations
{
    public class UpdateRows : DatabaseOperation
    {
        private string tableName;
        private ICondition condition;
        private Dictionary<string, object> newValues;
        public UpdateRows(string tableName, ICondition condition, Dictionary<string, object> newValues) { 
        
            this.tableName = tableName;
            this.condition = condition;
            this.newValues = newValues;
        }

        protected override bool Validate(Database db)
        {
            if (db == null || string.IsNullOrEmpty(tableName))
            {
                return false;
            }
            var table = db.GetTable(tableName);
            if (table == null)
            {
                return false;
            }
            foreach (var columnName in newValues.Keys)
            {
                bool columnExists = table.Schema.Columns.Any(c => c.Name == columnName);

                if (!columnExists)
                {
                    return false; 
                }
            }
            return true;
        }

        protected override OperationResult PerformAction(Database db)
        {
            Table table = db.GetTable(tableName)!;
            List<Row> affectedRows = new List<Row>();
            
            foreach (Row r in table.Rows)
            {
                if (condition.Evaluate(r))
                {
                    foreach (var entry in newValues)
                    {
                        r.Values[entry.Key] = entry.Value;
                    }
                    affectedRows.Add(r);
                    }
                }
            return new OperationResult(affectedRows);
}
    }

}

