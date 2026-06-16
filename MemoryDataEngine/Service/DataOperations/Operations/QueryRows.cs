using MemoryDataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;
using MemoryDataEngine.Service.QuerySystem;

namespace MemoryDataEngine.Service.DataOperations.Operations
{
    public class QueryRows : DatabaseOperation
    {
        private string tableName;
        private ICondition condition;
        public QueryRows(string tableName, ICondition condition)
        {
            this.tableName = tableName;
            this.condition = condition;
        }

        protected override bool Validate(Database db)
        {
            if (db == null || string.IsNullOrEmpty(tableName))
            {
                return false;
            }
            var table = db.GetTable(tableName);
            return table != null;
        }

        protected override OperationResult PerformAction(Database db)
        {
            Table table = db.GetTable(tableName)!;
            List<Row> rowsToDisplay = new List<Row>();
            foreach (Row r in table.Rows)
            {
                if (condition.Evaluate(r))
                {
                    rowsToDisplay.Add(r);
                }
            }

            return new OperationResult(rowsToDisplay);
        }
    }
}
