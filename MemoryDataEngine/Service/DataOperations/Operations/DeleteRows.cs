using MemoryDataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;
using MemoryDataEngine.Service;
using MemoryDataEngine.Service.DataOperations;
using MemoryDataEngine.Service.QuerySystem;


namespace MemoryDataEngine.Service.DataOperations.Operations
{
    public class DeleteRows : DatabaseOperation
    {
        private string tableName;
        private ICondition condition;
        public DeleteRows(string tableName, ICondition condition) {
        
            this.tableName = tableName;
            this.condition = condition;
        }

        protected override bool Validate(Database db)
        {
            if (db == null || db.GetTable(tableName) == null)
            {
                return false;
            }
            return true;
        }

        protected override OperationResult PerformAction(Database db)
        {
            Table table = db.GetTable(tableName)!;
            List<Row> rowsToDelete = new List<Row>();
            foreach (Row r in table.Rows)
            {
                if (condition.Evaluate(r))
                {
                    rowsToDelete.Add(r);
                }
            }

            foreach (Row r in rowsToDelete)
            {
                table.Rows.Remove(r);
            }

            return new OperationResult(rowsToDelete);
        }
    }
}

